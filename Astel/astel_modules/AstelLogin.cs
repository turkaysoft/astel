using Astel.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
// TS MODULES
using static Astel.TSModules;
using static Astel.TSSecureModule;
using Timer = System.Windows.Forms.Timer;

namespace Astel.astel_modules
{
    // Online UI throttle only; this does not prevent offline attacks against a copied vault.
    internal sealed class PersistentLoginThrottle
    {
        internal const int MaxAttempts = 3, LockoutSeconds = 30;
        private const long LockoutMilliseconds = LockoutSeconds * 1000L;
        private enum ActionKind { Read, Failure, Reset }
        private sealed class AttemptState
        {
            internal int Failures;
            internal long DeadlineUtcTicks, MonotonicDeadline;
        }
        private sealed class SharedState
        {
            internal AttemptState Current = new AttemptState();
            internal bool FolderReady, Fallback, StorageWarning;
        }
        private static readonly Dictionary<string, SharedState> States =
            new Dictionary<string, SharedState>(StringComparer.OrdinalIgnoreCase);
        private readonly SharedState _shared;
        private readonly string _path, _role;
        private readonly Func<DateTime> _utcNow;
        private readonly Func<long> _monotonicMilliseconds;

        internal PersistentLoginThrottle(string role)
            : this(role, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                  "Turkaysoft", "Astel", "Throttle", role + ".bin"), () => DateTime.UtcNow,
                  () => (long)(Stopwatch.GetTimestamp() * (1000.0 / Stopwatch.Frequency)))
        {
        }
        internal PersistentLoginThrottle(string role, string path, Func<DateTime> utcNow, Func<long> monotonicMilliseconds)
        {
            if (role != "login" && role != "import") throw new ArgumentException(nameof(role));
            _role = role;
            _path = Path.GetFullPath(path);
            _utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
            _monotonicMilliseconds = monotonicMilliseconds ?? throw new ArgumentNullException(nameof(monotonicMilliseconds));
            // No files are opened or created until the preloader or an authentication attempt.
            lock (States)
            {
                string scope = role + "|" + _path;
                if (!States.TryGetValue(scope, out _shared))
                    States.Add(scope, _shared = new SharedState());
            }
        }

        internal int FailedAttempts { get { lock (_shared) return _shared.Current.Failures; } }
        internal bool StorageWarning { get { lock (_shared) return _shared.StorageWarning; } }
        internal int RemainingSeconds { get { lock (_shared) return Remaining(_shared.Current); } }
        internal int CheckLockout() => Process(ActionKind.Read);
        internal int RecordFailure() => Process(ActionKind.Failure);
        internal void Reset() => Process(ActionKind.Reset);
        internal bool Tick() => RemainingSeconds == 0 && CheckLockout() == 0;

        private int Remaining(AttemptState state)
        {
            if (state.Failures < MaxAttempts) return 0;
            long ms = state.MonotonicDeadline - _monotonicMilliseconds();
            return ms <= 0 ? 0 : (int)Math.Min(LockoutSeconds, (ms + 999L) / 1000L);
        }
        private AttemptState NewLock()
        {
            return new AttemptState
            {
                Failures = MaxAttempts,
                DeadlineUtcTicks = _utcNow().AddSeconds(LockoutSeconds).Ticks,
                MonotonicDeadline = _monotonicMilliseconds() + LockoutMilliseconds
            };
        }
        private bool Normalize(AttemptState state)
        {
            if (state.Failures < MaxAttempts) return false;
            bool dirty = false;
            AttemptState previous = _shared.Current;
            if (previous.DeadlineUtcTicks == state.DeadlineUtcTicks && previous.Failures == MaxAttempts)
            {
                state.MonotonicDeadline = previous.MonotonicDeadline;
            }
            else
            {
                long remaining = state.DeadlineUtcTicks - _utcNow().Ticks;
                if (remaining > TimeSpan.FromSeconds(LockoutSeconds).Ticks)
                {
                    // A backward wall-clock change cannot cause a longer-than-30-second wait.
                    state.DeadlineUtcTicks = _utcNow().AddSeconds(LockoutSeconds).Ticks;
                    remaining = TimeSpan.FromSeconds(LockoutSeconds).Ticks;
                    dirty = true;
                }
                long milliseconds = Math.Max(0, (remaining + TimeSpan.TicksPerMillisecond - 1) / TimeSpan.TicksPerMillisecond);
                state.MonotonicDeadline = _monotonicMilliseconds() + milliseconds;
            }
            if (Remaining(state) == 0)
            {
                state.Failures = 0;
                state.DeadlineUtcTicks = state.MonotonicDeadline = 0;
                dirty = true;
            }
            return dirty;
        }
        private bool Apply(AttemptState state, ActionKind action)
        {
            if (action == ActionKind.Reset)
            {
                state.Failures = 0;
                state.DeadlineUtcTicks = state.MonotonicDeadline = 0;
                return true;
            }
            if (action != ActionKind.Failure || Remaining(state) > 0) return false;
            if (++state.Failures >= MaxAttempts)
            {
                AttemptState locked = NewLock();
                state.DeadlineUtcTicks = locked.DeadlineUtcTicks;
                state.MonotonicDeadline = locked.MonotonicDeadline;
            }
            return true;
        }
        private int Process(ActionKind action)
        {
            lock (_shared)
            {
                if (_shared.Fallback)
                {
                    Normalize(_shared.Current);
                    Apply(_shared.Current, action);
                    return Remaining(_shared.Current);
                }
                try
                {
                    using (Mutex mutex = OpenMutex())
                    {
                        bool acquired = false;
                        try
                        {
                            try { acquired = mutex.WaitOne(2000); }
                            catch (AbandonedMutexException) { acquired = true; }
                            if (!acquired) throw new IOException("Throttle state is busy.");
                            EnsureFolder();
                            AttemptState state;
                            bool dirty = false;
                            try { state = ReadState(); }
                            catch (CryptographicException) { state = NewLock(); dirty = true; _shared.StorageWarning = true; }
                            catch (InvalidDataException) { state = NewLock(); dirty = true; _shared.StorageWarning = true; }
                            dirty |= Normalize(state);
                            dirty |= Apply(state, action);
                            if (dirty) WriteState(state);
                            _shared.Current = state;
                            if (action == ActionKind.Reset) _shared.StorageWarning = false;
                            return Remaining(state);
                        }
                        finally { if (acquired) mutex.ReleaseMutex(); }
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is CryptographicException || ex is SecurityException ||
                    ex is WaitHandleCannotBeOpenedException || ex is NotSupportedException)
                {
                    // Never silently bypass a broken state store. Wait once, then continue
                    // with shared session-only protection so a damaged store cannot brick login.
                    _shared.StorageWarning = true;
                    _shared.Fallback = true;
                    _shared.Current = action == ActionKind.Reset ? new AttemptState() : NewLock();
                    return Remaining(_shared.Current);
                }
            }
        }

        private Mutex OpenMutex()
        {
            string hash;
            using (var sha = SHA256.Create())
                hash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(_path.ToUpperInvariant()))).Replace("-", "");
            var security = new MutexSecurity();
            security.SetAccessRuleProtection(true, false);
            security.AddAccessRule(new MutexAccessRule(WindowsIdentity.GetCurrent().User, MutexRights.FullControl, AccessControlType.Allow));
            return new Mutex(false, "Global\\AstelThrottle-" + hash, out _, security);
        }
        private static FileSecurity PrivateFileSecurity()
        {
            var security = new FileSecurity();
            security.SetAccessRuleProtection(true, false);
            security.AddAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.FullControl, AccessControlType.Allow));
            return security;
        }
        private void EnsureFolder()
        {
            if (_shared.FolderReady) return;
            string directory = Path.GetDirectoryName(_path);
            var security = new DirectorySecurity();
            security.SetAccessRuleProtection(true, false);
            foreach (SecurityIdentifier sid in new[] { WindowsIdentity.GetCurrent().User, new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null) })
                security.AddAccessRule(new FileSystemAccessRule(sid, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
            Directory.CreateDirectory(directory, security);
            Directory.SetAccessControl(directory, security);
            if (File.Exists(_path)) File.SetAccessControl(_path, PrivateFileSecurity());
            _shared.FolderReady = true;
        }
        private byte[] Entropy() => Encoding.UTF8.GetBytes("Astel.Throttle.v1|" + _role);
        private AttemptState ReadState()
        {
            byte[] protectedBytes;
            try
            {
                using (var file = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (file.Length <= 0 || file.Length > 4096) throw new InvalidDataException("Invalid throttle state.");
                    protectedBytes = new byte[(int)file.Length];
                    int offset = 0;
                    while (offset < protectedBytes.Length)
                    {
                        int count = file.Read(protectedBytes, offset, protectedBytes.Length - offset);
                        if (count == 0) throw new InvalidDataException("Incomplete throttle state.");
                        offset += count;
                    }
                }
            }
            catch (FileNotFoundException)
            {
                // A missing file is normal on first use, not after attempts in this process.
                if (_shared.Current.Failures > 0) throw new InvalidDataException("Missing throttle state.");
                return new AttemptState();
            }
            byte[] raw = null;
            try
            {
                raw = ProtectedData.Unprotect(protectedBytes, Entropy(), DataProtectionScope.CurrentUser);
                if (raw.Length != 13 || raw[0] != 1) throw new InvalidDataException("Invalid throttle record.");
                int failures = BitConverter.ToInt32(raw, 1);
                long deadline = BitConverter.ToInt64(raw, 5);
                if (failures < 0 || failures > MaxAttempts || deadline < 0 || deadline > DateTime.MaxValue.Ticks ||
                    (failures == MaxAttempts ? deadline == 0 : deadline != 0))
                    throw new InvalidDataException("Invalid throttle values.");
                return new AttemptState { Failures = failures, DeadlineUtcTicks = deadline };
            }
            finally { if (raw != null) Array.Clear(raw, 0, raw.Length); }
        }
        private void WriteState(AttemptState state)
        {
            byte[] raw = new byte[13];
            raw[0] = 1;
            Buffer.BlockCopy(BitConverter.GetBytes(state.Failures), 0, raw, 1, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(state.DeadlineUtcTicks), 0, raw, 5, 8);
            string temporary = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                byte[] encrypted = ProtectedData.Protect(raw, Entropy(), DataProtectionScope.CurrentUser);
                using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
                {
                    file.Write(encrypted, 0, encrypted.Length);
                    file.Flush(true);
                }
                File.SetAccessControl(temporary, PrivateFileSecurity());
                if (File.Exists(_path)) File.Replace(temporary, _path, null);
                else File.Move(temporary, _path);
                File.SetAccessControl(_path, PrivateFileSecurity());
            }
            finally
            {
                Array.Clear(raw, 0, raw.Length);
                try { if (File.Exists(temporary)) File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }
    }

    public partial class AstelLogin : Form
    {
        public AstelLogin()
        {
            InitializeComponent();
            AstelMain.ProtectCredentialTextBox(this, TxtPassword, () => login_global_lang);
            _lockoutTimer = new Timer
            {
                Interval = 1000
            };
            _lockoutTimer.Tick += LockoutTimer_Tick;
            if (components == null) components = new Container();
            components.Add(_lockoutTimer);
        }
        // LOGIN PRELOADER
        // ======================================================================================================
        string login_global_lang;
        private readonly PersistentLoginThrottle _loginThrottle = new PersistentLoginThrottle("login");
        private readonly Timer _lockoutTimer;
        public void Login_system_preloader()
        {
            try
            {
                TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
                int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
                theme_mode = TSThemeModeHelper.GetSystemTheme(theme_mode);
                //
                TSThemeModeHelper.SetThemeMode(theme_mode == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                BackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor2");
                Panel_BG.BackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor");
                //
                foreach (Control control in Panel_BG.Controls)
                {
                    if (control is Label label)
                    {
                        label.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_LabelColor1");
                    }
                }
                foreach (Control control in Panel_BG.Controls)
                {
                    if (control is TextBox textbox)
                    {
                        textbox.BackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor2");
                        textbox.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_LabelColor1");
                    }
                }
                foreach (Control control in Panel_BG.Controls)
                {
                    if (control is Button button)
                    {
                        button.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "DynamicThemeActiveBtnBGColor");
                        button.BackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_AccentColor");
                        button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_AccentColor");
                        button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_AccentColor");
                        button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme_mode, "AccentColorHover");
                    }
                }
                //
                TSImageRenderer(BtnLogin, theme_mode == 1 ? Resources.ct_login_light : Resources.ct_login_dark, 18, ContentAlignment.MiddleRight);
                //
                LabelHeader.BackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor2");
                LabelHeader.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_LabelColor1");
                CheckPassword.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_LabelColor1");
                CheckPassword.CheckedColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_AccentColor");
                CheckPassword.CheckMarkColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor2");
                CheckPassword.UncheckedBorderColor = TS_ThemeEngine.ColorMode(theme_mode, "CheckBoxUnCheckBorderColor");
                // ======================================================================================================
                string lang_code = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
                string selectedLangCode = TSPreloaderSetDefaultLanguage(lang_code);
                string lang_file_path = AllLanguageFiles[selectedLangCode];
                TSGetLangs software_lang = new TSGetLangs(lang_file_path);
                login_global_lang = lang_file_path;
                // TEXTS
                Text = string.Format(software_lang.TSReadLangs("AstelLogin", "al_title"), Application.ProductName);
                LabelHeader.Text = string.Format(software_lang.TSReadLangs("AstelLogin", "al_header"), Environment.UserName);
                LabelPassword.Text = software_lang.TSReadLangs("AstelLogin", "al_label_password");
                CheckPassword.Text = software_lang.TSReadLangs("AstelLogin", "al_visible");
                BtnLogin.Text = " " + software_lang.TSReadLangs("AstelLogin", "al_btn");
                // PASS VISIBLE MODE
                string pass_vis_mode = software_read_settings.TSReadSettings(ts_settings_container, "LoginPassVisible");
                if (string.IsNullOrEmpty(pass_vis_mode)) { pass_vis_mode = "0"; }
                bool pass_vis_mode_bool = pass_vis_mode == "1";
                TxtPassword.UseSystemPasswordChar = !pass_vis_mode_bool;
                CheckPassword.Checked = pass_vis_mode_bool;
                if (!_isBusy) ApplyLoginThrottleUi(software_lang, _loginThrottle.CheckLockout());
            }
            catch (Exception) { }
        }
        // LOGIN LOAD
        // ======================================================================================================
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                Login_system_preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        private void AstelLogin_Load(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = true;
            AcceptButton = BtnLogin;
            //
            Login_system_preloader();
        }
        // LOGIN BTN
        // ======================================================================================================
        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            await Login_system();
        }
        // LOGIN FUNCTION
        // ======================================================================================================
        private bool _isBusy;
        private async Task Login_system()
        {
            if (_isBusy) return;
            TSGetLangs software_lang = new TSGetLangs(login_global_lang);
            string get_password = TxtPassword.Text;
            int remaining = _loginThrottle.CheckLockout();
            if (remaining > 0)
            {
                ApplyLoginThrottleUi(software_lang, remaining);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelLogin", "al_throttle_active"), remaining));
                return;
            }
            if (string.IsNullOrEmpty(get_password))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelLogin", "al_password_info"));
                return;
            }
            //
            Text = $"{string.Format(software_lang.TSReadLangs("AstelLogin", "al_title"), Application.ProductName)} - " + software_lang.TSReadLangs("AstelLogin", "al_check_login");
            TxtPassword.Enabled = false;
            BtnLogin.Enabled = false;
            //
            _isBusy = true;
            VaultUnlockStatus login_result = VaultUnlockStatus.OperationFailed;
            XDocument approvedDocument = null;
            byte[] candidateKey = null;
            bool recoveryDeclined = false;
            try
            {
                login_result = await Task.Run(() =>
                    TryUnlockVault(ts_data_xml_path, get_password, out approvedDocument, out candidateKey,
                        requireCurrentSession: false, allowRollbackRecovery: true));
                if (login_result == VaultUnlockStatus.Success)
                {
                    TS_AES_Encryption.SetKey(candidateKey);
                }
                else if ((login_result == VaultUnlockStatus.RollbackDetected ||
                          login_result == VaultUnlockStatus.RevisionAnchorUnavailable) &&
                          approvedDocument != null && candidateKey != null)
                {
                    bool resetUnavailableAnchor = login_result == VaultUnlockStatus.RevisionAnchorUnavailable;
                    string warning = software_lang.TSReadLangs("SecurityMessages", VaultUnlockErrorKey(login_result)) +
                        "\n\n" + software_lang.TSReadLangs("SecurityMessages", resetUnavailableAnchor
                            ? "vault_revision_recovery_confirm" : "vault_rollback_recovery_confirm");
                    if (TS_MessageBoxEngine.TS_MessageBox(this, 6, warning) == DialogResult.Yes)
                    {
                        // Confirm the exact authenticated revision on disk. A different
                        // file or failed anchor write must not publish the session key.
                        login_result = await Task.Run(() =>
                        {
                            try
                            {
                                AcceptAuthenticatedRollback(approvedDocument, candidateKey, resetUnavailableAnchor);
                                TS_AES_Encryption.SetKey(candidateKey);
                                return VaultUnlockStatus.Success;
                            }
                            catch (Exception ex) { return ClassifyVaultException(ex); }
                        });
                    }
                    else recoveryDeclined = true;
                }
            }
            catch (Exception ex)
            {
                login_result = ClassifyVaultException(ex);
            }
            finally
            {
                if (candidateKey != null) Array.Clear(candidateKey, 0, candidateKey.Length);
                approvedDocument = null;
                _isBusy = false;
            }
            if (login_result == VaultUnlockStatus.Success)
            {
                _loginThrottle.Reset();
                TxtPassword.Text = "";
                TSClipboardSecurity.ClearOwnClipboardIfPresent();
                new AstelMain().Show();
                Hide();
            }
            else if (login_result != VaultUnlockStatus.WrongPassword)
            {
                if (!recoveryDeclined)
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("SecurityMessages", VaultUnlockErrorKey(login_result)));
                TxtPassword.Text = "";
                BeginInvoke(new Action(() =>
                {
                    TxtPassword.Focus();
                }));
            }
            else
            {
                // Persist the failed verifier attempt before nested modal message handling.
                remaining = _loginThrottle.RecordFailure();
                TxtPassword.Text = "";
                ApplyLoginThrottleUi(software_lang, remaining);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelLogin", "al_password_failed"), "\n\n"));
                if (remaining == 0) BeginInvoke(new Action(() => TxtPassword.Focus()));
            }
            ApplyLoginThrottleUi(software_lang, _loginThrottle.RemainingSeconds);
        }
        // LOGIN THROTTLE (persistent 3 wrong attempts -> 30 s)
        // ======================================================================================================
        private void ApplyLoginThrottleUi(TSGetLangs language, int remaining)
        {
            BtnLogin.Enabled = TxtPassword.Enabled = remaining == 0;
            Text = string.Format(language.TSReadLangs("AstelLogin", "al_title"), Application.ProductName);
            if (remaining > 0)
            {
                BtnLogin.Text = " " + string.Format(language.TSReadLangs("AstelLogin", "al_throttle_countdown"), remaining);
                Text += " - " + string.Format(language.TSReadLangs("AstelLogin", "al_throttle_info"), "\n\n", remaining);
                _lockoutTimer.Start();
            }
            else
            {
                _lockoutTimer.Stop();
                BtnLogin.Text = " " + language.TSReadLangs("AstelLogin", "al_btn");
            }
            if (_loginThrottle.StorageWarning)
                Text += " - " + language.TSReadLangs("SecurityMessages", "throttle_state_unavailable");
        }
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            _loginThrottle.Tick();
            ApplyLoginThrottleUi(new TSGetLangs(login_global_lang), _loginThrottle.RemainingSeconds);
        }
        // RE-LOGIN AFTER AUTO-LOCK: clear the password box and re-apply UI state
        // ======================================================================================================
        public void ResetForRelogin()
        {
            if (TxtPassword != null)
                TxtPassword.Text = "";

            _lockoutTimer.Stop();
            BtnLogin.Enabled = true;
            TxtPassword.Enabled = true;
            Login_system_preloader();
        }
        // CHECK PASSWORD VISIBLE
        // ======================================================================================================
        private void CheckPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckPassword.Checked == true)
            {
                TxtPassword.UseSystemPasswordChar = false;
            }
            else if (CheckPassword.Checked == false)
            {
                TxtPassword.UseSystemPasswordChar = true;
            }
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LoginPassVisible", (CheckPassword.Checked ? 1 : 0).ToString());
            }
            catch (Exception) { }
        }
        // EXIT
        // ======================================================================================================
        private void AstelLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isBusy) { e.Cancel = true; return; }
            _lockoutTimer.Stop();
            if (TxtPassword != null)
                TxtPassword.Text = "";
            TSClipboardSecurity.ClearOwnClipboardIfPresent();
            TS_AES_Encryption.ClearKey();
            Application.Exit();
        }
    }
}