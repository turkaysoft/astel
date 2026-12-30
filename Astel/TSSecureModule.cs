using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using ComTypesFILETIME = global::System.Runtime.InteropServices.ComTypes.FILETIME;
using ThreadingTimer = global::System.Threading.Timer;

namespace Astel
{
    internal class TSSecureModule
    {
        // ============================================================
        // GLOBAL PATHS
        // ============================================================

        public static string ts_session_root_path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Application.CompanyName?.Replace("ü", "u") ?? "Company", Application.ProductName);
        public static string ts_data_xml_path = Path.Combine(ts_session_root_path, Application.ProductName + "Data.xml");
        public static string ts_data_backup_folder = Path.Combine(ts_session_root_path, "backups");
        public static string ts_data_backup_extension_astel = ".astel";
        public static string ts_data_backup_extension_csv_name = "CSV";
        public static string ts_data_backup_extension_csv = ".csv";

        // ============================================================
        // VAULT FORMAT (v3)
        // ============================================================

        public const string VaultVersion = "3";
        public const string VaultKDF = "PBKDF2-SHA512";
        public const int VaultIterations = 220_000;
        public const int MaxVaultIterations = 1_000_000;
        public const int VaultSaltSize = 32;
        public const int VaultVerifierSize = 32;
        public const long MaxVaultFileBytes = 64L * 1024 * 1024;
        private const string VaultMacAttribute = "MAC";
        private static readonly string[] VaultHeaderNames = { "V", "AS", "IT", "KDF", "PV", "SV" };
        private static readonly string[] VaultFieldNames = { "ID", "Service", "Email", "Password", "Url", "Note", "PassChangeDate" };
        internal static readonly object VaultOperationLock = new object();
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        // Reject invalid UTF-16 rather than silently replacing isolated surrogate
        // code units in credentials or master passwords.
        private static byte[] EncodeStrictText(string value)
        {
            try
            {
                return StrictUtf8.GetBytes(value);
            }
            catch (EncoderFallbackException ex)
            {
                ex.Data["AstelSecurityLanguageKey"] = "invalid_text_encoding";
                throw;
            }
        }

        // ======================================================================================================
        // MODULE USER FRIENDLY MESSAGE SEND
        // ======================================================================================================

        public static Func<string, string> GetErrorMessage = key =>
        {
            var messages = AstelMain.TSProtectionErrorMessages.Messages;
            if (!string.IsNullOrEmpty(key) && messages != null &&
                messages.TryGetValue(key, out var msg) && !string.IsNullOrEmpty(msg) && msg != "N/A Langs")
                return msg;
            if (messages != null && messages.TryGetValue("UnknownError", out msg) &&
                !string.IsNullOrEmpty(msg) && msg != "N/A Langs")
                return msg;
            // A missing dictionary is possible in standalone crypto test harnesses.
            // No UI path presents this diagnostic identifier directly.
            return key ?? "UnknownError";
        };
        private static string GetFormattedErrorMessage(string key, params object[] args)
        {
            var template = GetErrorMessage(key);
            try
            {
                return string.Format(template, args);
            }
            catch
            {
                return template;
            }
        }

        // ============================================================
        // AES-256-CBC + HMAC-SHA512 (Encrypt-then-MAC)
        // ============================================================

        public class TS_AES_Encryption
        {

            private static byte[] MasterKey;
            private const int SaltSize = 16;
            private const int IvSize = 16;
            private const int HmacSize = 64;
            private const int AesKeySize = 32;
            private const byte PayloadVersion = 0x02;
            private static readonly object _keyLock = new object();

            // ============================================================
            // SET MASTER KEY
            // ============================================================

            public static void SetKey(byte[] key)
            {
                lock (_keyLock)
                {
                    if (key == null)
                        throw new ArgumentNullException(nameof(key), GetErrorMessage("AES_KeyNull"));
                    if (key.Length != AesKeySize)
                        throw new ArgumentException(string.Format(GetErrorMessage("AES_KeyLengthInvalid"), AesKeySize, AesKeySize * 8), nameof(key));
                    if (MasterKey != null)
                        Array.Clear(MasterKey, 0, MasterKey.Length);
                    MasterKey = (byte[])key.Clone();
                }
            }

            // ============================================================
            // CLEAR MASTER KEY (lock / shutdown)
            // ============================================================

            public static void ClearKey()
            {
                lock (_keyLock)
                {
                    if (MasterKey != null)
                    {
                        Array.Clear(MasterKey, 0, MasterKey.Length);
                        MasterKey = null;
                    }
                }
            }

            // ============================================================
            // ENCRYPT (Enhanced with secure cleanup)
            //
            // FORMAT:
            //
            // base64(
            //   version(1) ||
            //   salt(16) ||
            //   iv(16) ||
            //   ciphertext ||
            //   hmac(64)
            // )
            // ============================================================

            public static string TS_AES_Encrypt(string plainText)
            {
                lock (_keyLock)
                {
                    return TS_AES_EncryptCore(plainText);
                }
            }

            private static string TS_AES_EncryptCore(string plainText)
            {
                if (MasterKey == null)
                    throw new InvalidOperationException(GetErrorMessage("AES_MasterKeyNotSet"));
                if (plainText == null)
                    throw new ArgumentNullException(nameof(plainText), GetErrorMessage("AES_PlainTextNull"));
                byte[] plainBytes = EncodeStrictText(plainText);
                byte[] aesKey = null;
                byte[] hmacKey = null;
                byte[] cipherBytes = null;
                try
                {
                    // Random salt + IV
                    byte[] salt = new byte[SaltSize];
                    byte[] iv = new byte[IvSize];
                    using (var rng = RandomNumberGenerator.Create()) { rng.GetBytes(salt); rng.GetBytes(iv); }
                    // Derive subkeys with proper error handling
                    try
                    {
                        aesKey = DeriveSubKey(MasterKey, salt, "enc", AesKeySize);
                        hmacKey = DeriveSubKey(MasterKey, salt, "auth", HmacSize);
                    }
                    catch (Exception ex)
                    {
                        throw new CryptographicException(GetFormattedErrorMessage("AES_KeyDerivationFailed", ex.Message), ex);
                    }
                    // Encrypt
                    using (var aes = Aes.Create())
                    {
                        aes.Mode = CipherMode.CBC;
                        aes.Padding = PaddingMode.PKCS7;
                        aes.KeySize = 256;
                        aes.BlockSize = 128;
                        aes.Key = aesKey;
                        aes.IV = iv;
                        using (var ms = new MemoryStream())
                        {
                            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                            {
                                cs.Write(plainBytes, 0, plainBytes.Length);
                                cs.FlushFinalBlock();
                                cipherBytes = ms.ToArray();
                            }
                        }
                    }
                    // HMAC(iv || ciphertext)
                    byte[] ivAndCipher = new byte[iv.Length + cipherBytes.Length];
                    Buffer.BlockCopy(iv, 0, ivAndCipher, 0, iv.Length);
                    Buffer.BlockCopy(cipherBytes, 0, ivAndCipher, iv.Length, cipherBytes.Length);
                    byte[] hmac;
                    using (var h = new HMACSHA512(hmacKey))
                    {
                        hmac = h.ComputeHash(ivAndCipher);
                    }
                    // Build payload
                    using (var outMs = new MemoryStream())
                    {
                        outMs.WriteByte(PayloadVersion); // version
                        outMs.Write(salt, 0, salt.Length);
                        outMs.Write(iv, 0, iv.Length);
                        outMs.Write(cipherBytes, 0, cipherBytes.Length);
                        outMs.Write(hmac, 0, hmac.Length);
                        return Convert.ToBase64String(outMs.ToArray());
                    }
                }
                catch (CryptographicException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new CryptographicException(GetFormattedErrorMessage("AES_EncryptionFailed", ex.Message), ex);
                }
                finally
                {
                    // Secure cleanup of sensitive data
                    if (aesKey != null)
                        Array.Clear(aesKey, 0, aesKey.Length);
                    if (hmacKey != null)
                        Array.Clear(hmacKey, 0, hmacKey.Length);
                    if (plainBytes != null)
                        Array.Clear(plainBytes, 0, plainBytes.Length);
                }
            }

            // ============================================================
            // DECRYPT (Enhanced with secure cleanup)
            // ============================================================

            public static string TS_AES_Decrypt(string base64Input)
            {
                lock (_keyLock)
                {
                    return TS_AES_DecryptCore(base64Input);
                }
            }

            private static string TS_AES_DecryptCore(string base64Input)
            {
                if (MasterKey == null)
                    throw new InvalidOperationException(GetErrorMessage("AES_MasterKeyNotSet"));
                if (base64Input == null)
                    throw new ArgumentNullException(nameof(base64Input), GetErrorMessage("AES_Base64InputNull"));
                byte[] aesKey = null;
                byte[] hmacKey = null;
                byte[] plainBytes = null;
                try
                {
                    byte[] input;
                    try
                    {
                        input = Convert.FromBase64String(base64Input);
                    }
                    catch (FormatException ex)
                    {
                        throw new CryptographicException(GetFormattedErrorMessage("AES_InvalidBase64", ex.Message), ex);
                    }
                    if (input.Length < 1 + SaltSize + IvSize + HmacSize)
                    {
                        throw new CryptographicException(GetErrorMessage("AES_InvalidCipherFormat"));
                    }
                    int pos = 0;
                    // Version
                    byte version = input[pos++];
                    if (version != PayloadVersion)
                    {
                        throw new CryptographicException(GetFormattedErrorMessage("AES_UnsupportedVersion", version));
                    }
                    // Salt
                    byte[] salt = new byte[SaltSize];
                    Buffer.BlockCopy(input, pos, salt, 0, SaltSize);
                    pos += SaltSize;
                    // IV
                    byte[] iv = new byte[IvSize];
                    Buffer.BlockCopy(input, pos, iv, 0, IvSize);
                    pos += IvSize;
                    // Ciphertext
                    int cipherLen = input.Length - pos - HmacSize;
                    if (cipherLen <= 0)
                    {
                        throw new CryptographicException(GetErrorMessage("AES_InvalidCipherLength"));
                    }
                    byte[] cipherBytes = new byte[cipherLen];
                    Buffer.BlockCopy(input, pos, cipherBytes, 0, cipherLen);
                    pos += cipherLen;
                    // HMAC
                    byte[] hmac = new byte[HmacSize];
                    Buffer.BlockCopy(input, pos, hmac, 0, HmacSize);
                    // Re-derive keys
                    try
                    {
                        aesKey = DeriveSubKey(MasterKey, salt, "enc", AesKeySize);
                        hmacKey = DeriveSubKey(MasterKey, salt, "auth", HmacSize);
                    }
                    catch (Exception ex)
                    {
                        throw new CryptographicException(GetFormattedErrorMessage("AES_KeyDerivationFailedDecrypt", ex.Message), ex);
                    }
                    // Recompute HMAC(iv || ciphertext)
                    byte[] ivAndCipher = new byte[iv.Length + cipherBytes.Length];
                    Buffer.BlockCopy(iv, 0, ivAndCipher, 0, iv.Length);
                    Buffer.BlockCopy(cipherBytes, 0, ivAndCipher, iv.Length, cipherBytes.Length);
                    byte[] computedHmac;
                    using (var h = new HMACSHA512(hmacKey))
                    {
                        computedHmac = h.ComputeHash(ivAndCipher);
                    }
                    // Constant-time comparison (prevents timing attacks)
                    if (!FixedTimeEquals(hmac, computedHmac))
                    {
                        throw new CryptographicException(GetErrorMessage("AES_HMACValidationFailed"));
                    }
                    // Decrypt
                    using (var aes = Aes.Create())
                    {
                        aes.Mode = CipherMode.CBC;
                        aes.Padding = PaddingMode.PKCS7;
                        aes.KeySize = 256;
                        aes.BlockSize = 128;
                        aes.Key = aesKey;
                        aes.IV = iv;
                        using (var ms = new MemoryStream())
                        {
                            using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                            {
                                cs.Write(cipherBytes, 0, cipherBytes.Length);
                                cs.FlushFinalBlock();
                                plainBytes = ms.ToArray();
                            }
                        }
                    }
                    try
                    {
                        return StrictUtf8.GetString(plainBytes);
                    }
                    catch (DecoderFallbackException ex)
                    {
                        var error = new CryptographicException(GetFormattedErrorMessage("AES_InvalidUTF8", ex.Message), ex);
                        error.Data["AstelSecurityLanguageKey"] = "invalid_text_encoding";
                        throw error;
                    }
                }
                catch (CryptographicException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new CryptographicException(GetFormattedErrorMessage("AES_DecryptionFailed", ex.Message), ex);
                }
                finally
                {
                    // Secure cleanup of sensitive data
                    if (aesKey != null)
                        Array.Clear(aesKey, 0, aesKey.Length);
                    if (hmacKey != null)
                        Array.Clear(hmacKey, 0, hmacKey.Length);
                    if (plainBytes != null)
                        Array.Clear(plainBytes, 0, plainBytes.Length);
                }
            }

            // ============================================================
            // HKDF-HMAC-SHA512 KEY DERIVATION (RFC 5869)
            // Extract-and-Expand approach
            // ============================================================

            private static byte[] HKDF_SHA512(byte[] inputKeyMaterial, byte[] salt, byte[] info, int outputLength)
            {
                // Validate inputs
                if (inputKeyMaterial == null)
                    throw new ArgumentNullException(nameof(inputKeyMaterial), GetErrorMessage("HKDF_InputKeyNull"));
                if (outputLength <= 0)
                    throw new ArgumentOutOfRangeException(nameof(outputLength), GetErrorMessage("HKDF_OutputLengthInvalid"));
                if (outputLength > 255 * 64)
                    throw new ArgumentOutOfRangeException(GetErrorMessage("HKDF_OutputLengthTooLarge"));
                // Handle null inputs
                if (salt == null || salt.Length == 0)
                    salt = new byte[64];
                if (info == null)
                    info = new byte[0];
                byte[] prk = null;
                byte[] previousT = new byte[0];
                try
                {
                    // HKDF-Extract
                    using (var hkdfExtract = new HMACSHA512(salt))
                    {
                        prk = hkdfExtract.ComputeHash(inputKeyMaterial);
                    }
                    // HKDF-Expand
                    byte[] okm = new byte[outputLength];
                    int iterations = (outputLength + 63) / 64;
                    for (int i = 0; i < iterations; i++)
                    {
                        byte[] t = null;
                        try
                        {
                            using (var hkdfExpand = new HMACSHA512(prk))
                            {
                                using (var ms = new MemoryStream())
                                {
                                    ms.Write(previousT, 0, previousT.Length);
                                    ms.Write(info, 0, info.Length);
                                    ms.WriteByte((byte)(i + 1));
                                    t = hkdfExpand.ComputeHash(ms.ToArray());
                                }
                            }
                            int toCopy = Math.Min(64, outputLength - (i * 64));
                            Buffer.BlockCopy(t, 0, okm, i * 64, toCopy);
                            if (previousT.Length > 0)
                            {
                                Array.Clear(previousT, 0, previousT.Length);
                            }
                            previousT = t;
                            t = null;
                        }
                        finally
                        {
                            if (t != null)
                                Array.Clear(t, 0, t.Length);
                        }
                    }
                    return okm;
                }
                finally
                {
                    if (prk != null)
                        Array.Clear(prk, 0, prk.Length);
                    if (previousT != null && previousT.Length > 0)
                        Array.Clear(previousT, 0, previousT.Length);
                }
            }

            // ============================================================
            // SUBKEY DERIVATION (Enhanced with HKDF)
            // ============================================================

            private static byte[] DeriveSubKey(byte[] masterKey, byte[] salt, string info, int outputLength)
            {
                if (masterKey == null)
                    throw new ArgumentNullException(nameof(masterKey), GetErrorMessage("DeriveSubKey_MasterKeyNull"));
                if (salt == null)
                    throw new ArgumentNullException(nameof(salt), GetErrorMessage("DeriveSubKey_SaltNull"));
                if (string.IsNullOrEmpty(info))
                    throw new ArgumentException(GetErrorMessage("DeriveSubKey_InfoEmpty"), nameof(info));
                byte[] infoBytes = null;
                try
                {
                    infoBytes = Encoding.UTF8.GetBytes(info);
                    return HKDF_SHA512(masterKey, salt, infoBytes, outputLength);
                }
                finally
                {
                    if (infoBytes != null)
                        Array.Clear(infoBytes, 0, infoBytes.Length);
                }
            }

            // ============================================================
            // CONSTANT-TIME COMPARISON
            // ============================================================

            public static bool FixedTimeEquals(byte[] a, byte[] b)
            {
                if (a == null || b == null || a.Length != b.Length)
                {
                    return false;
                }
                int diff = 0;
                for (int i = 0; i < a.Length; i++)
                {
                    diff |= a[i] ^ b[i];
                }
                return diff == 0;
            }

            // Authenticate canonical logical content using a distinct HKDF purpose.
            internal static byte[] ComputeCurrentVaultMac(XDocument doc)
            {
                lock (_keyLock)
                {
                    if (MasterKey == null)
                        throw new InvalidOperationException(GetErrorMessage("AES_MasterKeyNotSet"));
                    return ComputeVaultMac(doc, MasterKey);
                }
            }

            internal static byte[] ComputeVaultMac(XDocument doc, byte[] key)
            {
                if (key == null || key.Length != AesKeySize)
                    throw new ArgumentException("Invalid vault key.", nameof(key));
                byte[] salt = Convert.FromBase64String(doc.Root.Attribute("AS").Value);
                byte[] macKey = null;
                try
                {
                    macKey = DeriveSubKey(key, salt, "Astel/v3/vault/document-auth", HmacSize);
                    using (var hmac = new HMACSHA512(macKey))
                    using (var stream = new CryptoStream(Stream.Null, hmac, CryptoStreamMode.Write))
                    {
                        using (var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true))
                        {
                            writer.Write("Astel-vault-v3");
                            foreach (string name in VaultHeaderNames)
                            {
                                writer.Write(name);
                                writer.Write(doc.Root.Attribute(name).Value);
                            }
                            var rows = doc.Root.Elements("Data").ToList();
                            writer.Write(rows.Count);
                            foreach (var row in rows)
                            {
                                writer.Write("Data");
                                foreach (string name in VaultFieldNames)
                                {
                                    writer.Write(name);
                                    writer.Write(row.Element(name).Value);
                                }
                            }
                        }
                        stream.FlushFinalBlock();
                        return hmac.Hash;
                    }
                }
                finally
                {
                    Array.Clear(salt, 0, salt.Length);
                    if (macKey != null) Array.Clear(macKey, 0, macKey.Length);
                }
            }

            // ============================================================
            // TEMPORARY KEY CHANGE (For Import)
            // ============================================================

            public static T WithTempKey<T>(byte[] tempKey, Func<T> action)
            {
                if (tempKey == null)
                    throw new ArgumentNullException(nameof(tempKey), GetErrorMessage("TempKey_Null"));
                if (tempKey.Length != AesKeySize)
                    throw new ArgumentException(string.Format(GetErrorMessage("AES_KeyLengthInvalid"), AesKeySize, AesKeySize * 8), nameof(tempKey));
                if (action == null)
                    throw new ArgumentNullException(nameof(action));
                lock (_keyLock)
                {
                    byte[] oldKey = null;
                    if (MasterKey != null)
                    {
                        oldKey = (byte[])MasterKey.Clone();
                        Array.Clear(MasterKey, 0, MasterKey.Length);
                    }
                    try
                    {
                        MasterKey = (byte[])tempKey.Clone();
                        return action();
                    }
                    finally
                    {
                        if (MasterKey != null)
                        {
                            Array.Clear(MasterKey, 0, MasterKey.Length);
                        }
                        MasterKey = oldKey;
                    }
                }
            }

        }

        // ============================================================
        // PBKDF2-HMAC-SHA512 (.NET Framework implementation)
        // ============================================================

        public static byte[] PBKDF2_HMAC_SHA512(string password, byte[] salt, int iterations, int outputBytes)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (salt == null || salt.Length < 8) throw new ArgumentException("Invalid PBKDF2 salt.", nameof(salt));
            if (iterations <= 0 || iterations > MaxVaultIterations) throw new ArgumentOutOfRangeException(nameof(iterations));
            if (outputBytes <= 0 || outputBytes > 128) throw new ArgumentOutOfRangeException(nameof(outputBytes));
            byte[] passwordBytes = EncodeStrictText(password);
            try
            {
                using (var kdf = new Rfc2898DeriveBytes(passwordBytes, salt, iterations, HashAlgorithmName.SHA512))
                {
                    return kdf.GetBytes(outputBytes);
                }
            }
            finally
            {
                Array.Clear(passwordBytes, 0, passwordBytes.Length);
            }
        }

        // ============================================================
        // VAULT MASTER KEY DERIVATION (v3)
        // ============================================================
        // PBKDF2-HMAC-SHA512(password, AS, IT, 64)
        //   [0..31]  = AES-256 field-encryption master key
        //   [32..63] = verifier (PV)

        public static (byte[] Key, byte[] Verifier) DeriveVaultKey(string password, byte[] salt, int iterations)
        {
            if (salt == null || salt.Length != VaultSaltSize)
                throw new ArgumentException("Invalid vault salt.", nameof(salt));
            if (iterations < VaultIterations || iterations > MaxVaultIterations)
                throw new ArgumentOutOfRangeException(nameof(iterations));
            byte[] derived = null;
            try
            {
                derived = PBKDF2_HMAC_SHA512(password, salt, iterations, 64);
                byte[] key = new byte[32];
                byte[] verifier = new byte[32];
                Buffer.BlockCopy(derived, 0, key, 0, 32);
                Buffer.BlockCopy(derived, 32, verifier, 0, 32);
                return (key, verifier);
            }
            finally
            {
                if (derived != null)
                    Array.Clear(derived, 0, derived.Length);
            }
        }

        // ============================================================
        // ATOMIC XML SAVE
        // ============================================================

        // Read a bounded file snapshot, disallowing external entities and DTDs.
        private static InvalidDataException VaultDataError(string key, string technicalMessage)
        {
            var error = new InvalidDataException(technicalMessage);
            error.Data["AstelSecurityLanguageKey"] = key;
            return error;
        }

        public static XDocument LoadVaultDocument(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
            {
                if (stream.Length <= 0 || stream.Length > MaxVaultFileBytes)
                    throw VaultDataError("vault_file_size_invalid", "Invalid vault file size.");
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = MaxVaultFileBytes,
                    MaxCharactersFromEntities = 0,
                    IgnoreWhitespace = true
                };
                using (var reader = XmlReader.Create(stream, settings))
                    return XDocument.Load(reader, LoadOptions.None);
            }
        }

        private static bool TryDecodeCanonicalBase64(string value, int expectedLength, out byte[] bytes)
        {
            bytes = null;
            if (string.IsNullOrEmpty(value) || value.Length != ((expectedLength + 2) / 3) * 4)
                return false;
            try
            {
                bytes = Convert.FromBase64String(value);
                if (bytes.Length == expectedLength && Convert.ToBase64String(bytes) == value)
                    return true;
                Array.Clear(bytes, 0, bytes.Length);
                bytes = null;
                return false;
            }
            catch (FormatException) { return false; }
        }

        private static bool OnlyElementsAndWhiteSpace(XContainer container)
        {
            return container.Nodes().All(n => n is XElement ||
                (n.GetType() == typeof(XText) && string.IsNullOrWhiteSpace(((XText)n).Value)));
        }

        private static bool IsSimpleTextElement(XElement element)
        {
            return !element.HasAttributes && element.Nodes().All(n => n.GetType() == typeof(XText));
        }

        private static bool IsValidFieldPayload(string encoded)
        {
            if (string.IsNullOrEmpty(encoded) || encoded.Length < 152 || (encoded.Length & 3) != 0 ||
                encoded.Any(char.IsWhiteSpace))
                return false;
            try
            {
                byte[] bytes = Convert.FromBase64String(encoded);
                int cipherLength = bytes.Length - 1 - 16 - 16 - 64;
                return bytes.Length >= 113 && bytes[0] == 0x02 && cipherLength >= 16 &&
                    (cipherLength & 15) == 0 && Convert.ToBase64String(bytes) == encoded;
            }
            catch (FormatException) { return false; }
        }

        private static bool ValidateVaultShape(XDocument doc, bool requireMac)
        {
            if (doc == null || doc.Root == null || doc.Root.Name != "Datas" ||
                !OnlyElementsAndWhiteSpace(doc) || !OnlyElementsAndWhiteSpace(doc.Root))
                return false;
            var root = doc.Root;
            if (root.Attributes().Any(a => a.Name.NamespaceName != "" ||
                (a.Name.LocalName != VaultMacAttribute && !VaultHeaderNames.Contains(a.Name.LocalName))))
                return false;
            if (VaultHeaderNames.Any(name => root.Attribute(name) == null) ||
                (requireMac && root.Attribute(VaultMacAttribute) == null) ||
                root.Attribute("V").Value != VaultVersion || root.Attribute("KDF").Value != VaultKDF ||
                string.IsNullOrWhiteSpace(root.Attribute("SV").Value) || root.Attribute("SV").Value.Length > 128)
                return false;
            if (!int.TryParse(root.Attribute("IT").Value, NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) ||
                iterations < VaultIterations || iterations > MaxVaultIterations ||
                iterations.ToString(CultureInfo.InvariantCulture) != root.Attribute("IT").Value)
                return false;
            byte[] decoded = null;
            try
            {
                if (!TryDecodeCanonicalBase64(root.Attribute("AS").Value, VaultSaltSize, out decoded)) return false;
                Array.Clear(decoded, 0, decoded.Length);
                if (!TryDecodeCanonicalBase64(root.Attribute("PV").Value, VaultVerifierSize, out decoded)) return false;
                Array.Clear(decoded, 0, decoded.Length);
                if (root.Attribute(VaultMacAttribute) != null &&
                    !TryDecodeCanonicalBase64(root.Attribute(VaultMacAttribute).Value, 64, out decoded))
                    return false;
            }
            finally
            {
                if (decoded != null) Array.Clear(decoded, 0, decoded.Length);
            }
            var ids = new HashSet<int>();
            foreach (var row in root.Elements())
            {
                if (row.Name != "Data" || row.HasAttributes || !OnlyElementsAndWhiteSpace(row))
                    return false;
                var fields = row.Elements().ToList();
                if (fields.Count != VaultFieldNames.Length ||
                    fields.Any(f => f.Name.NamespaceName != "" || !VaultFieldNames.Contains(f.Name.LocalName) || !IsSimpleTextElement(f)) ||
                    VaultFieldNames.Any(name => fields.Count(f => f.Name == name) != 1))
                    return false;
                string idText = row.Element("ID").Value;
                if (!int.TryParse(idText, NumberStyles.None, CultureInfo.InvariantCulture, out int id) ||
                    id <= 0 || id.ToString(CultureInfo.InvariantCulture) != idText || !ids.Add(id))
                    return false;
                foreach (string name in VaultFieldNames.Skip(1))
                {
                    if (!IsValidFieldPayload(row.Element(name).Value))
                        return false;
                }
            }
            return true;
        }

        // Only a structurally valid, bounded v3 header can supply KDF parameters.
        // Authentication still requires VerifyVault after deriving the key.
        public static bool TryReadVaultHeader(XDocument doc, out byte[] salt, out int iterations, out byte[] verifier)
        {
            salt = null;
            verifier = null;
            iterations = 0;
            if (!ValidateVaultShape(doc, true))
                return false;
            salt = Convert.FromBase64String(doc.Root.Attribute("AS").Value);
            verifier = Convert.FromBase64String(doc.Root.Attribute("PV").Value);
            iterations = int.Parse(doc.Root.Attribute("IT").Value, CultureInfo.InvariantCulture);
            return true;
        }

        // Password failures and vault/input/environment errors are distinct.
        // A verifier mismatch without a previously trusted key cannot establish
        // whether the password or authenticated header metadata was altered.
        internal enum VaultUnlockStatus
        {
            Success,
            WrongPassword,
            InvalidFormat,
            AuthenticationFailed,
            AccessDenied,
            FileUnavailable,
            InvalidData,
            InvalidEncoding,
            FileOperationFailed,
            OperationFailed,
            RollbackDetected,
            RevisionAnchorUnavailable
        }

        internal static VaultUnlockStatus TryUnlockVault(string path, string password, out XDocument document, out byte[] key,
            bool requireCurrentSession = false, bool allowRollbackRecovery = false)
        {
            document = null;
            key = null;
            byte[] salt = null, storedVerifier = null, derived = null, verifier = null;
            try
            {
                // Reject malformed password text before any password comparison.
                StrictUtf8.GetByteCount(password);
                XDocument snapshot = LoadVaultDocument(path);
                if (!TryReadVaultHeader(snapshot, out salt, out int iterations, out storedVerifier))
                    return VaultUnlockStatus.InvalidFormat;
                if (requireCurrentSession && !VerifyVault(snapshot))
                    return VaultUnlockStatus.AuthenticationFailed;
                (derived, verifier) = DeriveVaultKey(password, salt, iterations);
                if (!TS_AES_Encryption.FixedTimeEquals(verifier, storedVerifier))
                    return VaultUnlockStatus.WrongPassword;
                if (!VerifyVault(snapshot, derived))
                    return VaultUnlockStatus.AuthenticationFailed;
                VaultUnlockStatus status = VaultUnlockStatus.Success;
                if (IsActiveVaultPath(path))
                {
                    bool mayRecover = allowRollbackRecovery && !requireCurrentSession;
                    try
                    {
                        lock (VaultOperationLock)
                            CheckRevisionTag(GetVaultRevisionTag(snapshot), mayRecover);
                    }
                    catch (Exception ex)
                    {
                        status = ClassifyVaultException(ex);
                        if (!mayRecover || (status != VaultUnlockStatus.RollbackDetected &&
                            status != VaultUnlockStatus.RevisionAnchorUnavailable))
                            return status;
                    }
                }
                document = snapshot;
                key = derived;
                derived = null; // success or explicit recovery transfers ownership; never publishes it.
                return status;
            }
            catch (Exception ex)
            {
                return ClassifyVaultException(ex);
            }
            finally
            {
                if (salt != null) Array.Clear(salt, 0, salt.Length);
                if (storedVerifier != null) Array.Clear(storedVerifier, 0, storedVerifier.Length);
                if (verifier != null) Array.Clear(verifier, 0, verifier.Length);
                if (derived != null) Array.Clear(derived, 0, derived.Length);
            }
        }

        internal static VaultUnlockStatus ClassifyVaultException(Exception error)
        {
            string revisionKey = error.Data["AstelSecurityLanguageKey"] as string;
            if (revisionKey == RollbackKey) return VaultUnlockStatus.RollbackDetected;
            if (revisionKey == RevisionUnavailableKey) return VaultUnlockStatus.RevisionAnchorUnavailable;
            if (error is EncoderFallbackException || error is DecoderFallbackException ||
                string.Equals(error.Data["AstelSecurityLanguageKey"] as string, "invalid_text_encoding", StringComparison.Ordinal))
                return VaultUnlockStatus.InvalidEncoding;
            if (error is UnauthorizedAccessException || error is SecurityException)
                return VaultUnlockStatus.AccessDenied;
            if (error is FileNotFoundException || error is DirectoryNotFoundException)
                return VaultUnlockStatus.FileUnavailable;
            if (error is InvalidDataException || error is XmlException)
                return VaultUnlockStatus.InvalidData;
            if (error is CryptographicException)
                return VaultUnlockStatus.AuthenticationFailed;
            if (error is IOException)
                return VaultUnlockStatus.FileOperationFailed;
            return VaultUnlockStatus.OperationFailed;
        }

        internal static string VaultUnlockErrorKey(VaultUnlockStatus status)
        {
            switch (status)
            {
                case VaultUnlockStatus.InvalidFormat: return "vault_format_invalid";
                case VaultUnlockStatus.AuthenticationFailed: return "vault_authentication_failed";
                case VaultUnlockStatus.AccessDenied: return "access_denied";
                case VaultUnlockStatus.FileUnavailable: return "file_unavailable";
                case VaultUnlockStatus.InvalidData: return "invalid_data";
                case VaultUnlockStatus.InvalidEncoding: return "invalid_text_encoding";
                case VaultUnlockStatus.FileOperationFailed: return "file_operation_failed";
                case VaultUnlockStatus.RollbackDetected: return RollbackKey;
                case VaultUnlockStatus.RevisionAnchorUnavailable: return RevisionUnavailableKey;
                default: return "operation_failed";
            }
        }

        public static bool VerifyVault(XDocument doc, byte[] key)
        {
            if (key == null || key.Length != 32 || !ValidateVaultShape(doc, true))
                return false;
            return VerifyVaultMac(doc, () => TS_AES_Encryption.ComputeVaultMac(doc, key));
        }

        public static bool VerifyVault(XDocument doc)
        {
            if (!ValidateVaultShape(doc, true))
                return false;
            return VerifyVaultMac(doc, () => TS_AES_Encryption.ComputeCurrentVaultMac(doc));
        }

        private static bool VerifyVaultMac(XDocument doc, Func<byte[]> computeMac)
        {
            byte[] expected = null;
            byte[] actual = null;
            try
            {
                expected = Convert.FromBase64String(doc.Root.Attribute(VaultMacAttribute).Value);
                actual = computeMac();
                return TS_AES_Encryption.FixedTimeEquals(expected, actual);
            }
            catch (CryptographicException) { return false; }
            catch (InvalidOperationException) { return false; }
            finally
            {
                if (expected != null) Array.Clear(expected, 0, expected.Length);
                if (actual != null) Array.Clear(actual, 0, actual.Length);
            }
        }

        // Local DPAPI-protected revision journal. It is intentionally not part of
        // exported/backup vaults. A same-user attacker who rolls back both files,
        // or deletes the journal to force first-run bootstrap, is outside this guarantee.
        internal static string VaultRevisionAnchorPathOverride = null;
        private static readonly string OriginalActiveVaultPath = ts_data_xml_path;
        private const string RevisionUnavailableKey = "vault_revision_anchor_unavailable";
        private const string RollbackKey = "vault_rollback_detected";

        private sealed class RevisionState
        {
            internal readonly string Current;
            internal readonly string Pending;
            internal RevisionState(string current, string pending)
            {
                Current = current;
                Pending = pending;
            }
        }

        private static bool IsActiveVaultPath(string path)
        {
            return string.Equals(Path.GetFullPath(path), Path.GetFullPath(ts_data_xml_path), StringComparison.OrdinalIgnoreCase);
        }

        private static byte[] RevisionEntropy()
        {
            return Encoding.UTF8.GetBytes("Astel.VaultRevision.v1|" + Path.GetFullPath(ts_data_xml_path).ToUpperInvariant());
        }

        private static string RevisionAnchorPath()
        {
            if (!string.IsNullOrEmpty(VaultRevisionAnchorPathOverride))
                return Path.GetFullPath(VaultRevisionAnchorPathOverride);
            string anchorDirectory;
            if (!string.Equals(Path.GetFullPath(ts_data_xml_path), Path.GetFullPath(OriginalActiveVaultPath), StringComparison.OrdinalIgnoreCase))
                anchorDirectory = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(ts_data_xml_path)), ".astel-revision");
            else
                anchorDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TSApps", "Astel", "VaultRevision");
            if (string.IsNullOrWhiteSpace(anchorDirectory) || !Path.IsPathRooted(anchorDirectory))
                throw VaultDataError(RevisionUnavailableKey, "Local revision directory is unavailable.");
            byte[] entropy = RevisionEntropy();
            using (var hash = SHA256.Create())
                return Path.Combine(anchorDirectory, BitConverter.ToString(hash.ComputeHash(entropy)).Replace("-", "") + ".bin");
        }

        private static InvalidDataException RevisionError(Exception inner)
        {
            var error = new InvalidDataException("The local vault revision anchor is unavailable or invalid.", inner);
            error.Data["AstelSecurityLanguageKey"] = RevisionUnavailableKey;
            return error;
        }

        internal static string GetVaultRevisionTag(XDocument doc)
        {
            string tag = doc?.Root?.Attribute(VaultMacAttribute)?.Value;
            if (!TryDecodeCanonicalBase64(tag, 64, out byte[] decoded))
                throw VaultDataError("vault_format_invalid", "Invalid vault revision MAC.");
            Array.Clear(decoded, 0, decoded.Length);
            return tag;
        }

        private static RevisionState ReadRevisionAnchor()
        {
            try
            {
                string path = RevisionAnchorPath();
                byte[] wrapped;
                try
                {
                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                    {
                        if (stream.Length < 1 || stream.Length > 65536)
                            throw new InvalidDataException("Invalid revision anchor size.");
                        wrapped = new byte[(int)stream.Length];
                        int offset = 0;
                        while (offset < wrapped.Length)
                        {
                            int read = stream.Read(wrapped, offset, wrapped.Length - offset);
                            if (read == 0) throw new EndOfStreamException();
                            offset += read;
                        }
                    }
                }
                catch (FileNotFoundException) { return null; }
                catch (DirectoryNotFoundException) { return null; }
                byte[] plain = ProtectedData.Unprotect(wrapped, RevisionEntropy(), DataProtectionScope.CurrentUser);
                try
                {
                    if (plain.Length < 5 || plain[0] != 65 || plain[1] != 86 || plain[2] != 82 || plain[3] != 1)
                        throw new InvalidDataException("Invalid revision anchor magic.");
                    byte flags = plain[4];
                    if (flags < 1 || flags > 3 || plain.Length != 5 + ((flags & 1) != 0 ? 64 : 0) + ((flags & 2) != 0 ? 64 : 0))
                        throw new InvalidDataException("Invalid revision anchor fields.");
                    int index = 5;
                    string current = null, pending = null;
                    if ((flags & 1) != 0) { current = Convert.ToBase64String(plain, index, 64); index += 64; }
                    if ((flags & 2) != 0) pending = Convert.ToBase64String(plain, index, 64);
                    return new RevisionState(current, pending);
                }
                finally { Array.Clear(plain, 0, plain.Length); }
            }
            catch (Exception ex) { throw RevisionError(ex); }
        }

        private static void WriteRevisionAnchor(RevisionState state)
        {
            byte[] plain = null;
            string temp = null;
            bool ownTemp = false;
            try
            {
                if (state.Current == null && state.Pending == null)
                    throw new InvalidDataException("Empty revision anchor.");
                int flags = (state.Current != null ? 1 : 0) | (state.Pending != null ? 2 : 0);
                plain = new byte[5 + (state.Current != null ? 64 : 0) + (state.Pending != null ? 64 : 0)];
                plain[0] = 65; plain[1] = 86; plain[2] = 82; plain[3] = 1; plain[4] = (byte)flags;
                int index = 5;
                if (state.Current != null)
                {
                    if (!TryDecodeCanonicalBase64(state.Current, 64, out byte[] current)) throw new InvalidDataException("Invalid current revision.");
                    Buffer.BlockCopy(current, 0, plain, index, 64); Array.Clear(current, 0, current.Length); index += 64;
                }
                if (state.Pending != null)
                {
                    if (!TryDecodeCanonicalBase64(state.Pending, 64, out byte[] pending)) throw new InvalidDataException("Invalid pending revision.");
                    Buffer.BlockCopy(pending, 0, plain, index, 64); Array.Clear(pending, 0, pending.Length);
                }
                byte[] protectedBytes = ProtectedData.Protect(plain, RevisionEntropy(), DataProtectionScope.CurrentUser);
                string path = RevisionAnchorPath(), directory = Path.GetDirectoryName(path);
                Directory.CreateDirectory(directory);
                temp = Path.Combine(directory, "." + Guid.NewGuid().ToString("N") + ".revision.tmp");
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    ownTemp = true;
                    stream.Write(protectedBytes, 0, protectedBytes.Length);
                    stream.Flush(true);
                }
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
                ownTemp = false;
            }
            catch (Exception ex) { throw RevisionError(ex); }
            finally
            {
                if (plain != null) Array.Clear(plain, 0, plain.Length);
                if (ownTemp)
                {
                    try { File.Delete(temp); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }

        private static void CheckRevisionTag(string tag, bool allowBootstrap)
        {
            RevisionState state = ReadRevisionAnchor();
            if (state == null)
            {
                if (!allowBootstrap) throw RevisionError(new InvalidDataException("Revision anchor missing."));
                WriteRevisionAnchor(new RevisionState(tag, null));
                return;
            }
            if (!string.Equals(tag, state.Current, StringComparison.Ordinal) &&
                !string.Equals(tag, state.Pending, StringComparison.Ordinal))
                throw VaultDataError(RollbackKey, "The authenticated vault revision does not match the local anchor.");
            // Resolve either side of an interrupted commit. An ordinary crash
            // before/after replacing the vault is recoverable without a reset.
            if (state.Pending != null)
                WriteRevisionAnchor(new RevisionState(tag, null));
        }

        // Call after authenticating the active snapshot with the running key.
        // Only successful login may bootstrap a missing anchor.
        internal static void EnsureActiveVaultRevision(XDocument doc)
        {
            lock (VaultOperationLock)
                CheckRevisionTag(GetVaultRevisionTag(doc), false);
        }

        internal static void AcceptAuthenticatedRollback(XDocument approved, byte[] key, bool resetUnavailableAnchor = false)
        {
            if (!VerifyVault(approved, key))
                throw VaultDataError("vault_authentication_failed", "The approved vault failed authentication.");
            string approvedTag = GetVaultRevisionTag(approved);
            lock (VaultOperationLock)
            {
                XDocument disk = LoadVaultDocument(ts_data_xml_path);
                if (!VerifyVault(disk, key) || !string.Equals(GetVaultRevisionTag(disk), approvedTag, StringComparison.Ordinal))
                    throw VaultDataError("vault_snapshot_changed", "The active vault changed before recovery.");
                // Never silently reset an unavailable journal when the user
                // approved only accepting a different authenticated revision.
                if (!resetUnavailableAnchor && ReadRevisionAnchor() == null)
                    throw RevisionError(new InvalidDataException("Revision anchor missing."));
                WriteRevisionAnchor(new RevisionState(approvedTag, null));
            }
        }

        private static void EnsureActiveVaultMissing(string path)
        {
            // File.Exists masks access errors and directories. Only genuine
            // absence permits first-time/fresh creation.
            try { File.GetAttributes(path); }
            catch (FileNotFoundException) { return; }
            catch (DirectoryNotFoundException) { return; }
            throw new IOException("The active vault already exists.");
        }

        // Call only after the user explicitly confirms a fresh empty vault
        // because the previously anchored vault file is missing. Never replace
        // an existing file, including one appearing after this check.
        internal static void TSXmlAtomicCreateFreshAfterMissingVault(XDocument doc, string path, byte[] key)
        {
            if (!IsActiveVaultPath(path)) throw new ArgumentException("Fresh creation must target the active vault.", nameof(path));
            if (key == null || key.Length != 32) throw new ArgumentException("Invalid vault key.", nameof(key));
            if (!ValidateVaultShape(doc, false) || doc.Root.Elements().Any())
                throw VaultDataError("vault_format_invalid", "Fresh creation requires an empty vault.");

            lock (VaultOperationLock)
            {
                EnsureActiveVaultMissing(path);
                RevisionState previous;
                try { previous = ReadRevisionAnchor(); }
                catch (InvalidDataException) { previous = null; }
                // An explicit fresh-start confirmation permits discarding a
                // corrupt anchor, but storage/access failure must still fail.
                string oldTag = doc.Root.Attribute(VaultMacAttribute)?.Value;
                byte[] mac = TS_AES_Encryption.ComputeVaultMac(doc, key);
                string next;
                try { next = Convert.ToBase64String(mac); }
                finally { Array.Clear(mac, 0, mac.Length); }

                EnsureActiveVaultMissing(path);
                WriteRevisionAnchor(new RevisionState(previous?.Current ?? previous?.Pending, next));
                try
                {
                    doc.Root.SetAttributeValue(VaultMacAttribute, next);
                    PersistVaultCore(doc, path, true);
                }
                catch
                {
                    doc.Root.SetAttributeValue(VaultMacAttribute, oldTag);
                    throw;
                }
                CompleteRevisionCommit(next);
            }
        }


        private static void PrepareRevisionCommit(string expected, string next, bool createOnly)
        {
            if (createOnly)
            {
                // A first-ever creation may have crashed after writing the
                // pending journal but before creating the vault. Only that
                // pending-only state can be retried without explicit recovery.
                RevisionState existing = ReadRevisionAnchor();
                if (existing != null && existing.Current != null)
                    throw VaultDataError(RollbackKey, "A previously initialized vault is missing or already exists.");
                EnsureActiveVaultMissing(ts_data_xml_path);
            }
            else
            {
                if (expected == null) throw VaultDataError(RollbackKey, "The preceding revision is required.");
                CheckRevisionTag(expected, false);
            }
            WriteRevisionAnchor(new RevisionState(expected, next));
        }

        private static void CompleteRevisionCommit(string next)
        {
            // If this final write fails, the already-durable pending journal
            // still admits the newly committed exact revision. Do not report
            // the vault commit as failed after replacing it (rekey publishes
            // the new key only on success). A subsequent authenticated read
            // must resolve the journal or show an anchor error.
            try { WriteRevisionAnchor(new RevisionState(next, null)); }
            catch (InvalidDataException) { }
        }

        // Verified source may have been intentionally staged (deduplication/SV)
        // by the caller. The explicit old active MAC, not the source MAC,
        // must match the revision anchor before signing the replacement.
        internal static void TSXmlAtomicRestoreVault(XDocument doc, string path, byte[] key, string expectedCurrentMac)
        {
            if (!IsActiveVaultPath(path)) throw new ArgumentException("Restore must target active vault.", nameof(path));
            if (key == null || key.Length != 32) throw new ArgumentException("Invalid vault key.", nameof(key));
            if (expectedCurrentMac == null) throw VaultDataError(RollbackKey, "The preceding revision is required.");
            SaveVaultCore(doc, path, () => TS_AES_Encryption.ComputeVaultMac(doc, key), false, expectedCurrentMac);
        }


        // Caller verifies the preceding snapshot before mutation. This signs
        // the completed state, not an arbitrary imported document.
        public static void TSXmlAtomicSave(XDocument doc, string path)
        {
            SaveVaultCore(doc, path, () => TS_AES_Encryption.ComputeCurrentVaultMac(doc));
        }

        public static void TSXmlAtomicSave(XDocument doc, string path, byte[] key)
        {
            if (key == null || key.Length != 32) throw new ArgumentException("Invalid vault key.", nameof(key));
            SaveVaultCore(doc, path, () => TS_AES_Encryption.ComputeVaultMac(doc, key));
        }

        // First-time setup must never replace an existing vault, even if a
        // different session creates it between the initial check and write.
        public static void TSXmlAtomicCreate(XDocument doc, string path)
        {
            SaveVaultCore(doc, path, () => TS_AES_Encryption.ComputeCurrentVaultMac(doc), true);
        }

        public static void TSXmlAtomicCreate(XDocument doc, string path, byte[] key)
        {
            if (key == null || key.Length != 32) throw new ArgumentException("Invalid vault key.", nameof(key));
            SaveVaultCore(doc, path, () => TS_AES_Encryption.ComputeVaultMac(doc, key), true);
        }

        private static void SaveVaultCore(XDocument doc, string path, Func<byte[]> computeMac, bool createOnly = false,
            string explicitExpectedCurrentMac = null)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path));
            if (!ValidateVaultShape(doc, false)) throw VaultDataError("vault_format_invalid", "Invalid vault format.");
            lock (VaultOperationLock)
            {
                bool active = IsActiveVaultPath(path);
                string oldTag = doc.Root.Attribute(VaultMacAttribute)?.Value;
                string expected = createOnly ? null : explicitExpectedCurrentMac ?? oldTag;
                byte[] mac = computeMac();
                string next;
                try { next = Convert.ToBase64String(mac); }
                finally { Array.Clear(mac, 0, mac.Length); }
                if (active) PrepareRevisionCommit(expected, next, createOnly);
                doc.Root.SetAttributeValue(VaultMacAttribute, next);
                try { PersistVaultCore(doc, path, createOnly); }
                catch
                {
                    doc.Root.SetAttributeValue(VaultMacAttribute, oldTag);
                    throw;
                }
                if (active) CompleteRevisionCommit(next);
            }
        }

        // The worker owns this loaded, unmodified snapshot. Verify its existing MAC,
        // then persist the exact authenticated contents without signing under another key.
        internal static void TSXmlAtomicCreateAuthenticatedSnapshot(XDocument doc, string path, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!VerifyVault(doc)) throw VaultDataError("vault_authentication_failed", "The vault failed authentication.");
            EnsureActiveVaultRevision(doc);
            token.ThrowIfCancellationRequested();
            PersistVaultCore(doc, path, true);
        }

        // Export the signed snapshot exactly as supplied; authentication is checked
        // before any output is created and the existing MAC is never recomputed.
        internal static void TSXmlAtomicExportAuthenticatedSnapshot(XDocument doc, string destination, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!VerifyVault(doc))
                throw VaultDataError("vault_authentication_failed", "The vault failed authentication.");
            EnsureActiveVaultRevision(doc);
            AtomicExportCore(destination, ts_data_xml_path, file =>
            {
                doc.Save(file);
                if (file.Length > MaxVaultFileBytes)
                    throw VaultDataError("vault_size_exceeded", "Vault exceeds format size limit.");
            }, false, token);
        }

        internal static void TSAtomicExportCsv(string destination, Action<TextWriter> write, CancellationToken token)
        {
            ExportCsvCore(destination, ts_data_xml_path, write, token);
        }

        internal static void ExportCsvCore(string destination, string activePath, Action<TextWriter> write, CancellationToken token)
        {
            if (write == null) throw new ArgumentNullException(nameof(write));
            AtomicExportCore(destination, activePath, file =>
            {
                try
                {
                    using (var writer = new StreamWriter(file, new UTF8Encoding(true, true), 65536, true))
                        write(writer);
                }
                catch (EncoderFallbackException ex)
                {
                    ex.Data["AstelSecurityLanguageKey"] = "invalid_text_encoding";
                    throw;
                }
            }, true, token);
        }

        private static FileSecurity CreatePrivateExportAcl()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var user = identity.User ?? throw VaultDataError("access_denied", "No current Windows user SID.");
                var security = new FileSecurity();
                security.SetOwner(user);
                security.SetAccessRuleProtection(true, false);
                security.AddAccessRule(new FileSystemAccessRule(user,
                    FileSystemRights.FullControl,
                    AccessControlType.Allow));
                return security;
            }
        }

        private static void VerifyPrivateExportAcl(FileStream file)
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var user = identity.User;
                var acl = file.GetAccessControl();
                if (user == null || !user.Equals(acl.GetOwner(typeof(SecurityIdentifier))) ||
                    !acl.AreAccessRulesProtected)
                    throw VaultDataError("access_denied", "The export file could not be restricted to the current user.");
                var rules = acl.GetAccessRules(true, true, typeof(SecurityIdentifier));
                bool fullControl = false;
                foreach (FileSystemAccessRule rule in rules)
                {
                    if (rule.AccessControlType != AccessControlType.Allow) continue;
                    if (!user.Equals(rule.IdentityReference))
                        throw VaultDataError("access_denied", "The export file has an unexpected access rule.");
                    if ((rule.FileSystemRights & FileSystemRights.FullControl) ==
                        FileSystemRights.FullControl)
                        fullControl = true;
                }
                if (!fullControl)
                    throw VaultDataError("access_denied", "The export file has an insufficient private access rule.");
            }
        }

        // Internal explicit activePath parameter enables isolated synthetic tests
        // without accessing the real vault. No path-derived contents are read here.
        internal static void AtomicExportCore(string destination, string activePath, Action<FileStream> write,
            bool sensitive, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string fullPath = ValidateExportDestination(destination, activePath);
            string dir = Path.GetDirectoryName(fullPath);
            string tempPath = Path.Combine(dir, "." + Guid.NewGuid().ToString("N") + ".astel-export.tmp");
            bool ownTemp = false;
            try
            {
                token.ThrowIfCancellationRequested();
                if (sensitive)
                {
                    using (var file = new FileStream(tempPath, FileMode.CreateNew,
                        FileSystemRights.Write |
                        FileSystemRights.ReadPermissions,
                        FileShare.None, 65536, FileOptions.WriteThrough, CreatePrivateExportAcl()))
                    {
                        ownTemp = true;
                        VerifyPrivateExportAcl(file);
                        write(file);
                        token.ThrowIfCancellationRequested();
                        file.Flush(true);
                    }
                }
                else
                {
                    using (var file = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write,
                        FileShare.None, 65536, FileOptions.WriteThrough))
                    {
                        ownTemp = true;
                        write(file);
                        token.ThrowIfCancellationRequested();
                        file.Flush(true);
                    }
                }

                // Recheck path/reparse points and identity as close to commit as possible.
                // Same-directory native rename never uses a copy/delete fallback and keeps
                // the private DACL of the source, unlike File.Replace's ACL preservation.
                ValidateExportDestination(fullPath, activePath);
                token.ThrowIfCancellationRequested();
                if (!MoveFileEx(fullPath: tempPath, newPath: fullPath, flags: 0x1 | 0x8))
                    throw NativeExportError(Marshal.GetLastWin32Error());
                ownTemp = false;
            }
            finally
            {
                if (ownTemp)
                {
                    // A cleanup failure is itself an export failure, not a silent
                    // success. The CSV temporary file remains restricted to the SID.
                    try { File.Delete(tempPath); }
                    catch (IOException ex)
                    {
                        ex.Data["AstelSecurityLanguageKey"] = "file_operation_failed";
                        throw;
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        ex.Data["AstelSecurityLanguageKey"] = "access_denied";
                        throw;
                    }
                }
            }
        }

        internal static string ValidateExportDestination(string destination, string activePath)
        {
            if (string.IsNullOrWhiteSpace(destination)) throw new ArgumentNullException(nameof(destination));
            string full;
            try { full = Path.GetFullPath(destination); }
            catch (ArgumentException) { throw VaultDataError("file_unavailable", "Unsupported export destination."); }
            catch (NotSupportedException) { throw VaultDataError("file_unavailable", "Unsupported export destination."); }
            catch (PathTooLongException) { throw VaultDataError("file_unavailable", "Unsupported export destination."); }
            string active = Path.GetFullPath(activePath);
            if (string.Equals(full, active, StringComparison.OrdinalIgnoreCase))
                throw VaultDataError("export_destination_active_vault", "The export destination is the active vault.");

            // Disallow device namespaces, alternate data streams, and reparse paths.
            // A normal selected directory must already exist.
            if (full.StartsWith(@"\\?\", StringComparison.Ordinal) || full.StartsWith(@"\\.\", StringComparison.Ordinal) ||
                full.IndexOf(':', Path.GetPathRoot(full).Length) >= 0 || string.IsNullOrEmpty(Path.GetFileName(full)))
                throw VaultDataError("file_unavailable", "Unsupported export destination.");

            string dir = Path.GetDirectoryName(full);
            for (string item = dir; !string.IsNullOrEmpty(item); item = Path.GetDirectoryName(item))
            {
                uint attributes = GetFileAttributes(item);
                if (attributes == uint.MaxValue) throw NativeExportError(Marshal.GetLastWin32Error());
                if ((attributes & 0x10) == 0 || (attributes & 0x400) != 0)
                    throw VaultDataError("file_unavailable", "Export directory is not a regular directory.");
            }
            uint attr = GetFileAttributes(full);
            if (attr == uint.MaxValue)
            {
                int error = Marshal.GetLastWin32Error();
                if (error != 2 && error != 3) throw NativeExportError(error);
            }
            else if ((attr & (0x10 | 0x400)) != 0)
                throw VaultDataError("file_unavailable", "Export destination is not a regular file.");

            // Metadata-only access. Existing aliases include hardlinks, case and
            // short-name aliases, and mapped paths to the same physical file.
            using (var activeHandle = OpenExportIdentity(active, false))
            using (var destinationHandle = OpenExportIdentity(full, true))
            {
                if (destinationHandle != null)
                {
                    if (!GetFileInformationByHandle(activeHandle, out ExportFileIdentity a))
                        throw NativeExportError(Marshal.GetLastWin32Error());
                    if (!GetFileInformationByHandle(destinationHandle, out ExportFileIdentity b))
                        throw NativeExportError(Marshal.GetLastWin32Error());
                    if (a.VolumeSerialNumber == b.VolumeSerialNumber &&
                        a.FileIndexHigh == b.FileIndexHigh && a.FileIndexLow == b.FileIndexLow)
                        throw VaultDataError("export_destination_active_vault", "The export destination aliases the active vault.");
                }
            }
            return full;
        }

        private static SafeFileHandle OpenExportIdentity(string path, bool allowMissing)
        {
            var handle = CreateFile(path, 0, 7, IntPtr.Zero, 3, 0, IntPtr.Zero);
            if (!handle.IsInvalid) return handle;
            int error = Marshal.GetLastWin32Error();
            handle.Dispose();
            if (allowMissing && (error == 2 || error == 3)) return null;
            throw NativeExportError(error);
        }

        private static Exception NativeExportError(int error)
        {
            string key = error == 5 ? "access_denied" : (error == 2 || error == 3) ? "file_unavailable" : "file_operation_failed";
            var ex = new IOException("The export file operation failed.", new Win32Exception(error));
            ex.Data["AstelSecurityLanguageKey"] = key;
            return ex;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ExportFileIdentity
        {
            internal uint FileAttributes;
            internal ComTypesFILETIME CreationTime;
            internal ComTypesFILETIME LastAccessTime;
            internal ComTypesFILETIME LastWriteTime;
            internal uint VolumeSerialNumber;
            internal uint FileSizeHigh;
            internal uint FileSizeLow;
            internal uint NumberOfLinks;
            internal uint FileIndexHigh;
            internal uint FileIndexLow;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetFileAttributes(string path);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string fileName, uint desiredAccess,
            uint shareMode, IntPtr securityAttributes, uint creationDisposition, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetFileInformationByHandle(SafeFileHandle file, out ExportFileIdentity information);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool MoveFileEx(string fullPath, string newPath, uint flags);


        private static void PersistVaultCore(XDocument doc, string path, bool createOnly)
        {
            string fullPath = Path.GetFullPath(path);
            string dir = Path.GetDirectoryName(fullPath);
            Directory.CreateDirectory(dir);
            string tempPath = Path.Combine(dir, "." + Path.GetFileName(fullPath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var file = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    doc.Save(file);
                    if (file.Length > MaxVaultFileBytes)
                        throw VaultDataError("vault_size_exceeded", "Vault exceeds format size limit.");
                    file.Flush(true);
                }
                if (!createOnly && File.Exists(fullPath))
                    File.Replace(tempPath, fullPath, null);
                else
                    File.Move(tempPath, fullPath);
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }

        // ============================================================
        // GENERATE SALT
        // ============================================================

        public static string GenerateSalt(int size = 32)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), GetErrorMessage("Salt_SizeInvalid"));
            byte[] salt = new byte[size];
            try
            {
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }
                return Convert.ToBase64String(salt);
            }
            finally
            {
                Array.Clear(salt, 0, salt.Length);
            }
        }

        // ============================================================
        // SAFE URL BUILDER (http/https only)
        // ============================================================

        public static string TryBuildSafeUrl(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            string trimmed = input.Trim();
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out Uri uri))
                return string.Empty;
            if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                return trimmed;
            return string.Empty;
        }

        // ============================================================
        // SECURITY STATE
        // ============================================================

        // ============================================================
        // CLIPBOARD SECURITY: exclude history/sync; clear only our own copy
        // ============================================================
        public static class TSClipboardSecurity
        {
            private const int ClearDelayMs = 30000;
            private const int RetryCount = 10;
            private const int RetryDelayMs = 25;
            internal const uint UnicodeTextFormat = 13;
            internal const string ExcludeFormat = "ExcludeClipboardContentFromMonitorProcessing";
            internal const string HistoryFormat = "CanIncludeInClipboardHistory";
            internal const string CloudFormat = "CanUploadToCloudClipboard";
            internal const string TokenFormat = "Astel.ClipboardOwnership.v1";
            private static readonly object ClipboardGate = new object();
            private static readonly IClipboardPort Native = new NativeClipboardPort();
            private static Ownership current;
            private static ThreadingTimer clearTimer;

            internal sealed class Ownership
            {
                internal readonly byte[] Token;
                internal readonly uint Format;
                internal readonly uint Sequence;
                internal readonly IntPtr Owner;
                private int remainingClearRetries = 5;

                // The timer and explicit cleanup share one bounded retry budget per copy.
                internal int NextClearRetryDelay()
                {
                    if (remainingClearRetries <= 0) return Timeout.Infinite;
                    remainingClearRetries--;
                    return 2000;
                }

                internal Ownership(byte[] token, uint format, uint sequence, IntPtr owner)
                {
                    Token = token;
                    Format = format;
                    Sequence = sequence;
                    Owner = owner;
                }
            }

            internal interface IClipboardPort
            {
                uint Register(string name);
                bool Open(IntPtr owner);
                bool Close();
                bool Empty();
                bool Set(uint format, byte[] bytes);
                byte[] ReadToken(uint format);
                uint Sequence { get; }
                IntPtr Owner { get; }
            }

            internal static byte[] EncodeClipboardText(string text)
            {
                if (text == null) throw new ArgumentNullException(nameof(text));
                if (text.IndexOf('\0') >= 0)
                    throw VaultDataError("invalid_text_encoding", "Clipboard text contains an embedded null.");
                try
                {
                    // CF_UNICODETEXT is UTF-16LE with a terminating NUL.
                    byte[] result = new byte[checked(text.Length * 2 + 2)];
                    try
                    {
                        new UnicodeEncoding(false, false, true).GetBytes(text, 0, text.Length, result, 0);
                        return result;
                    }
                    catch
                    {
                        Array.Clear(result, 0, result.Length);
                        throw;
                    }
                }
                catch (EncoderFallbackException ex)
                {
                    ex.Data["AstelSecurityLanguageKey"] = "invalid_text_encoding";
                    throw;
                }
            }

            private static bool OpenWithRetry(IClipboardPort port, IntPtr owner)
            {
                for (int i = 0; i < RetryCount; i++)
                {
                    if (port.Open(owner)) return true;
                    if (i + 1 < RetryCount) Thread.Sleep(RetryDelayMs);
                }
                return false;
            }

            internal static Ownership Publish(IClipboardPort port, IntPtr owner, byte[] textBytes)
            {
                if (owner == IntPtr.Zero) throw VaultDataError("operation_failed", "A clipboard owner window is required.");
                uint exclude = port.Register(ExcludeFormat);
                uint history = port.Register(HistoryFormat);
                uint cloud = port.Register(CloudFormat);
                uint marker = port.Register(TokenFormat);
                if (exclude == 0 || history == 0 || cloud == 0 || marker == 0)
                    throw VaultDataError("operation_failed", "Clipboard privacy formats could not be registered.");

                byte[] token = new byte[16];
                using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(token);
                if (!OpenWithRetry(port, owner))
                    throw VaultDataError("operation_failed", "The clipboard is busy.");

                bool emptied = false;
                bool published = false;
                uint publicationSequence = 0;
                try
                {
                    if (!port.Empty())
                        throw VaultDataError("operation_failed", "Clipboard could not be emptied.");
                    emptied = true;
                    // Publish all privacy metadata and the random marker before plaintext.
                    if (!port.Set(exclude, new byte[] { 1, 0, 0, 0 }) ||
                        !port.Set(history, new byte[4]) ||
                        !port.Set(cloud, new byte[4]) ||
                        !port.Set(marker, token) ||
                        !port.Set(UnicodeTextFormat, textBytes))
                        throw VaultDataError("operation_failed", "Secure clipboard publication failed.");
                    publicationSequence = port.Sequence;
                    if (publicationSequence == 0)
                        throw VaultDataError("operation_failed", "Clipboard sequence could not be read.");
                    published = true;
                }
                finally
                {
                    try
                    {
                        if (emptied && !published) port.Empty();
                    }
                    finally
                    {
                        if (!port.Close())
                        {
                            // Nothing else can replace clipboard data while our open lock is held.
                            // If closure failed, remove any published secret before retrying close.
                            try
                            {
                                if (emptied) port.Empty();
                            }
                            finally { port.Close(); }
                            throw VaultDataError("operation_failed", "Clipboard could not be closed.");
                        }
                    }
                }
                // Windows can synthesize additional clipboard formats when CloseClipboard
                // commits the transaction. Capture the committed sequence, not the open transaction.
                uint committedSequence = port.Sequence;
                return new Ownership(token, marker, committedSequence == 0 ? publicationSequence : committedSequence, owner);
            }

            internal static bool TryClear(IClipboardPort port, Ownership owned)
            {
                if (owned == null) return true;
                if (!OpenWithRetry(port, IntPtr.Zero)) return false;
                try
                {
                    // Verify under the same open lock used to clear. Never read plaintext.
                    uint sequence = port.Sequence;
                    if (sequence == 0) return false;
                    if (sequence != owned.Sequence) return true;
                    // Do not adopt a replacement published by another window between
                    // closing the write transaction and reading the committed sequence.
                    IntPtr actualOwner = port.Owner;
                    if (actualOwner != IntPtr.Zero && actualOwner != owned.Owner) return true;
                    byte[] token = port.ReadToken(owned.Format);
                    if (token == null) return false;
                    if (token.Length != owned.Token.Length) return true;
                    int difference = 0;
                    for (int i = 0; i < token.Length; i++)
                        difference |= token[i] ^ owned.Token[i];
                    if (difference != 0) return true;
                    return port.Empty();
                }
                finally
                {
                    port.Close();
                }
            }

            public static void CopyText(string text) => CopyTextCore(text, GetActiveWindow());

            private static void CopyTextCore(string text, IntPtr owner)
            {
                byte[] bytes = EncodeClipboardText(text);
                try
                {
                    lock (ClipboardGate)
                    {
                        Ownership owned = Publish(Native, owner, bytes);
                        clearTimer?.Dispose();
                        current = owned;
                        clearTimer = new ThreadingTimer(OnClearDue, owned, ClearDelayMs, Timeout.Infinite);
                    }
                }
                finally
                {
                    Array.Clear(bytes, 0, bytes.Length);
                }
            }

            private static void OnClearDue(object state)
            {
                lock (ClipboardGate)
                {
                    if (!ReferenceEquals(state, current)) return;
                    ClearCurrent();
                }
            }

            private static void ClearCurrent()
            {
                clearTimer?.Dispose();
                clearTimer = null;
                try
                {
                    if (TryClear(Native, current)) current = null;
                }
                catch { }

                // Retry transient contention with token-only state, never plaintext.
                // After the bounded budget, retain the token for explicit lock/exit cleanup.
                if (current != null)
                {
                    int delay = current.NextClearRetryDelay();
                    if (delay != Timeout.Infinite)
                        clearTimer = new ThreadingTimer(OnClearDue, current, delay, Timeout.Infinite);
                }
            }

            public static void ClearOwnClipboardIfPresent()
            {
                lock (ClipboardGate) ClearCurrent();
            }

            private static readonly ConditionalWeakTable<TextBoxBase, ProtectedTextBox> ProtectedBoxes =
                new ConditionalWeakTable<TextBoxBase, ProtectedTextBox>();

            public static void ProtectTextBox(TextBoxBase textBox, Action onCopyFailed, Func<string, string> localize, Func<bool> canCopy = null)
            {
                if (textBox == null) throw new ArgumentNullException(nameof(textBox));
                if (localize == null) throw new ArgumentNullException(nameof(localize));
                ProtectedBoxes.GetValue(textBox, box => new ProtectedTextBox(box, onCopyFailed, localize, canCopy));
            }

            internal enum EditAction { None, Copy, Cut, Paste, SelectAll, Undo, Delete }

            internal static EditAction ClassifyEditKey(Keys key, bool control, bool shift, bool alt)
            {
                if (alt) return !control && !shift && key == Keys.Back ? EditAction.Undo : EditAction.None;
                if (control && !shift)
                {
                    if (key == Keys.C || key == Keys.Insert) return EditAction.Copy;
                    if (key == Keys.X) return EditAction.Cut;
                    if (key == Keys.V) return EditAction.Paste;
                    if (key == Keys.A) return EditAction.SelectAll;
                    if (key == Keys.Z) return EditAction.Undo;
                }
                if (!control && shift)
                {
                    if (key == Keys.Delete) return EditAction.Cut;
                    if (key == Keys.Insert) return EditAction.Paste;
                }
                return EditAction.None;
            }

            internal static bool IsCopyAllowed(bool masked, bool readOnly, bool cut, int selectedLength)
            {
                return !masked && selectedLength > 0 && (!cut || !readOnly);
            }

            private sealed class ProtectedTextBox : NativeWindow, IMessageFilter
            {
                private readonly TextBoxBase box;
                private readonly Action onCopyFailed;
                private readonly Func<string, string> localize;
                private readonly Func<bool> canCopy;
                private readonly ContextMenuStrip menu = new ContextMenuStrip();
                private readonly ToolStripMenuItem undo = new ToolStripMenuItem();
                private readonly ToolStripMenuItem delete = new ToolStripMenuItem();
                private readonly ToolStripMenuItem copy = new ToolStripMenuItem();
                private readonly ToolStripMenuItem cut = new ToolStripMenuItem();
                private readonly ToolStripMenuItem paste = new ToolStripMenuItem();
                private readonly ToolStripMenuItem selectAll = new ToolStripMenuItem();

                internal ProtectedTextBox(TextBoxBase textBox, Action failed, Func<string, string> translate, Func<bool> allowed)
                {
                    box = textBox;
                    onCopyFailed = failed;
                    localize = translate;
                    canCopy = allowed;
                    // Disable native shortcuts/context actions; provide secure replacements.
                    box.ShortcutsEnabled = false;
                    menu.Items.AddRange(new ToolStripItem[] { undo, new ToolStripSeparator(), cut, copy, paste, delete, new ToolStripSeparator(), selectAll });
                    undo.Click += (s, e) => Perform(EditAction.Undo);
                    delete.Click += (s, e) => Perform(EditAction.Delete);
                    cut.Click += (s, e) => Perform(EditAction.Cut);
                    copy.Click += (s, e) => Perform(EditAction.Copy);
                    paste.Click += (s, e) => Perform(EditAction.Paste);
                    selectAll.Click += (s, e) => Perform(EditAction.SelectAll);
                    menu.Opening += (s, e) =>
                    {
                        undo.Text = localize("clipboard_menu_undo");
                        delete.Text = localize("clipboard_menu_delete");
                        cut.Text = localize("clipboard_menu_cut");
                        copy.Text = localize("clipboard_menu_copy");
                        paste.Text = localize("clipboard_menu_paste");
                        selectAll.Text = localize("clipboard_menu_select_all");
                        undo.Enabled = !box.ReadOnly && box.CanUndo;
                        delete.Enabled = !box.ReadOnly && box.SelectionLength > 0;
                        copy.Enabled = SessionAllowsCopy && IsCopyAllowed(Masked, box.ReadOnly, false, box.SelectionLength);
                        cut.Enabled = SessionAllowsCopy && IsCopyAllowed(Masked, box.ReadOnly, true, box.SelectionLength);
                        paste.Enabled = !box.ReadOnly;
                        selectAll.Enabled = box.TextLength > 0;
                    };
                    box.ContextMenuStrip = menu;
                    box.HandleCreated += HandleCreated;
                    box.HandleDestroyed += HandleDestroyed;
                    Application.AddMessageFilter(this);
                    box.Disposed += (s, e) => { Application.RemoveMessageFilter(this); if (Handle != IntPtr.Zero) ReleaseHandle(); menu.Dispose(); };
                    if (box.IsHandleCreated) AssignHandle(box.Handle);
                }

                private bool SessionAllowsCopy => canCopy == null || canCopy();

                private bool Masked
                {
                    get
                    {
                        return box is TextBox text && (text.UseSystemPasswordChar || text.PasswordChar != '\0');
                    }
                }

                private void HandleCreated(object sender, EventArgs e)
                {
                    if (Handle != IntPtr.Zero) ReleaseHandle();
                    AssignHandle(box.Handle);
                }

                private void HandleDestroyed(object sender, EventArgs e)
                {
                    if (Handle != IntPtr.Zero) ReleaseHandle();
                }

                private void Perform(EditAction action)
                {
                    if (action == EditAction.Undo) { if (!box.ReadOnly && box.CanUndo) box.Undo(); return; }
                    if (action == EditAction.Delete) { if (!box.ReadOnly && box.SelectionLength > 0) box.SelectedText = string.Empty; return; }
                    if (action == EditAction.SelectAll) { box.SelectAll(); return; }
                    if (action == EditAction.Paste) { if (!box.ReadOnly) box.Paste(); return; }
                    bool isCut = action == EditAction.Cut;
                    if (!SessionAllowsCopy || !IsCopyAllowed(Masked, box.ReadOnly, isCut, box.SelectionLength)) return;
                    try
                    {
                        CopyTextCore(box.SelectedText, box.Handle);
                        if (isCut) box.SelectedText = string.Empty;
                    }
                    catch { onCopyFailed?.Invoke(); }
                }

                // The filter runs before WinForms shortcut preprocessing, which may
                // consume keys when ShortcutsEnabled is false.
                public bool PreFilterMessage(ref Message m)
                {
                    if (m.HWnd != Handle || Handle == IntPtr.Zero) return false;
                    if (m.Msg == 0x0100 || m.Msg == 0x0104)
                    {
                        Keys modifiers = Control.ModifierKeys;
                        EditAction action = ClassifyEditKey((Keys)m.WParam.ToInt32(),
                            (modifiers & Keys.Control) != 0, (modifiers & Keys.Shift) != 0, (modifiers & Keys.Alt) != 0);
                        if (action != EditAction.None) { Perform(action); return true; }
                    }
                    if (m.Msg == 0x0102)
                    {
                        int ch = m.WParam.ToInt32();
                        if (ch == 1 || ch == 3 || ch == 22 || ch == 24 || ch == 26) return true;
                    }
                    return false;
                }

                protected override void WndProc(ref Message m)
                {
                    const int WM_CUT = 0x0300, WM_COPY = 0x0301, WM_KEYDOWN = 0x0100, WM_CHAR = 0x0102, WM_CONTEXTMENU = 0x007B;
                    if (m.Msg == WM_COPY || m.Msg == WM_CUT)
                    {
                        Perform(m.Msg == WM_COPY ? EditAction.Copy : EditAction.Cut);
                        return;
                    }
                    if (m.Msg == WM_KEYDOWN)
                    {
                        Keys modifiers = Control.ModifierKeys;
                        EditAction action = ClassifyEditKey((Keys)m.WParam.ToInt32(), (modifiers & Keys.Control) != 0,
                            (modifiers & Keys.Shift) != 0, (modifiers & Keys.Alt) != 0);
                        if (action != EditAction.None) { Perform(action); return; }
                    }
                    if (m.Msg == WM_CHAR)
                    {
                        int ch = m.WParam.ToInt32();
                        // TranslateMessage can queue these after the handled keydown.
                        if (ch == 1 || ch == 3 || ch == 22 || ch == 24 || ch == 26) return;
                    }
                    if (m.Msg == WM_CONTEXTMENU)
                    {
                        long coordinates = m.LParam.ToInt64();
                        int x = unchecked((short)(coordinates & 0xffff));
                        int y = unchecked((short)((coordinates >> 16) & 0xffff));
                        var point = x == -1 && y == -1 ? new Point(0, box.Height) :
                            box.PointToClient(new Point(x, y));
                        menu.Show(box, point);
                        return;
                    }
                    base.WndProc(ref m);
                }
            }

            private sealed class NativeClipboardPort : IClipboardPort
            {
                public uint Register(string name) => RegisterClipboardFormat(name);
                public bool Open(IntPtr owner) => OpenClipboard(owner);
                public bool Close() => CloseClipboard();
                public bool Empty() => EmptyClipboard();
                public uint Sequence => GetClipboardSequenceNumber();
                public IntPtr Owner => GetClipboardOwner();

                public bool Set(uint format, byte[] bytes)
                {
                    IntPtr memory = GlobalAlloc(0x0042, new UIntPtr((uint)bytes.Length)); // GMEM_MOVEABLE | GMEM_ZEROINIT
                    if (memory == IntPtr.Zero) return false;
                    try
                    {
                        IntPtr pointer = GlobalLock(memory);
                        if (pointer == IntPtr.Zero) return false;
                        try { Marshal.Copy(bytes, 0, pointer, bytes.Length); }
                        finally { GlobalUnlock(memory); }
                        if (SetClipboardData(format, memory) == IntPtr.Zero) return false;
                        memory = IntPtr.Zero; // ownership passed to Windows
                        return true;
                    }
                    finally
                    {
                        if (memory != IntPtr.Zero)
                        {
                            IntPtr pointer = GlobalLock(memory);
                            if (pointer != IntPtr.Zero)
                            {
                                try
                                {
                                    for (int i = 0; i < bytes.Length; i++) Marshal.WriteByte(pointer, i, 0);
                                }
                                finally { GlobalUnlock(memory); }
                            }
                            GlobalFree(memory);
                        }
                    }
                }

                public byte[] ReadToken(uint format)
                {
                    IntPtr memory = GetClipboardData(format);
                    if (memory == IntPtr.Zero || GlobalSize(memory).ToUInt64() < 16) return null;
                    IntPtr pointer = GlobalLock(memory);
                    if (pointer == IntPtr.Zero) return null;
                    try
                    {
                        var result = new byte[16];
                        Marshal.Copy(pointer, result, 0, result.Length);
                        return result;
                    }
                    finally { GlobalUnlock(memory); }
                }
            }

            [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint RegisterClipboardFormat(string format);
            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool OpenClipboard(IntPtr owner);
            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool CloseClipboard();
            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool EmptyClipboard();
            [DllImport("user32.dll", SetLastError = true)]
            private static extern IntPtr SetClipboardData(uint format, IntPtr memory);
            [DllImport("user32.dll", SetLastError = true)]
            private static extern IntPtr GetClipboardData(uint format);
            [DllImport("user32.dll")]
            private static extern uint GetClipboardSequenceNumber();
            [DllImport("user32.dll")]
            private static extern IntPtr GetClipboardOwner();
            [DllImport("user32.dll")]
            private static extern IntPtr GetActiveWindow();
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr GlobalAlloc(uint flags, UIntPtr size);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr GlobalLock(IntPtr memory);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern bool GlobalUnlock(IntPtr memory);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr GlobalFree(IntPtr memory);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern UIntPtr GlobalSize(IntPtr memory);
        }


    }
}