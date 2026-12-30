using Astel.Properties;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
// TS MODULES
using static Astel.TSModules;
using static Astel.TSSecureModule;

namespace Astel.astel_modules
{
    public partial class AstelSignIn : Form
    {
        public AstelSignIn()
        {
            InitializeComponent();
            AstelMain.ProtectCredentialTextBox(this, TxtPassword, () => signin_global_lang);
            AstelMain.ProtectCredentialTextBox(this, TxtPasswordRepeat, () => signin_global_lang);
        }
        // SIGN IN PRELOADER
        // ======================================================================================================
        string signin_global_lang;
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
                TSImageRenderer(BtnSignIn, theme_mode == 1 ? Resources.ct_confirm_light : Resources.ct_confirm_dark, 18, ContentAlignment.MiddleRight);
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
                signin_global_lang = lang_file_path;
                // TEXTS
                Text = string.Format(software_lang.TSReadLangs("AstelSignIn", "as_title"), Application.ProductName);
                LabelHeader.Text = software_lang.TSReadLangs("AstelSignIn", "as_header");
                LabelPassword.Text = software_lang.TSReadLangs("AstelSignIn", "as_label_password");
                LabelPasswordRepeat.Text = software_lang.TSReadLangs("AstelSignIn", "as_label_password_repeat");
                CheckPassword.Text = software_lang.TSReadLangs("AstelSignIn", "as_visible");
                BtnSignIn.Text = " " + software_lang.TSReadLangs("AstelSignIn", "as_btn");
                // PASS VISIBLE MODE
                string pass_vis_mode = software_read_settings.TSReadSettings(ts_settings_container, "LoginPassVisible");
                if (string.IsNullOrEmpty(pass_vis_mode)) { pass_vis_mode = "0"; }
                bool pass_vis_mode_bool = pass_vis_mode == "1";
                TxtPassword.UseSystemPasswordChar = !pass_vis_mode_bool;
                CheckPassword.Checked = pass_vis_mode_bool;
            }
            catch (Exception) { }
        }
        // SIGN IN LOAD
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
        private void AstelSignIn_Load(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = true;
            TxtPasswordRepeat.UseSystemPasswordChar = true;
            AcceptButton = BtnSignIn;
            //
            Login_system_preloader();
        }
        // SIGN IN BTN
        // ======================================================================================================
        private async void BtnSignIn_Click(object sender, EventArgs e)
        {
            await Sign_in_function();
        }
        // SIGN IN FUNCTION
        // ======================================================================================================
        private bool _isBusy;
        private async Task Sign_in_function()
        {
            if (_isBusy) return;
            TSGetLangs software_lang = new TSGetLangs(signin_global_lang);
            string password_1 = TxtPassword.Text;
            string password_2 = TxtPasswordRepeat.Text;
            //
            if (string.IsNullOrEmpty(password_1))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelSignIn", "as_password_info"));
                BeginInvoke(new Action(() =>
                {
                    TxtPassword.Focus();
                }));
                return;
            }
            if (string.IsNullOrEmpty(password_2))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelSignIn", "as_password_repeat_info"));
                BeginInvoke(new Action(() =>
                {
                    TxtPasswordRepeat.Focus();
                }));
                return;
            }
            if (password_1.Length < 12 || password_1.Length > 128)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelSignIn", "as_password_req_info"), 12, 128));
                BeginInvoke(new Action(() =>
                {
                    TxtPassword.Focus();
                }));
                return;
            }
            if (password_1 != password_2)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelSignIn", "as_password_set_failed"), "\n"));
                return;
            }
            //
            DialogResult loss_warning = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("AstelSignIn", "as_password_loss_warning"), "\n\n", "\n\n", "\n\n", "\n\n"));
            if (loss_warning != DialogResult.Yes)
            {
                return;
            }
            //
            Text = $"{string.Format(software_lang.TSReadLangs("AstelSignIn", "as_title"), Application.ProductName)} - " + software_lang.TSReadLangs("AstelSignIn", "as_check_signin");
            TxtPassword.Enabled = false;
            TxtPasswordRepeat.Enabled = false;
            BtnSignIn.Enabled = false;
            //
            _isBusy = true;
            VaultUnlockStatus creationStatus = VaultUnlockStatus.OperationFailed;
            bool declined = false;
            try
            {
                creationStatus = await Task.Run(() => CreateEmptyVault(password_1, false));
                if ((creationStatus == VaultUnlockStatus.RollbackDetected ||
                     creationStatus == VaultUnlockStatus.RevisionAnchorUnavailable) && !File.Exists(ts_data_xml_path))
                {
                    string warning = software_lang.TSReadLangs("SecurityMessages", VaultUnlockErrorKey(creationStatus)) +
                        "\n\n" + software_lang.TSReadLangs("SecurityMessages", "vault_fresh_creation_confirm");
                    if (TS_MessageBoxEngine.TS_MessageBox(this, 6, warning) == DialogResult.Yes)
                        creationStatus = await Task.Run(() => CreateEmptyVault(password_1, true));
                    else declined = true;
                }
            }
            catch (Exception ex) { creationStatus = ClassifyVaultException(ex); }
            finally { _isBusy = false; }
            if (creationStatus == VaultUnlockStatus.Success)
            {
                TxtPassword.Text = "";
                TxtPasswordRepeat.Text = "";
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("AstelSignIn", "as_password_set_success"));
                AstelMain astel = new AstelMain();
                TSClipboardSecurity.ClearOwnClipboardIfPresent();
                astel.Show();
                Hide();
            }
            else
            {
                TxtPassword.Text = "";
                TxtPasswordRepeat.Text = "";
                if (!declined)
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("SecurityMessages",
                        creationStatus == VaultUnlockStatus.OperationFailed ? "vault_create_failed" : VaultUnlockErrorKey(creationStatus)));
            }
            //
            Text = string.Format(software_lang.TSReadLangs("AstelSignIn", "as_title"), Application.ProductName);
            TxtPassword.Enabled = true;
            TxtPasswordRepeat.Enabled = true;
            BtnSignIn.Enabled = true;
        }
        // The initial vault and an explicitly accepted fresh start are both
        // create-only. A destination appearing concurrently must be preserved.
        private static VaultUnlockStatus CreateEmptyVault(string password, bool approvedFreshStart)
        {
            byte[] saltBytes = null, masterKey = null, verifier = null;
            try
            {
                string salt = GenerateSalt(32);
                saltBytes = Convert.FromBase64String(salt);
                (masterKey, verifier) = DeriveVaultKey(password, saltBytes, TSSecureModule.VaultIterations);
                var doc = new XDocument(new XElement("Datas"));
                var root = doc.Root;
                root.SetAttributeValue("V", TSSecureModule.VaultVersion);
                root.SetAttributeValue("AS", salt);
                root.SetAttributeValue("IT", TSSecureModule.VaultIterations.ToString());
                root.SetAttributeValue("KDF", TSSecureModule.VaultKDF);
                root.SetAttributeValue("PV", Convert.ToBase64String(verifier));
                root.SetAttributeValue("SV", TS_VersionEngine.TS_SoftwareVersion(1));
                if (approvedFreshStart)
                    TSXmlAtomicCreateFreshAfterMissingVault(doc, ts_data_xml_path, masterKey);
                else
                    TSXmlAtomicCreate(doc, ts_data_xml_path, masterKey);
                TS_AES_Encryption.SetKey(masterKey);
                return VaultUnlockStatus.Success;
            }
            catch (Exception ex) { return ClassifyVaultException(ex); }
            finally
            {
                if (saltBytes != null) Array.Clear(saltBytes, 0, saltBytes.Length);
                if (masterKey != null) Array.Clear(masterKey, 0, masterKey.Length);
                if (verifier != null) Array.Clear(verifier, 0, verifier.Length);
            }
        }

        // CHECK PASSWORD VISIBLE
        // ======================================================================================================
        private void CheckPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckPassword.Checked == true)
            {
                TxtPassword.UseSystemPasswordChar = false;
                TxtPasswordRepeat.UseSystemPasswordChar = false;
            }
            else if (CheckPassword.Checked == false)
            {
                TxtPassword.UseSystemPasswordChar = true;
                TxtPasswordRepeat.UseSystemPasswordChar = true;
            }
        }
        // EXIT
        // ======================================================================================================
        private void AstelSignIn_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isBusy) { e.Cancel = true; return; }
            if (TxtPassword != null)
                TxtPassword.Text = "";
            if (TxtPasswordRepeat != null)
                TxtPasswordRepeat.Text = "";
            TSClipboardSecurity.ClearOwnClipboardIfPresent();
            TS_AES_Encryption.ClearKey();
            Application.Exit();
        }
    }
}