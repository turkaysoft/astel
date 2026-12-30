using Astel.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
// TS MODULES
using static Astel.TSModules;
using static Astel.TSSecureModule;

namespace Astel.astel_modules
{
    public partial class AstelPasswordPrompt : Form
    {
        // SOURCE VAULT UNLOCK DIALOG (used by .astel import / drag&drop)
        // ======================================================================================================
        private readonly string sourceFilePath;
        public byte[] SourceKey { get; private set; }
        public XDocument SourceDocument { get; private set; }
        public bool IsBusy { get; private set; }
        public AstelPasswordPrompt(string filePath)
        {
            InitializeComponent();
            AstelMain.ProtectCredentialTextBox(this, TxtPassword, () => prompt_global_lang);
            sourceFilePath = filePath;
            _lockoutTimer = new Timer
            {
                Interval = 1000
            };
            _lockoutTimer.Tick += LockoutTimer_Tick;
            if (components == null) components = new Container();
            components.Add(_lockoutTimer);
        }
        // IMPORT THROTTLE: global persisted attempt count (not per source filename)
        // ======================================================================================================
        private readonly PersistentLoginThrottle _loginThrottle = new PersistentLoginThrottle("import");
        private readonly Timer _lockoutTimer;
        // PRELOADER
        // ======================================================================================================
        string prompt_global_lang;
        public void Prompt_system_preloader()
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
                LabelHeader.BackColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor2");
                LabelHeader.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_LabelColor1");
                CheckPassword.ForeColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_LabelColor1");
                CheckPassword.CheckedColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_AccentColor");
                CheckPassword.CheckMarkColor = TS_ThemeEngine.ColorMode(theme_mode, "TSBT_BGColor2");
                CheckPassword.UncheckedBorderColor = TS_ThemeEngine.ColorMode(theme_mode, "CheckBoxUnCheckBorderColor");
                //
                TSImageRenderer(BtnUnlock, theme_mode == 1 ? Resources.ct_unlock_light : Resources.ct_unlock_dark, 18, ContentAlignment.MiddleRight);
                //
                // ======================================================================================================
                string lang_code = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
                string selectedLangCode = TSPreloaderSetDefaultLanguage(lang_code);
                string lang_file_path = AllLanguageFiles[selectedLangCode];
                TSGetLangs software_lang = new TSGetLangs(lang_file_path);
                prompt_global_lang = lang_file_path;
                // TEXTS
                Text = string.Format(software_lang.TSReadLangs("AstelPasswordPrompt", "ap_title"), Application.ProductName);
                LabelHeader.Text = software_lang.TSReadLangs("AstelPasswordPrompt", "ap_header");
                LabelPassword.Text = software_lang.TSReadLangs("AstelPasswordPrompt", "ap_label_password");
                CheckPassword.Text = software_lang.TSReadLangs("AstelPasswordPrompt", "ap_visible");
                BtnUnlock.Text = " " + software_lang.TSReadLangs("AstelPasswordPrompt", "ap_btn");
                // PASS VISIBLE MODE
                string pass_vis_mode = software_read_settings.TSReadSettings(ts_settings_container, "LoginPassVisible");
                if (string.IsNullOrEmpty(pass_vis_mode)) { pass_vis_mode = "0"; }
                bool pass_vis_mode_bool = pass_vis_mode == "1";
                TxtPassword.UseSystemPasswordChar = !pass_vis_mode_bool;
                CheckPassword.Checked = pass_vis_mode_bool;
                if (!IsBusy) ApplyPromptThrottleUi(software_lang, _loginThrottle.CheckLockout());
            }
            catch (Exception) { }
        }
        // LOAD
        // ======================================================================================================
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                Prompt_system_preloader();
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        private void AstelPasswordPrompt_Load(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = true;
            AcceptButton = BtnUnlock;
            //
            Prompt_system_preloader();
        }
        // UNLOCK BTN
        // ======================================================================================================
        private async void BtnUnlock_Click(object sender, EventArgs e)
        {
            await Unlock_source_vault();
        }
        // UNLOCK FUNCTION
        // ======================================================================================================
        private async Task Unlock_source_vault()
        {
            if (IsBusy) return;
            TSGetLangs software_lang = new TSGetLangs(prompt_global_lang);
            string get_password = TxtPassword.Text;
            int remaining = _loginThrottle.CheckLockout();
            if (remaining > 0)
            {
                ApplyPromptThrottleUi(software_lang, remaining);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelPasswordPrompt", "ap_throttle_active"), remaining));
                return;
            }
            if (string.IsNullOrEmpty(get_password))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelPasswordPrompt", "ap_password_info"));
                return;
            }
            //
            Text = $"{string.Format(software_lang.TSReadLangs("AstelPasswordPrompt", "ap_title"), Application.ProductName)} - " + software_lang.TSReadLangs("AstelPasswordPrompt", "ap_check");
            TxtPassword.Enabled = false;
            BtnUnlock.Enabled = false;
            //
            IsBusy = true;
            VaultUnlockStatus unlock_result = await Task.Run(() =>
            {
                var result = TryUnlockVault(sourceFilePath, get_password, out XDocument doc, out byte[] key);
                if (result == VaultUnlockStatus.Success)
                {
                    SourceDocument = doc;
                    SourceKey = key; // caller owns and clears the verified import key.
                }
                return result;
            });
            IsBusy = false;
            if (unlock_result == VaultUnlockStatus.WrongPassword)
                remaining = _loginThrottle.RecordFailure();
            else if (unlock_result == VaultUnlockStatus.Success)
                _loginThrottle.Reset();
            if (Owner is AstelMain owner && owner.VaultLockPending)
            {
                TxtPassword.Text = "";
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            if (unlock_result == VaultUnlockStatus.Success)
            {

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                TxtPassword.Text = "";
                if (unlock_result == VaultUnlockStatus.WrongPassword)
                {
                    ApplyPromptThrottleUi(software_lang, remaining);
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelPasswordPrompt", "ap_password_failed"), "\n\n", "\n\n"));
                }
                else
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("SecurityMessages", VaultUnlockErrorKey(unlock_result)));
                }
                ApplyPromptThrottleUi(software_lang, _loginThrottle.RemainingSeconds);
                if (_loginThrottle.RemainingSeconds == 0) TxtPassword.Focus();
            }
        }
        // IMPORT THROTTLE: same persistent role for every source filename
        // ======================================================================================================
        private void ApplyPromptThrottleUi(TSGetLangs language, int remaining)
        {
            BtnUnlock.Enabled = TxtPassword.Enabled = remaining == 0;
            Text = string.Format(language.TSReadLangs("AstelPasswordPrompt", "ap_title"), Application.ProductName);
            if (remaining > 0)
            {
                BtnUnlock.Text = " " + string.Format(language.TSReadLangs("AstelPasswordPrompt", "ap_throttle_countdown"), remaining);
                Text += " - " + string.Format(language.TSReadLangs("AstelPasswordPrompt", "ap_throttle_active"), remaining);
                _lockoutTimer.Start();
            }
            else
            {
                _lockoutTimer.Stop();
                BtnUnlock.Text = " " + language.TSReadLangs("AstelPasswordPrompt", "ap_btn");
            }
            if (_loginThrottle.StorageWarning)
                Text += " - " + language.TSReadLangs("SecurityMessages", "throttle_state_unavailable");
        }
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            _loginThrottle.Tick();
            ApplyPromptThrottleUi(new TSGetLangs(prompt_global_lang), _loginThrottle.RemainingSeconds);
        }
        // CHECK PASSWORD VISIBLE
        // ======================================================================================================
        private void CheckPassword_CheckedChanged(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = !CheckPassword.Checked;
        }
        // EXIT
        // ======================================================================================================
        private void AstelPasswordPrompt_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsBusy) { e.Cancel = true; return; }
            TSClipboardSecurity.ClearOwnClipboardIfPresent();
            _lockoutTimer.Stop();
            TxtPassword.Text = "";
            if (DialogResult != DialogResult.OK && SourceKey != null)
            {
                Array.Clear(SourceKey, 0, SourceKey.Length);
                SourceKey = null;
                SourceDocument = null;
            }
        }
    }
}