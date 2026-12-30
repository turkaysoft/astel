// TS Modules
using Astel.astel_modules;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using static Astel.TSModules;
using static Astel.TSSecureModule;

namespace Astel
{
    internal static class Program
    {
        // ======================================================================================================
        // TS UPDATER TEXT
        public static readonly string updater_exe_name = "TSUpdater.exe";
        // ======================================================================================================
        // SINGLE INSTANCE MUTEX
        // The vault is per-user, not per-Windows-session. The Global namespace
        // and SID keep the same account exclusive across console/RDP sessions.
        // This message may be needed before the exclusive lock is held.
        // Select by OS UI language, without accessing the settings or vault.
        private static string StartupSecurityMessage(string key)
        {
            string code = TSPreloaderSetDefaultLanguage(CultureInfo.InstalledUICulture.Name.Trim().ToLowerInvariant());
            string path = AllLanguageFiles.TryGetValue(code, out string selected) ? selected : ts_lang_en;
            return new TSGetLangs(path).TSReadLangs("SecurityMessages", key);
        }

        private static string GetSingleInstanceMutexName(SecurityIdentifier userSid)
        {
            if (userSid == null) throw new ArgumentNullException(nameof(userSid));
            return @"Global\Turkaysoft.Astel." + userSid.Value;
        }

        private static bool TryAcquireSingleInstance(string name, SecurityIdentifier userSid, out Mutex instanceMutex, out string error)
        {
            instanceMutex = null;
            error = null;
            Mutex candidate = null;
            try
            {
                if (userSid == null) throw new ArgumentNullException(nameof(userSid));
                var security = new MutexSecurity();
                security.SetOwner(userSid);
                security.SetAccessRuleProtection(true, false);
                security.AddAccessRule(new MutexAccessRule(userSid, MutexRights.FullControl, AccessControlType.Allow));

                // Do not use initial ownership: the kernel may return an existing
                // object, and ownership is established only by WaitOne below.
                candidate = new Mutex(false, name, out _, security);
                // Security descriptors passed to the constructor apply only to a
                // newly created object. Validate an existing object's owner and ACL too.
                var currentSecurity = candidate.GetAccessControl();
                if (!userSid.Equals(currentSecurity.GetOwner(typeof(SecurityIdentifier))))
                    throw new UnauthorizedAccessException("The exclusive lock is not owned by the current user.");
                bool hasUserAccess = false;
                foreach (MutexAccessRule rule in currentSecurity.GetAccessRules(true, true, typeof(SecurityIdentifier)))
                {
                    if (rule.AccessControlType != AccessControlType.Allow)
                        continue;
                    if (!userSid.Equals(rule.IdentityReference))
                        throw new UnauthorizedAccessException("The exclusive lock has an unexpected access rule.");
                    if ((rule.MutexRights & MutexRights.FullControl) == MutexRights.FullControl)
                        hasUserAccess = true;
                }
                if (!hasUserAccess)
                    throw new UnauthorizedAccessException("The exclusive lock lacks the expected user access.");

                bool acquired;
                try
                {
                    acquired = candidate.WaitOne(0);
                }
                catch (AbandonedMutexException)
                {
                    // Windows grants ownership to the waiting thread when the
                    // former owner terminated. The vault itself is still verified.
                    acquired = true;
                }
                if (!acquired)
                    return false;
                instanceMutex = candidate;
                candidate = null;
                return true;
            }
            catch (Exception ex)
            {
                // Fail closed. Never run with an unsecured or session-local fallback.
                error = ex.Message;
                return false;
            }
            finally
            {
                candidate?.Dispose();
            }
        }

        // ======================================================================================================
        [STAThread]
        static void Main()
        {
            Mutex instanceMutex = null;
            string lockError = null;
            bool acquired = false;
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                {
                    SecurityIdentifier userSid = identity.User;
                    acquired = TryAcquireSingleInstance(GetSingleInstanceMutexName(userSid), userSid, out instanceMutex, out lockError);
                }
            }
            catch (Exception ex)
            {
                lockError = ex.Message;
            }
            if (!acquired)
            {
                if (lockError == null)
                    MessageBox.Show(StartupSecurityMessage("single_instance_running"), Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(StartupSecurityMessage("single_instance_lock_failed"), Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (instanceMutex)
            {
                try
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    // TS HYPER LOADER
                    if (!TSHyperLoader())
                    {
                        return;
                    }
                    Form targetForm = File.Exists(ts_data_xml_path) ? (Form)new AstelLogin() : (Form)new AstelSignIn();
                    Application.Run(targetForm);
                }
                finally
                {
                    try
                    {
                        // SECURITY SAFETY NET: clean the key before releasing
                        // exclusive access for another process of this account.
                        TS_AES_Encryption.ClearKey();
                    }
                    finally
                    {
                        instanceMutex.ReleaseMutex();
                    }
                }
            }
        }
        // TS HYPER LOADER WRAPPER
        // ======================================================================================================
        private static bool TSHyperLoader()
        {
            try
            {
                if (!HasRequiredEnglishLanguage())
                {
                    ShowLanguageAlert(0);
                    return false;
                }
                try { EnsureSettingsFileAndSchema(); }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_settings_failed"));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                return false;
            }
        }
        private static bool HasRequiredEnglishLanguage()
        {
            if (!Directory.Exists(ts_lf) || !File.Exists(ts_lang_en)) return false;
            var english = new TSGetLangs(ts_lang_en);
            string title = english.TSReadLangs("SoftwareUpdate", "su_title");
            return !string.IsNullOrWhiteSpace(title) && title != "N/A Langs" && title.Contains("{0}");
        }
        // SHOW LANGUAGE ALERT TO USER
        // ======================================================================================================
        internal static string StartupMessage(string key)
        {
            // Only an emergency English fallback is embedded: language files can
            // themselves be missing or damaged before startup is able to load them.
            string fallback;
            switch (key)
            {
                case "startup_lang_missing": fallback = "The language folder or required English.ini is missing or damaged."; break;
                case "startup_redownload": fallback = "Would you like to open the latest release page and download the software again?"; break;
                case "startup_settings_failed": fallback = "Settings could not be loaded or saved safely. Close other instances and check write permissions, then try again."; break;
                default: fallback = "The application could not start safely. Please try again."; break;
            }
            try
            {
                string code = TSPreloaderSetDefaultLanguage(CultureInfo.CurrentUICulture.Name);
                string path = AllLanguageFiles.TryGetValue(code, out string selected) ? selected : ts_lang_en;
                string text = new TSGetLangs(path).TSReadLangs("Startup", key);
                if (!string.IsNullOrWhiteSpace(text) && text != "N/A Langs") return text;
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            return fallback;
        }
        private static void ShowLanguageAlert(int alertMode)
        {
            string message = StartupMessage("startup_lang_missing") + Environment.NewLine + Environment.NewLine + StartupMessage("startup_redownload");
            if (TS_MessageBoxEngine.TS_MessageBox(null, 7, message) == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true }); }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    TS_MessageBoxEngine.TS_MessageBox(null, 3, StartupMessage("startup_unexpected_error"));
                }
            }
        }
        // CONFIGURATION FILE & SCHEMA MANAGEMENT
        // ======================================================================================================

        private static void EnsureSettingsFileAndSchema()
        {
            string uiLang = CultureInfo.CurrentUICulture.Name;
            var defaults = GetDefaultSettings(uiLang)
                .Select(x => new KeyValuePair<string, string>(x.Key, x.ValueFactory())).ToList();
            new TSSettingsModule(ts_sf).TSInitializeSettings(ts_settings_container, defaults);
        }

        // DEFAULT SETTINGS
        // ======================================================================================================
        /*
            -- ThemeStatus
            ---------------------------
            0 = Dark Theme
            1 = Light Theme
            2 = System Theme

            -- LanguageStatus
            ---------------------------
            Moved to TSModules.cs

            -- StartupStatus
            ---------------------------
            1 = Full Screen
            0 = Windowed

            -- AutoBackupStatus
            ---------------------------
            1 = On
            0 = Off

            -- SafetyWarnings
            ---------------------------
            1 = On
            0 = Off

            -- PasswordMask
            ---------------------------
            1 = On
            0 = Off

            -- LoginPassVisible
            ---------------------------
            1 = On
            0 = Off
        */
        private static IEnumerable<(string Key, Func<string> ValueFactory)> GetDefaultSettings(string uiLang)
        {
            // GLOBAL
            yield return ("ThemeStatus", () => Convert.ToString(TSThemeModeHelper.GetSystemTheme(2)));
            yield return ("LanguageStatus", () => TSPreloaderSetDefaultLanguage(uiLang));
            yield return ("StartupStatus", () => "0");
            // APPLICATION SPECIFIC
            yield return ("AutoBackupStatus", () => "1");
            yield return ("SafetyWarnings", () => "1");
            yield return ("PasswordMask", () => "1");
            // APPLICATION LOGIN
            yield return ("LoginPassVisible", () => "0");
        }
    }
}