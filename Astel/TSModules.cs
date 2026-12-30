using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Astel
{
    internal class TSModules
    {
        // STARTUP LOCATION
        // ======================================================================================================
        private static readonly string StartupPath = Application.StartupPath;
        // LINK SYSTEM
        // ======================================================================================================
        public class TS_LinkSystem
        {
            public const string
            // Main Control Links
            github_link_lv = "https://raw.githubusercontent.com/turkaysoft/astel/main/Astel/SoftwareVersion.txt",
            github_link_lr = "https://github.com/turkaysoft/astel/releases/latest",
            // Social Links
            website_link = "https://turkaysoft.com",
            github_link = "https://github.com/turkaysoft",
            // Other Links
            ts_donate = "https://buymeacoffee.com/turkaysoft";
        }
        // VERSIONS
        // ======================================================================================================
        public class TS_VersionEngine
        {
            public static string TS_SoftwareVersion(int v_mode)
            {
                string version_mode = "";
                switch (v_mode)
                {
                    case 0:
                        version_mode = string.Format("{0} - v{1}", Application.ProductName, TS_VersionParser.ParseUINormalize(Application.ProductVersion));
                        break;
                    case 1:
                        version_mode = string.Format("v{0}", TS_VersionParser.ParseUINormalize(Application.ProductVersion));
                        break;
                }
                return version_mode;
            }
        }
        // VERSION PARSER
        // ======================================================================================================
        public static class TS_VersionParser
        {
            public static string ParseUINormalize(string version)
            {
                Version v = Normalize(version);
                if (v.Revision > 0) return v.ToString(4);
                if (v.Build > 0) return v.ToString(3);
                return v.ToString(2);
            }

            private static Version Normalize(string version)
            {
                if (string.IsNullOrWhiteSpace(version)) return new Version(0, 0, 0, 0);
                version = version.Trim();
                bool prefixed = version[0] == 'v' || version[0] == 'V';
                if (prefixed) version = version.Substring(1);
                if (version.Length == 0 || version.Length > 43) return new Version(0, 0, 0, 0);
                string[] parts = version.Split('.');
                // A plain major number is a display-only shorthand; update versions require at least two components.
                if (parts.Length > 4 || (prefixed && parts.Length < 2)) return new Version(0, 0, 0, 0);
                int[] components = new int[4];
                for (int i = 0; i < parts.Length; i++)
                {
                    string part = parts[i];
                    if (part.Length == 0 || part.Length > 10 || (part.Length > 1 && part[0] == '0'))
                        return new Version(0, 0, 0, 0);
                    foreach (char digit in part)
                        if (digit < '0' || digit > '9') return new Version(0, 0, 0, 0);
                    if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out components[i]))
                        return new Version(0, 0, 0, 0);
                }
                return new Version(components[0], components[1], components[2], components[3]);
            }
        }
        // TS MESSAGEBOX ENGINE
        // ======================================================================================================
        public static class TS_MessageBoxEngine
        {
            private static readonly Dictionary<int, KeyValuePair<MessageBoxButtons, MessageBoxIcon>> TSMessageBoxConfig = new Dictionary<int, KeyValuePair<MessageBoxButtons, MessageBoxIcon>>(){
                { 1, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OK, MessageBoxIcon.Information) },               // Ok and Info
                { 2, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OK, MessageBoxIcon.Warning) },                   // Ok and Warning
                { 3, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OK, MessageBoxIcon.Error) },                     // Ok and Error
                { 4, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNo, MessageBoxIcon.Question) },               // Yes/No and Quest
                { 5, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNo, MessageBoxIcon.Information) },            // Yes/No and Info
                { 6, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNo, MessageBoxIcon.Warning) },                // Yes/No and Warning
                { 7, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNo, MessageBoxIcon.Error) },                  // Yes/No and Error
                { 8, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.RetryCancel, MessageBoxIcon.Error) },            // Retry/Cancel and Error
                { 9, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) },         // Yes/No/Cancel and Quest
                { 10, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) },     // Yes/No/Cancel and Info
                { 11, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning) },         // Yes/No/Cancel and Warning
                // OK / Cancel combinations
                { 12, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OKCancel, MessageBoxIcon.Question) },           // OK/Cancel and Question
                { 13, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OKCancel, MessageBoxIcon.Information) },        // OK/Cancel and Info
                { 14, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) },            // OK/Cancel and Warning
                { 15, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.OKCancel, MessageBoxIcon.Error) },              // OK/Cancel and Error
                // Retry / Cancel additional variants
                { 16, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.RetryCancel, MessageBoxIcon.Information) },     // Retry/Cancel and Info
                { 17, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) },         // Retry/Cancel and Warning
                { 18, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.RetryCancel, MessageBoxIcon.Question) },        // Retry/Cancel and Question
                // Abort / Retry / Ignore combinations
                { 19, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Question) },   // Abort/Retry/Ignore and Question
                { 20, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Information) },// Abort/Retry/Ignore and Info
                { 21, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Warning) },    // Abort/Retry/Ignore and Warning
                { 22, new KeyValuePair<MessageBoxButtons, MessageBoxIcon>(MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error) }       // Abort/Retry/Ignore and Error
            };
            public static DialogResult TS_MessageBox(Form m_form, int m_mode, string m_message, string m_title = "")
            {
                if (m_form != null && m_form.InvokeRequired)
                {
                    return (DialogResult)m_form.Invoke(new Func<DialogResult>(() => TS_MessageBox(m_form, m_mode, m_message, m_title)));
                }
                if (m_form != null)
                {
                    BringFormToFront(m_form);
                }
                string m_box_title = string.IsNullOrEmpty(m_title) ? Application.ProductName : m_title;
                MessageBoxButtons m_button = MessageBoxButtons.OK;
                MessageBoxIcon m_icon = MessageBoxIcon.Information;
                if (TSMessageBoxConfig.ContainsKey(m_mode))
                {
                    var m_serialize = TSMessageBoxConfig[m_mode];
                    m_button = m_serialize.Key;
                    m_icon = m_serialize.Value;
                }
                return MessageBox.Show(m_form, m_message, m_box_title, m_button, m_icon);
            }
            private static void BringFormToFront(Form m_form)
            {
                if (m_form.WindowState == FormWindowState.Minimized)
                {
                    m_form.WindowState = FormWindowState.Normal;
                }
                m_form.BringToFront();
                m_form.Activate();
            }
        }
        // TS SOFTWARE COPYRIGHT DATE
        // ======================================================================================================
        public class TS_SoftwareCopyrightDate
        {
            public static string ts_scd_preloader = string.Format("\u00a9 2024-{0}, {1}.", DateTime.Now.Year, Application.CompanyName);
        }
        // SETTINGS MODULE PATHS
        // ======================================================================================================
        public static readonly string ts_sf = StartupPath + @"\" + Application.ProductName + "Settings.ini";
        public static readonly string ts_settings_container = Path.GetFileNameWithoutExtension(ts_sf);
        // SETTINGS MODULE CLASS
        // ======================================================================================================
        public class TSSettingsModule
        {
            private readonly string _iniFilePath;
            private readonly string _mutexName;
            public TSSettingsModule(string filePath)
            {
                if (string.IsNullOrWhiteSpace(filePath)) return;
                _iniFilePath = Path.GetFullPath(filePath);
                using (var sha = SHA256.Create())
                    _mutexName = @"Global\TSSettings_" + BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(_iniFilePath.ToUpperInvariant()))).Replace("-", "");
            }
            private T Locked<T>(Func<T> action)
            {
                if (string.IsNullOrEmpty(_iniFilePath)) throw new IOException("Settings path unavailable.");
                using (var mutex = new Mutex(false, _mutexName))
                {
                    bool acquired = false;
                    try
                    {
                        try { acquired = mutex.WaitOne(TimeSpan.FromSeconds(5)); }
                        catch (AbandonedMutexException) { acquired = true; }
                        if (!acquired) throw new IOException("Settings file is busy.");
                        return action();
                    }
                    finally { if (acquired) mutex.ReleaseMutex(); }
                }
            }
            private static bool IsHeader(string line)
            {
                string text = line.Trim();
                return text.StartsWith("[", StringComparison.Ordinal) && text.EndsWith("]", StringComparison.Ordinal);
            }
            private static string HeaderName(string line) => line.Trim().Substring(1, line.Trim().Length - 2).Trim();
            private static string KeyOf(string line)
            {
                string text = line.Trim();
                if (text.Length == 0 || text.StartsWith(";", StringComparison.Ordinal) || IsHeader(text)) return null;
                int eq = text.IndexOf('=');
                return eq > 0 ? text.Substring(0, eq).Trim() : null;
            }
            private static bool Equal(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
            private static bool MatchSection(List<string> lines, string section, out int start, out int end)
            {
                start = 0; end = lines.Count;
                if (string.IsNullOrEmpty(section))
                {
                    for (int i = 0; i < lines.Count; i++) if (IsHeader(lines[i])) { end = i; break; }
                    return true;
                }
                for (int i = 0; i < lines.Count; i++)
                {
                    if (!IsHeader(lines[i]) || !Equal(HeaderName(lines[i]), section)) continue;
                    start = i + 1;
                    for (int j = start; j < lines.Count; j++) if (IsHeader(lines[j])) { end = j; break; }
                    return true;
                }
                return false;
            }
            private List<string> ReadLines() => File.Exists(_iniFilePath) ? File.ReadAllLines(_iniFilePath, Encoding.UTF8).ToList() : new List<string>();
            public string TSReadSettings(string sectionName, string keyName)
            {
                try
                {
                    return Locked(() =>
                    {
                        var lines = ReadLines();
                        if (!MatchSection(lines, sectionName, out int start, out int end)) return string.Empty;
                        for (int i = start; i < end; i++)
                            if (KeyOf(lines[i]) != null && Equal(KeyOf(lines[i]), keyName))
                                return lines[i].Substring(lines[i].IndexOf('=') + 1).Trim();
                        return string.Empty;
                    });
                }
                catch (IOException ex) { Debug.WriteLine(ex); return string.Empty; }
                catch (UnauthorizedAccessException ex) { Debug.WriteLine(ex); return string.Empty; }
            }
            private static void ValidateName(string name, bool section)
            {
                if (section && string.IsNullOrEmpty(name)) return;
                if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(new[] { '\r', '\n', '=', '[', ']' }) >= 0 || name.Trim() != name)
                    throw new ArgumentException("Invalid INI name.");
            }
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern bool MoveFileEx(string existing, string replacement, int flags);
            private void WriteAtomic(List<string> lines)
            {
                string temp = Path.Combine(Path.GetDirectoryName(_iniFilePath), "." + Path.GetFileName(_iniFilePath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        using (var writer = new StreamWriter(stream, new UTF8Encoding(true), 4096, true))
                        {
                            writer.Write(string.Join(Environment.NewLine, lines));
                            writer.Flush();
                        }
                        stream.Flush(true);
                    }
                    if (File.Exists(_iniFilePath))
                    {
                        try { File.Replace(temp, _iniFilePath, null); }
                        catch (IOException ex) when ((ex.HResult & 0xffff) == 1 || (ex.HResult & 0xffff) == 50)
                        {
                            if (!MoveFileEx(temp, _iniFilePath, 1 | 8))
                                throw new IOException("Settings replacement failed.", new Win32Exception(Marshal.GetLastWin32Error()));
                        }
                    }
                    else File.Move(temp, _iniFilePath);
                }
                finally { if (File.Exists(temp)) { try { File.Delete(temp); } catch (IOException ex) { Debug.WriteLine(ex); } catch (UnauthorizedAccessException ex) { Debug.WriteLine(ex); } } }
            }
            public void TSWriteSettings(string sectionName, string keyName, string value)
            {
                ValidateName(sectionName, true); ValidateName(keyName, false);
                if (value != null && value.IndexOfAny(new[] { '\r', '\n' }) >= 0) throw new ArgumentException("Invalid INI value.");
                Locked(() =>
                {
                    var lines = ReadLines();
                    if (!MatchSection(lines, sectionName, out int start, out int end))
                    {
                        if (lines.Count > 0) lines.Add("");
                        lines.Add("[" + sectionName + "]");
                        lines.Add(keyName + "=" + value);
                        WriteAtomic(lines); return true;
                    }
                    string replacement = keyName + "=" + value;
                    for (int i = start; i < end; i++)
                    {
                        if (!Equal(KeyOf(lines[i]), keyName)) continue;
                        if (lines[i] != replacement) { lines[i] = replacement; WriteAtomic(lines); }
                        return true;
                    }
                    lines.Insert(end, replacement); WriteAtomic(lines); return true;
                });
            }
            public void TSDeleteSetting(string sectionName, string keyName)
            {
                ValidateName(sectionName, true); ValidateName(keyName, false);
                Locked(() =>
                {
                    var lines = ReadLines();
                    if (!MatchSection(lines, sectionName, out int start, out int end)) return false;
                    bool changed = false;
                    for (int i = end - 1; i >= start; i--) if (Equal(KeyOf(lines[i]), keyName)) { lines.RemoveAt(i); changed = true; }
                    if (changed) WriteAtomic(lines);
                    return changed;
                });
            }
            private bool TryUpdate(Func<bool> action)
            {
                try { return Locked(action); }
                catch (IOException ex) { Debug.WriteLine(ex); return false; }
                catch (UnauthorizedAccessException ex) { Debug.WriteLine(ex); return false; }
            }
            public bool TSRenameKey(string sectionName, string oldKey, string newKey)
            {
                ValidateName(sectionName, true); ValidateName(oldKey, false); ValidateName(newKey, false);
                return TryUpdate(() =>
                {
                    var lines = ReadLines();
                    if (!MatchSection(lines, sectionName, out int start, out int end)) return false;
                    if (!Equal(oldKey, newKey)) for (int i = start; i < end; i++) if (Equal(KeyOf(lines[i]), newKey)) return false;
                    bool changed = false;
                    for (int i = start; i < end; i++) if (Equal(KeyOf(lines[i]), oldKey))
                    {
                        lines[i] = newKey + lines[i].Substring(lines[i].IndexOf('='));
                        changed = true;
                    }
                    if (changed) WriteAtomic(lines);
                    return changed;
                });
            }
            public bool TSRenameSection(string oldSectionName, string newSectionName)
            {
                ValidateName(oldSectionName, false); ValidateName(newSectionName, false);
                return TryUpdate(() =>
                {
                    var lines = ReadLines();
                    if (!MatchSection(lines, oldSectionName, out int start, out _)) return false;
                    if (!Equal(oldSectionName, newSectionName) && MatchSection(lines, newSectionName, out _, out _)) return false;
                    lines[start - 1] = "[" + newSectionName + "]";
                    WriteAtomic(lines); return true;
                });
            }
            public void TSInitializeSettings(string sectionName, IEnumerable<KeyValuePair<string, string>> defaults)
            {
                ValidateName(sectionName, true);
                if (defaults == null) throw new ArgumentNullException(nameof(defaults));
                var entries = defaults.ToList();
                var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var entry in entries)
                {
                    ValidateName(entry.Key, false);
                    if (!unique.Add(entry.Key) || (entry.Value != null && entry.Value.IndexOfAny(new[] { '\r', '\n' }) >= 0))
                        throw new ArgumentException("Invalid default settings.");
                }
                Locked(() =>
                {
                    var lines = ReadLines();
                    bool changed = false;
                    if (!MatchSection(lines, sectionName, out int start, out int end))
                    {
                        if (lines.Count > 0) lines.Add("");
                        lines.Add("[" + sectionName + "]");
                        start = end = lines.Count;
                        changed = true;
                    }
                    foreach (var entry in entries)
                    {
                        int found = -1;
                        for (int i = start; i < end; i++) if (Equal(KeyOf(lines[i]), entry.Key)) { found = i; break; }
                        if (found < 0)
                        {
                            lines.Insert(end++, entry.Key + "=" + entry.Value);
                            changed = true;
                        }
                        else if (string.IsNullOrWhiteSpace(lines[found].Substring(lines[found].IndexOf('=') + 1)))
                        {
                            string replacement = entry.Key + "=" + entry.Value;
                            if (lines[found] != replacement) { lines[found] = replacement; changed = true; }
                        }
                    }
                    // Maintain the established key ordering in the same atomic write.
                    changed = OrderKeysInSection(lines, start, end, entries.Select(x => x.Key)) || changed;
                    if (changed) WriteAtomic(lines);
                    return true;
                });
            }

            private static bool OrderKeysInSection(List<string> lines, int start, int end, IEnumerable<string> orderedKeys)
            {
                var positions = new List<int>();
                var groups = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                var originalOrder = new List<string>();
                for (int i = start; i < end; i++)
                {
                    string key = KeyOf(lines[i]);
                    if (key == null) continue;
                    positions.Add(i);
                    if (!groups.TryGetValue(key, out List<string> group)) { group = new List<string>(); groups.Add(key, group); originalOrder.Add(key); }
                    group.Add(lines[i]);
                }
                var desired = new List<string>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string key in orderedKeys.Concat(originalOrder))
                    if (key != null && groups.TryGetValue(key.Trim(), out List<string> group) && seen.Add(key.Trim())) desired.AddRange(group);
                bool changed = false;
                for (int i = 0; i < positions.Count; i++) if (lines[positions[i]] != desired[i]) { lines[positions[i]] = desired[i]; changed = true; }
                return changed;
            }

            public bool TSOrderSectionKeys(string sectionName, IEnumerable<string> orderedKeys)
            {
                if (orderedKeys == null) return false;
                return TryUpdate(() =>
                {
                    var lines = ReadLines();
                    if (!MatchSection(lines, sectionName, out int start, out int end)) return false;
                    if (OrderKeysInSection(lines, start, end, orderedKeys)) WriteAtomic(lines);
                    return true;
                });
            }

        }
        // READ LANG PATHS
        // ======================================================================================================
        public static readonly string ts_lf = Path.Combine(StartupPath, "a_langs");     // Main Path
        public static readonly string ts_lang_ar = ts_lf + @"\Arabic.ini";              // Arabic       | ar
        public static readonly string ts_lang_zh = ts_lf + @"\Chinese.ini";             // Chinese      | zh
        public static readonly string ts_lang_en = ts_lf + @"\English.ini";             // English      | en
        public static readonly string ts_lang_nl = ts_lf + @"\Dutch.ini";               // Nederlands   | nl
        public static readonly string ts_lang_fr = ts_lf + @"\French.ini";              // French       | fr
        public static readonly string ts_lang_de = ts_lf + @"\German.ini";              // German       | de
        public static readonly string ts_lang_hi = ts_lf + @"\Hindi.ini";               // Hindi        | hi
        public static readonly string ts_lang_it = ts_lf + @"\Italian.ini";             // Italian      | it
        public static readonly string ts_lang_ja = ts_lf + @"\Japanese.ini";            // Japanese     | ja
        public static readonly string ts_lang_ko = ts_lf + @"\Korean.ini";              // Korean       | ko
        public static readonly string ts_lang_pl = ts_lf + @"\Polish.ini";              // Polish       | pl
        public static readonly string ts_lang_pt = ts_lf + @"\Portuguese.ini";          // Portuguese   | pt
        public static readonly string ts_lang_ru = ts_lf + @"\Russian.ini";             // Russian      | ru
        public static readonly string ts_lang_sl = ts_lf + @"\Slovenian.ini";           // Slovenian    | sl
        public static readonly string ts_lang_es = ts_lf + @"\Spanish.ini";             // Spanish      | es
        public static readonly string ts_lang_tr = ts_lf + @"\Turkish.ini";             // Turkish      | tr
        // LANGUAGE MANAGE FUNCTIONS
        // ======================================================================================================
        public static readonly Dictionary<string, string> AllLanguageFiles = new Dictionary<string, string> {
            { "ar", ts_lang_ar },
            { "zh", ts_lang_zh },
            { "en", ts_lang_en },
            { "nl", ts_lang_nl },
            { "fr", ts_lang_fr },
            { "de", ts_lang_de },
            { "hi", ts_lang_hi },
            { "it", ts_lang_it },
            { "ja", ts_lang_ja },
            { "ko", ts_lang_ko },
            { "pl", ts_lang_pl },
            { "pt", ts_lang_pt },
            { "ru", ts_lang_ru },
            { "sl", ts_lang_sl },
            { "es", ts_lang_es },
            { "tr", ts_lang_tr },
        };
        public static string TSPreloaderSetDefaultLanguage(string ui_lang)
        {
            string code = (ui_lang ?? "").Trim().Replace('_', '-').ToLowerInvariant();
            if (code.StartsWith("zh-", StringComparison.Ordinal) &&
                (code.Contains("hant") || code.EndsWith("-tw", StringComparison.Ordinal) || code.EndsWith("-hk", StringComparison.Ordinal) || code.EndsWith("-mo", StringComparison.Ordinal)))
                code = "zh-tw";
            if (AllLanguageFiles.TryGetValue(code, out string exact) && File.Exists(exact)) return code;
            int sep = code.IndexOf('-');
            if (sep > 0) code = code.Substring(0, sep);
            if (AllLanguageFiles.TryGetValue(code, out string path) && File.Exists(path)) return code;
            return "en";
        }
        public static List<string> AvailableLanguages = AllLanguageFiles.Values.Where(filePath => File.Exists(filePath)).ToList();
        // READ LANG CLASS
        // ======================================================================================================
        public class TSGetLangs
        {
            private readonly string _iniFilePath;
            private readonly string _fallbackIniFilePath;
            private sealed class LanguageSnapshot
            {
                public DateTime ReadUtc;
                public Dictionary<string, Dictionary<string, string>> Sections;
            }
            private static readonly object _languageLock = new object();
            private static readonly Dictionary<string, LanguageSnapshot> _languageCache =
                new Dictionary<string, LanguageSnapshot>(StringComparer.OrdinalIgnoreCase);
            private static readonly Queue<string> _languageOrder = new Queue<string>();
            public TSGetLangs(string iniFilePath)
            {
                _iniFilePath = string.IsNullOrWhiteSpace(iniFilePath) ? null : Path.GetFullPath(iniFilePath);
                _fallbackIniFilePath = ts_lang_en;
            }
            public string TSReadLangs(string sectionName, string keyName)
            {
                if (TryRead(_iniFilePath, sectionName, keyName, out string value)) return value;
                if (!string.Equals(_iniFilePath, _fallbackIniFilePath, StringComparison.OrdinalIgnoreCase) &&
                    TryRead(_fallbackIniFilePath, sectionName, keyName, out value)) return value;
                return "N/A Langs";
            }
            private static bool TryRead(string path, string section, string key, out string value)
            {
                value = null;
                if (string.IsNullOrWhiteSpace(path) || key == null) return false;
                lock (_languageLock)
                {
                    DateTime now = DateTime.UtcNow;
                    if (!_languageCache.TryGetValue(path, out LanguageSnapshot snapshot) ||
                        now < snapshot.ReadUtc || now - snapshot.ReadUtc >= TimeSpan.FromSeconds(1))
                    {
                        var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
                        try
                        {
                            if (File.Exists(path))
                            {
                                string current = "";
                                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                                {
                                    string line = raw.Trim();
                                    if (line.Length == 0 || line.StartsWith(";", StringComparison.Ordinal)) continue;
                                    if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
                                    { current = line.Substring(1, line.Length - 2).Trim(); continue; }
                                    int eq = line.IndexOf('=');
                                    if (eq <= 0) continue;
                                    string k = line.Substring(0, eq).Trim();
                                    if (!sections.TryGetValue(current, out Dictionary<string, string> keys))
                                    { keys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); sections.Add(current, keys); }
                                    if (!keys.ContainsKey(k)) keys.Add(k, line.Substring(eq + 1).Trim());
                                }
                            }
                        }
                        catch (IOException ex) { Debug.WriteLine(ex); }
                        catch (UnauthorizedAccessException ex) { Debug.WriteLine(ex); }
                        if (snapshot == null) _languageOrder.Enqueue(path);
                        snapshot = new LanguageSnapshot { ReadUtc = now, Sections = sections };
                        _languageCache[path] = snapshot;
                        while (_languageCache.Count > 64 && _languageOrder.Count > 0) _languageCache.Remove(_languageOrder.Dequeue());
                    }
                    return snapshot.Sections.TryGetValue(section ?? "", out Dictionary<string, string> sectionKeys) &&
                        sectionKeys.TryGetValue(key, out value) && !string.IsNullOrEmpty(value);
                }
            }
        }
        // TS THEME ENGINE
        // ======================================================================================================
        public class TS_ThemeEngine
        {
            // LIGHT THEME COLORS
            // ====================================
            public static readonly Dictionary<string, string> LightTheme = new Dictionary<string, string>{
                // BG & PANELS
                { "TSBT_BGColor", "#ECF2F8" },
                { "TSBT_BGColor2", "#FFFFFF" },
                // ACCENT COLORS
                { "TSBT_AccentColor", "#1C7A19" },
                { "AccentColorHover", "#21881D" },
                // FOREGROUND / TEXT
                { "TSBT_LabelColor1", "#16191d" },
                { "TSBT_LabelColor2", "#646464" },
                { "DynamicThemeActiveBtnBGColor", "#F5F5F5" },
                // BORDERS & GRIDS
                { "SelectBoxBorderColor", "#d1d7df" },
                { "CheckBoxUnCheckBorderColor", "#394149" },
                { "TrackColor", "#D0D6DB" },
                // OTHER ACCENTS
                { "AccentAqua", "#14786D" },
                { "AccentOrange", "#9B5500" },
                { "AccentRed", "#CF1800" },
            };
            // DARK THEME COLORS
            // ====================================
            public static readonly Dictionary<string, string> DarkTheme = new Dictionary<string, string>{
                // BG & PANELS
                { "TSBT_BGColor", "#0d0f12" },
                { "TSBT_BGColor2", "#16191d" },
                // ACCENT COLORS
                { "TSBT_AccentColor", "#26BB21" },
                { "AccentColorHover", "#2BCE26" },
                // FOREGROUND / TEXT
                { "TSBT_LabelColor1", "#F5F5F5" },
                { "TSBT_LabelColor2", "#c3cbd6" },
                { "DynamicThemeActiveBtnBGColor", "#0d0f12" },
                // BORDERS & GRIDS
                { "SelectBoxBorderColor", "#293036" },
                { "CheckBoxUnCheckBorderColor", "#394149" },
                { "TrackColor", "#394149" },
                // OTHER ACCENTS
                { "AccentAqua", "#479EA1" },
                { "AccentOrange", "#F58806" },
                { "AccentRed", "#FF4D4D" },
            };
            // HEX TO ARGB
            // ====================================
            public static Color HexToARGB(string hex)
            {
                if (string.IsNullOrWhiteSpace(hex)) return Color.Empty;
                string s = hex.Trim().TrimStart('#');
                if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
                if (s.Length == 3) s = $"FF{s[0]}{s[0]}{s[1]}{s[1]}{s[2]}{s[2]}";
                else if (s.Length == 4) s = $"{s[0]}{s[0]}{s[1]}{s[1]}{s[2]}{s[2]}{s[3]}{s[3]}";
                else if (s.Length == 6) s = "FF" + s;
                if (s.Length != 8 || !uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint raw)) return Color.Empty;
                return Color.FromArgb(unchecked((int)raw));
            }
            // THEME SWITCHER
            // ====================================
            public static Color ColorMode(int theme, string key)
            {
                if (theme == 0)
                {
                    return DarkTheme.ContainsKey(key) ? HexToARGB(DarkTheme[key]) : Color.Black;
                }
                else if (theme == 1)
                {
                    return LightTheme.ContainsKey(key) ? HexToARGB(LightTheme[key]) : Color.White;
                }
                return Color.White;
            }
        }
        // THEME MODE HELPER
        // ======================================================================================================
        public static class TSThemeModeHelper
        {
            private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
            [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);
            [DllImport("user32.dll")]
            private static extern bool GetComboBoxInfo(IntPtr hWnd, ref COMBOBOXINFO pcbi);
            [StructLayout(LayoutKind.Sequential)]
            private struct COMBOBOXINFO
            {
                public int cbSize;
                public RECT rcItem;
                public RECT rcButton;
                public int buttonState;
                public IntPtr hwndCombo;
                public IntPtr hwndEdit;
                public IntPtr hwndList;
            }
            [StructLayout(LayoutKind.Sequential)]
            private struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
            private static bool _isDarkModeEnabled = false;
            public static bool IsDarkModeEnabled => _isDarkModeEnabled;
            public static void SetThemeMode(bool enableTMode)
            {
                _isDarkModeEnabled = enableTMode;
            }
            public static void InitializeThemeForForm(Form targetForm)
            {
                if (targetForm == null || targetForm.IsDisposed)
                    return;
                ApplyThemeModeToForm(targetForm, _isDarkModeEnabled);
            }
            private static void ApplyThemeModeToForm(Form targetForm, bool enableRequire)
            {
                if (targetForm == null || targetForm.IsDisposed)
                    return;
                int useDark = enableRequire ? 1 : 0;
                DwmSetWindowAttribute(targetForm.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
                string themeName = enableRequire ? "DarkMode_Explorer" : "Explorer";
                ApplyScrollTheme(targetForm, themeName);
            }
            private sealed class ScrollThemeState
            {
                public string Desired;
                public string Applied;
                public IntPtr Handle;
            }
            private static readonly ConditionalWeakTable<Control, ScrollThemeState> _scrollThemes =
                new ConditionalWeakTable<Control, ScrollThemeState>();
            private static void ApplyNativeScrollTheme(Control control, ScrollThemeState state)
            {
                if (control.IsDisposed || control.Disposing || !control.IsHandleCreated) return;
                if (state.Handle == control.Handle && state.Applied == state.Desired) return;
                try
                {
                    if (SetWindowTheme(control.Handle, state.Desired, null) != 0) return;
                    if (control is DataGridView grid)
                    {
                        foreach (Control child in grid.Controls)
                            if (child is ScrollBar && child.IsHandleCreated) SetWindowTheme(child.Handle, state.Desired, null);
                    }
                    if (control is ComboBox combo) ApplyThemeToComboBoxDropDown(combo);
                    state.Handle = control.Handle;
                    state.Applied = state.Desired;
                }
                catch (Exception ex) { Debug.WriteLine(ex); }
            }
            private static void ApplyScrollTheme(Control parentControl, string targetTheme)
            {
                if (parentControl == null || parentControl.IsDisposed || parentControl.Disposing) return;
                if (parentControl is DataGridView || parentControl is ComboBox || parentControl is ListBox ||
                    parentControl is ListView || parentControl is TreeView || parentControl is RichTextBox ||
                    parentControl is Panel || parentControl is Form || parentControl is ScrollBar || (parentControl is TextBox tb && tb.Multiline))
                {
                    var state = _scrollThemes.GetValue(parentControl, control =>
                    {
                        var created = new ScrollThemeState();
                        control.HandleCreated += (s, e) => ApplyNativeScrollTheme(control, created);
                        control.HandleDestroyed += (s, e) => { created.Handle = IntPtr.Zero; created.Applied = null; };
                        return created;
                    });
                    state.Desired = targetTheme;
                    ApplyNativeScrollTheme(parentControl, state);
                }
                if (parentControl.HasChildren)
                    foreach (Control child in parentControl.Controls) ApplyScrollTheme(child, targetTheme);
            }
            public static void ApplyThemeToComboBoxDropDown(ComboBox comboBox)
            {
                if (comboBox == null || comboBox.IsDisposed || comboBox.Disposing || !comboBox.IsHandleCreated)
                    return;
                try
                {
                    bool dark = _isDarkModeEnabled;
                    string theme = dark ? "DarkMode_Explorer" : "Explorer";
                    try { SetWindowTheme(comboBox.Handle, theme, null); } catch { }
                    try
                    {
                        COMBOBOXINFO cbi = new COMBOBOXINFO
                        {
                            cbSize = Marshal.SizeOf(typeof(COMBOBOXINFO))
                        };
                        if (GetComboBoxInfo(comboBox.Handle, ref cbi) && cbi.hwndList != IntPtr.Zero)
                        {
                            SetWindowTheme(cbi.hwndList, theme, null);
                            int useDark = dark ? 1 : 0;
                            DwmSetWindowAttribute(cbi.hwndList, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
                        }
                    }
                    catch { }
                }
                catch { }
            }
            public static int GetSystemTheme(int theme_mode)
            {
                if (theme_mode == 2)
                {
                    using (var getSystemThemeKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    {
                        theme_mode = (int)(getSystemThemeKey?.GetValue("SystemUsesLightTheme") ?? 1);
                    }
                }
                return theme_mode;
            }
        }
        // DPI SENSITIVE DYNAMIC IMAGE RENDERER
        // ======================================================================================================
        private static readonly object _lock_icon = new object();
        private sealed class IconKey : IEquatable<IconKey>
        {
            public Image Source;
            public int Size, Dpi;
            public bool Menu;
            public bool Equals(IconKey other) => other != null && ReferenceEquals(Source, other.Source) && Size == other.Size && Dpi == other.Dpi && Menu == other.Menu;
            public override bool Equals(object obj) => Equals(obj as IconKey);
            public override int GetHashCode()
            {
                unchecked { return (((RuntimeHelpers.GetHashCode(Source) * 397) ^ Size) * 397 ^ Dpi) * 397 ^ (Menu ? 1 : 0); }
            }
        }
        private sealed class OwnedIcon { public Image Image; }
        private static readonly ConditionalWeakTable<object, OwnedIcon> _ownedIcons = new ConditionalWeakTable<object, OwnedIcon>();
        private static readonly Dictionary<IconKey, Image> _cache_icon = new Dictionary<IconKey, Image>();
        private static readonly Queue<IconKey> _cacheIconOrder = new Queue<IconKey>();
        private const int MaxIconCacheEntries = 256;

        private static Image GetIconCopy(IconKey key)
        {
            lock (_lock_icon)
            {
                if (!_cache_icon.TryGetValue(key, out Image master))
                {
                    Bitmap created = new Bitmap(key.Size, key.Size, PixelFormat.Format32bppArgb);
                    try
                    {
                        using (var g = Graphics.FromImage(created))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.DrawImage(key.Source, 0, 0, key.Size, key.Size);
                        }
                        if (key.Menu) created.SetResolution(key.Dpi, key.Dpi);
                        master = created;
                        _cache_icon.Add(key, master);
                        _cacheIconOrder.Enqueue(key);
                    }
                    catch { created.Dispose(); throw; }
                    while (_cache_icon.Count > MaxIconCacheEntries && _cacheIconOrder.Count > 0)
                    {
                        IconKey oldest = _cacheIconOrder.Dequeue();
                        if (_cache_icon.TryGetValue(oldest, out Image victim)) { _cache_icon.Remove(oldest); victim.Dispose(); }
                    }
                }
                return (Image)master.Clone();
            }
        }

        private static void AssignOwnedImage(object target, Image next, Action<Image> assign)
        {
            OwnedIcon owner = _ownedIcons.GetValue(target, key =>
            {
                var state = new OwnedIcon();
                void dispose(object s, EventArgs e)
                {
                    Image image = state.Image;
                    state.Image = null;
                    image?.Dispose();
                    _ownedIcons.Remove(key);
                }
                if (key is Control control) control.Disposed += dispose;
                else if (key is ToolStripItem item) item.Disposed += dispose;
                return state;
            });
            Image oldOwned = owner.Image;
            assign(next);
            owner.Image = next;
            if (!ReferenceEquals(oldOwned, next)) oldOwned?.Dispose();
        }

        public static void TSImageRenderer(object baseTarget, Image sourceImage, int basePadding, ContentAlignment imageAlign = ContentAlignment.MiddleCenter)
        {
            if (sourceImage == null || !(baseTarget is Button || baseTarget is PictureBox || baseTarget is ToolStripItem)) return;
            Image newImage = null;
            try
            {
                int dpi, size;
                bool menu = baseTarget is ToolStripItem;
                if (baseTarget is Control ctrl)
                {
                    if (ctrl.IsDisposed || ctrl.Disposing) return;
                    dpi = TSDpiHelper.EffectiveDpi(ctrl);
                    size = ctrl.Height - (int)Math.Round(basePadding * TSDpiHelper.Scale(dpi));
                }
                else
                {
                    var item = (ToolStripItem)baseTarget;
                    if (item.IsDisposed) return;
                    var host = item.GetCurrentParent() ?? item.Owner;
                    dpi = host == null ? TSDpiHelper.BaseDpi : TSDpiHelper.EffectiveDpi(host);
                    size = (int)Math.Round((TSDpiHelper.MenuBaseIconPx - basePadding) * TSDpiHelper.Scale(dpi));
                }
                if (size <= 0) size = 16;
                newImage = GetIconCopy(new IconKey { Source = sourceImage, Size = size, Dpi = dpi, Menu = menu });

                if (baseTarget is Button button)
                {
                    AssignOwnedImage(button, newImage, img => button.Image = img);
                    newImage = null;
                    button.ImageAlign = imageAlign;
                }
                else if (baseTarget is PictureBox picture)
                {
                    AssignOwnedImage(picture, newImage, img => picture.Image = img);
                    newImage = null;
                    picture.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else if (baseTarget is ToolStripItem item)
                {
                    AssignOwnedImage(item, newImage, img => item.Image = img);
                    newImage = null;
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            finally { newImage?.Dispose(); }
        }

        // INTERNET CONNECTION STATUS
        // ======================================================================================================
        private static readonly HttpClient _netCheckClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(3) };
        public static async Task<bool> IsNetworkAvailable(CancellationToken ct = default)
        {
            if (ct.IsCancellationRequested || !NetworkInterface.GetIsNetworkAvailable()) return false;
            using (var linked = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                try
                {
                    var pending = new List<Task<bool>>
                    {
                        ProbeUrlAsync(_netCheckClient, "https://www.gstatic.com/generate_204", HttpStatusCode.NoContent, linked.Token),
                        ProbeUrlAsync(_netCheckClient, "https://www.cloudflare.com", null, linked.Token),
                        ProbeUrlAsync(_netCheckClient, "https://www.google.com", null, linked.Token)
                    };
                    while (pending.Count > 0 && !ct.IsCancellationRequested)
                    {
                        Task<bool> done = await Task.WhenAny(pending).ConfigureAwait(false);
                        pending.Remove(done);
                        if (await done.ConfigureAwait(false)) return true;
                    }
                    return false;
                }
                catch { return false; }
                finally { linked.Cancel(); }
            }
        }
        private static async Task<bool> ProbeUrlAsync(HttpClient client, string url, HttpStatusCode? expectStatus, CancellationToken ct)
        {
            try
            {
                using (HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
                {
                    if (expectStatus.HasValue) return response.StatusCode == expectStatus.Value;
                    return response.IsSuccessStatusCode;
                }
            }
            catch { return false; }
        }
        // DWM WINDOW ATTRIBUTE
        // ======================================================================================================
        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int attributeValue, int attributeSize);
    }
}