// ======================================================================================================
// Astel - Password Management Software
// © Copyright 2024-2027, Eray Türkay.
// Publisher: Türkaysoft
// Project Type: Open Source
// License: MIT License
// Website: https://turkaysoft.com
// GitHub: https://github.com/turkaysoft/astel
// ======================================================================================================

// TS MODULES
using Astel.astel_modules;
using Astel.Properties;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using TSUpdaterIntegration;
using static Astel.TSModules;
using static Astel.TSSecureModule;
using FormsTimer = global::System.Windows.Forms.Timer;

namespace Astel
{
    public partial class AstelMain : Form
    {
        public AstelMain()
        {
            InitializeComponent();
            _activityFilter = new ActivityMessageFilter(this);
            ProtectCredentialTextBox(this, TxtService, () => lang_path);
            ProtectCredentialTextBox(this, TxtEmail, () => lang_path);
            ProtectCredentialTextBox(this, TxtPassword, () => lang_path);
            ProtectCredentialTextBox(this, TxtUrl, () => lang_path);
            ProtectCredentialTextBox(this, TxtNote, () => lang_path);
            // Never let the grid publish its unmarked default clipboard object.
            DataMainTable.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
            autoDataBackupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                _backupSuccessItem, _backupFailureItem, _backupExistingItem
            });
            // LANGUAGE SET MODES
            // ==================
            arabicToolStripMenuItem.Tag = "ar";
            chineseToolStripMenuItem.Tag = "zh";
            englishToolStripMenuItem.Tag = "en";
            dutchToolStripMenuItem.Tag = "nl";
            frenchToolStripMenuItem.Tag = "fr";
            germanToolStripMenuItem.Tag = "de";
            hindiToolStripMenuItem.Tag = "hi";
            italianToolStripMenuItem.Tag = "it";
            japaneseToolStripMenuItem.Tag = "ja";
            koreanToolStripMenuItem.Tag = "ko";
            polishToolStripMenuItem.Tag = "pl";
            portugueseToolStripMenuItem.Tag = "pt";
            russianToolStripMenuItem.Tag = "ru";
            slovenianToolStripMenuItem.Tag = "sl";
            spanishToolStripMenuItem.Tag = "es";
            turkishToolStripMenuItem.Tag = "tr";
            // LANGUAGE SET EVENTS
            // ==================
            arabicToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            chineseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            englishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            dutchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            frenchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            germanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            hindiToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            italianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            japaneseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            koreanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            polishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            portugueseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            russianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            slovenianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            spanishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            turkishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            // DYNAMIC THEME LISTENER
            // ==================
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
            //
            CmbService.MouseWheel += CmbService_MouseWheel;
            DataMainTable.SelectionChanged += DataMainTable_SelectionChanged;
            DataMainTable.CurrentCellChanged += DataMainTable_SelectionChanged;
            // IDLE AUTO-LOCK TIMER
            _idleTimer = new FormsTimer
            {
                Interval = 45000
            };
            _idleTimer.Tick += IdleTimer_Tick;
            components.Add(_idleTimer);
        }
        // GLOBAL VARIABLES
        // ======================================================================================================
        public static string lang, lang_path;
        public static int theme, themeSystem, startup_status, auto_backup_status, safety_warnings_status, password_mask_status;
        // TS PROTECTION ERROR MESSAGES
        // ======================================================================================================
        public static class TSProtectionErrorMessages
        {
            private static readonly TSGetLangs InitialLanguage = new TSGetLangs(lang_path);
            public static Dictionary<string, string> Messages = new Dictionary<string, string>(){
                { "AES_MasterKeyNotSet", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_master_key_not_set") },
                { "AES_KeyNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_key_null") },
                { "AES_KeyLengthInvalid", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_key_length_invalid") },
                { "AES_PlainTextNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_plain_text_null") },
                { "AES_Base64InputNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_base64_input_null") },
                { "AES_KeyDerivationFailed", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_key_derivation_failed") },
                { "AES_KeyDerivationFailedDecrypt", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_key_derivation_failed_decrypt") },
                { "AES_InvalidBase64", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_invalid_base64") },
                { "AES_InvalidCipherFormat", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_invalid_cipher_format") },
                { "AES_UnsupportedVersion", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_unsupported_version") },
                { "AES_InvalidCipherLength", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_invalid_cipher_length") },
                { "AES_HMACValidationFailed", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_hmac_validation_failed") },
                { "AES_InvalidUTF8", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_invalid_utf8") },
                { "AES_EncryptionFailed", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_encryption_failed") },
                { "AES_DecryptionFailed", InitialLanguage.TSReadLangs("TSProtection", "tsp_aes_decryption_failed") },
                { "HKDF_InputKeyNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_hkdf_input_key_null") },
                { "HKDF_OutputLengthInvalid", InitialLanguage.TSReadLangs("TSProtection", "tsp_hkdf_output_length_invalid") },
                { "HKDF_OutputLengthTooLarge", InitialLanguage.TSReadLangs("TSProtection", "tsp_hkdf_output_length_too_large") },
                { "DeriveSubKey_MasterKeyNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_derive_subkey_master_key_null") },
                { "DeriveSubKey_SaltNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_derive_subkey_salt_null") },
                { "DeriveSubKey_InfoEmpty", InitialLanguage.TSReadLangs("TSProtection", "tsp_derive_subkey_info_empty") },
                { "TempKey_Null", InitialLanguage.TSReadLangs("TSProtection", "tsp_temp_key_null") },
                { "PBKDF2_PasswordNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_pbkdf2_password_null") },
                { "PBKDF2_SaltNull", InitialLanguage.TSReadLangs("TSProtection", "tsp_pbkdf2_salt_null") },
                { "PBKDF2_IterationsInvalid", InitialLanguage.TSReadLangs("TSProtection", "tsp_pbkdf2_iterations_invalid") },
                { "PBKDF2_OutputBytesInvalid", InitialLanguage.TSReadLangs("TSProtection", "tsp_pbkdf2_output_bytes_invalid") },
                { "Salt_SizeInvalid", InitialLanguage.TSReadLangs("TSProtection", "tsp_salt_size_invalid") },
                { "UnknownError", InitialLanguage.TSReadLangs("SecurityMessages", "operation_failed") }
            };
        }
        // LOCAL VARIABLES
        // ======================================================================================================
        Task auto_backup;
        private CancellationTokenSource cts;
        private CancellationTokenSource _csvImportCts;
        private bool _csvLockRequested;
        private bool _csvCloseRequested;
        private bool suppressComboBoxEvent = false;
        private bool _isFirstKeyNavigation = true;
        // IDLE AUTO-LOCK
        // ======================================================================================================
        private static readonly Stopwatch _idleClock = Stopwatch.StartNew();
        private readonly FormsTimer _idleTimer;
        private bool _autoLocking = false;
        private bool _sessionClosing = false;
        private int _systemLockPending;
        private Task _lockBackupDrain;
        private bool IsLockPending => Volatile.Read(ref _systemLockPending) != 0;
        internal bool VaultLockPending => IsLockPending;
        private bool CanCloseSession => !_autoLocking && !_sessionClosing && !IsDisposed && !Disposing;
        private bool IsSessionActive => CanCloseSession && !IsLockPending;
        internal bool IsClipboardSessionActive => IsSessionActive;
        private readonly ActivityMessageFilter _activityFilter;
        private static void TouchActivity()
        {
            _idleClock.Restart();
        }
        private sealed class ActivityMessageFilter : IMessageFilter
        {
            private readonly AstelMain owner;
            public ActivityMessageFilter(AstelMain owner) { this.owner = owner; }
            public bool PreFilterMessage(ref Message m)
            {
                if ((m.Msg >= 0x0200 && m.Msg <= 0x020A) || (m.Msg >= 0x0100 && m.Msg <= 0x0108))
                {
                    TouchActivity();
                }
                if (m.Msg == 0x0100 && owner.DataMainTable.ContainsFocus &&
                    IsGridCopyKey((Keys)m.WParam.ToInt32() | Control.ModifierKeys))
                {
                    owner.CopySelectedGridText();
                    return true;
                }
                return false;
            }
        }
        // ORIGINAL VALUES FOR UPDATE CHANGE DETECTION
        // ======================================================================================================
        private string _originalService = "";
        private string _originalEmail = "";
        private string _originalPassword = "";
        private string _originalUrl = "";
        private string _originalNote = "";
        private int? _boundRecordId;
        private bool _rebindingData;
        private int _editorBindingRevision;
        // UI COLORS
        // ======================================================================================================
        static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer
        {
            public HeaderMenuColors() : base(new HeaderColors()) { }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale))
                {
                    anti_alias_pen.StartCap = LineCap.Round;
                    anti_alias_pen.EndCap = LineCap.Round;
                    anti_alias_pen.LineJoin = LineJoin.Round;
                    PointF p1 = new PointF(rect.Left + rect.Width * 0.18f, rect.Top + rect.Height * 0.52f);
                    PointF p2 = new PointF(rect.Left + rect.Width * 0.38f, rect.Top + rect.Height * 0.72f);
                    PointF p3 = new PointF(rect.Left + rect.Width * 0.78f, rect.Top + rect.Height * 0.28f);
                    g.DrawLines(anti_alias_pen, new[] { p1, p2, p3 });
                }
            }
        }
        private class HeaderColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => header_colors[0];
            public override Color MenuStripGradientEnd => header_colors[0];
            public override Color MenuItemSelected => header_colors[0];
            public override Color ToolStripDropDownBackground => header_colors[0];
            public override Color ImageMarginGradientBegin => header_colors[0];
            public override Color ImageMarginGradientEnd => header_colors[0];
            public override Color ImageMarginGradientMiddle => header_colors[0];
            public override Color MenuItemSelectedGradientBegin => header_colors[0];
            public override Color MenuItemSelectedGradientEnd => header_colors[0];
            public override Color MenuItemPressedGradientBegin => header_colors[0];
            public override Color MenuItemPressedGradientMiddle => header_colors[0];
            public override Color MenuItemPressedGradientEnd => header_colors[0];
            public override Color MenuItemBorder => header_colors[0];
            public override Color CheckBackground => header_colors[0];
            public override Color ButtonSelectedBorder => header_colors[0];
            public override Color CheckSelectedBackground => header_colors[0];
            public override Color CheckPressedBackground => header_colors[0];
            public override Color MenuBorder => header_colors[0];
            public override Color SeparatorLight => header_colors[1];
            public override Color SeparatorDark => header_colors[1];
        }
        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void RunSoftwareEngine()
        {
            try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
            // DOUBLE BUFFER TABLE
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, DataMainTable, new object[] { true });
            // TEMPORARY COLUMN
            TSDpiHelper.ScaleDataGridView(DataMainTable, null, 32);
            for (int i = 1; i <= 7; i++) { DataMainTable.Columns.Add("x" + i, "x" + i); }
            //
            foreach (DataGridViewColumn DataTable in DataMainTable.Columns)
            {
                DataTable.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            // DPI SET
            BtnCopyEmail.Height = TxtEmail.Height + 2;
            BtnCopyPassword.Height = TxtPassword.Height + 2;
            BtnCopyUrl.Height = TxtUrl.Height + 2;
            BtnRndPssGen.Height = TxtPassword.Height + 2;
            BtnOpenUrl.Height = TxtUrl.Height + 2;
            // THEME - LANG - STARTUP - BACKUP - SAFETY WARNINGS - PASSWORD MASK MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
            //
            string lang_mode = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
            var languageFiles = new Dictionary<string, (object langResource, ToolStripMenuItem menuItem, bool fileExists)>{
                { "ar", (ts_lang_ar, arabicToolStripMenuItem, File.Exists(ts_lang_ar)) },
                { "zh", (ts_lang_zh, chineseToolStripMenuItem, File.Exists(ts_lang_zh)) },
                { "en", (ts_lang_en, englishToolStripMenuItem, File.Exists(ts_lang_en)) },
                { "nl", (ts_lang_nl, dutchToolStripMenuItem, File.Exists(ts_lang_nl)) },
                { "fr", (ts_lang_fr, frenchToolStripMenuItem, File.Exists(ts_lang_fr)) },
                { "de", (ts_lang_de, germanToolStripMenuItem, File.Exists(ts_lang_de)) },
                { "hi", (ts_lang_hi, hindiToolStripMenuItem, File.Exists(ts_lang_hi)) },
                { "it", (ts_lang_it, italianToolStripMenuItem, File.Exists(ts_lang_it)) },
                { "ja", (ts_lang_ja, japaneseToolStripMenuItem, File.Exists(ts_lang_ja)) },
                { "ko", (ts_lang_ko, koreanToolStripMenuItem, File.Exists(ts_lang_ko)) },
                { "pl", (ts_lang_pl, polishToolStripMenuItem, File.Exists(ts_lang_pl)) },
                { "pt", (ts_lang_pt, portugueseToolStripMenuItem, File.Exists(ts_lang_pt)) },
                { "ru", (ts_lang_ru, russianToolStripMenuItem, File.Exists(ts_lang_ru)) },
                { "sl", (ts_lang_sl, slovenianToolStripMenuItem, File.Exists(ts_lang_sl)) },
                { "es", (ts_lang_es, spanishToolStripMenuItem, File.Exists(ts_lang_es)) },
                { "tr", (ts_lang_tr, turkishToolStripMenuItem, File.Exists(ts_lang_tr)) },
            };
            foreach (var langLoader in languageFiles) { langLoader.Value.menuItem.Enabled = langLoader.Value.fileExists; }
            var (langResource, selectedMenuItem, _) = languageFiles.ContainsKey(lang_mode) ? languageFiles[lang_mode] : languageFiles["en"];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int str_status) && (str_status == 0 || str_status == 1) ? str_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
            //
            string abackup_mode = software_read_settings.TSReadSettings(ts_settings_container, "AutoBackupStatus");
            auto_backup_status = int.TryParse(abackup_mode, out int abackup_status) && (abackup_status == 0 || abackup_status == 1) ? abackup_status : 0;
            autoDataBackupOnToolStripMenuItem.Checked = auto_backup_status == 1;
            autoDataBackupOffToolStripMenuItem.Checked = auto_backup_status == 0;
            //
            string safety_mode = software_read_settings.TSReadSettings(ts_settings_container, "SafetyWarnings");
            safety_warnings_status = int.TryParse(safety_mode, out int safetywar_status) && (safetywar_status == 0 || safetywar_status == 1) ? safetywar_status : 0;
            safetyWarningsOnToolStripMenuItem.Checked = safety_warnings_status == 1;
            safetyWarningsOffToolStripMenuItem.Checked = safety_warnings_status == 0;
            //
            string password_mask_mode = software_read_settings.TSReadSettings(ts_settings_container, "PasswordMask");
            password_mask_status = int.TryParse(password_mask_mode, out int pass_mask_status) && (pass_mask_status == 0 || pass_mask_status == 1) ? pass_mask_status : 1;
            PMaskActiveToolStripMenuItem.Checked = password_mask_status == 1;
            PMaskDisabledToolStripMenuItem.Checked = password_mask_status == 0;
        }
        // MAIN TOOLTIP SETTINGS
        // ======================================================================================================
        private void MainToolTip_Draw(object sender, DrawToolTipEventArgs e) { e.DrawBackground(); e.DrawBorder(); e.DrawText(); }
        // DPI SCALING
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            TSDpiHelper.ScaleDataGridView(DataMainTable, new[] { 40, 110, 160, 140, 150, 130, 130 }, 32);
            TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
            try
            {
                BtnCopyEmail.Height = TxtEmail.Height + 2;
                BtnCopyPassword.Height = TxtPassword.Height + 2;
                BtnCopyUrl.Height = TxtUrl.Height + 2;
                BtnRndPssGen.Height = TxtPassword.Height + 2;
                BtnOpenUrl.Height = TxtUrl.Height + 2;
            }
            catch { }
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld)
                    Theme_engine(theme);
                this.ResumeLayout(true);
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        // LOAD
        // ======================================================================================================
        private void Astel_Load(object sender, EventArgs e)
        {
            // Subscribe only for the active authenticated session, before loading its data.
            try { SystemEvents.SessionSwitch += SystemEvents_SessionSwitch; } catch (Exception ex) { Debug.WriteLine(ex); }
            try { SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged; } catch (Exception ex) { Debug.WriteLine(ex); }
            // PREFETCH LOAD
            ServiceListAdd();
            RunSoftwareEngine();
            //
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + software_lang.TSReadLangs("AstelHome", "ah_load");
            HeaderMenu.Cursor = Cursors.Hand;
            // TEMPORARY COLUMN CLEAR
            DataMainTable.Columns.Clear();
            // LOAD MODULE
            try { AstelLoadXMLData(); }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, LocalizedOperationError(ex, software_lang));
                _autoLocking = true;
                BeginInvoke(new Action(Close));
                return;
            }
            DGVColumnFormatter();
            DataMainTable.ClearSelection();
            //
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            //
            ApplyDpiScaling();
            // EVENT: KEY NAVIGATION FOR TABLE
            DataMainTable.KeyDown += DataMainTable_KeyDown;
            // PASSWORD MASK FORMATTING
            DataMainTable.CellFormatting += DataMainTable_CellFormatting;
            // ENABLE FORM-LEVEL KEY PREVIEW FOR ARROW NAVIGATION
            this.KeyPreview = true;
            this.KeyDown += AstelMain_KeyDown;
            // IDLE ACTIVITY TRACKING (app-wide message filter)
            TouchActivity();
            Application.AddMessageFilter(_activityFilter);
            _idleTimer.Start();
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
            //
            if (IsSessionActive && auto_backup_status == 1 && (auto_backup == null || auto_backup.IsCompleted))
            {
                cts = new CancellationTokenSource();
                auto_backup = StartAutoBackup(cts.Token);
            }
        }
        // SERVICE LIST ADD
        // ======================================================================================================
        private void ServiceListAdd()
        {
            string[] globalServices = new string[]{
                "-",
                // Social / Communication
                "Facebook", "Instagram", "X (Twitter)", "LinkedIn", "TikTok",
                "Snapchat", "Reddit", "Discord", "Telegram", "WhatsApp", "Signal", "Threads",
                // Entertainment / Media
                "Netflix", "Spotify", "Disney+", "Max", "Apple TV+",
                // Gaming
                "Steam", "Epic Games", "PlayStation Network", "Xbox", "Roblox", "Riot Games",
                // Shopping / Finance
                "Amazon", "eBay", "Shopify", "AliExpress", "Temu",
                "PayPal", "Wise", "Revolut", "Binance", "Coinbase",
                // AI / Productivity
                "ChatGPT", "Claude", "DeepSeek", "DeepL",
                "Google", "Microsoft", "Apple",
                "Notion", "Canva",
                // Developer
                "GitHub", "GitLab", "Stack Overflow", "Docker",
                // Travel
                "Uber", "Airbnb", "Booking.com"
            };
            string[] turkeyServices = new string[]{
                // Turkey - E-Commerce / Delivery
                "Trendyol", "Hepsiburada", "Sahibinden",
                "Yemeksepeti", "Getir",
                // Turkey - Transportation / Travel
                "Obilet", "THY", "Pegasus", "Enuygun",
                // Turkey - Finance / Banks
                "Ziraat Bankası", "İş Bankası", "Garanti BBVA", "Yapı Kredi",
                "Akbank", "DenizBank", "Halkbank", "VakıfBank",
                "Papara", "Enpara", "Midas",
                // Turkey - Government / Education
                "E-Devlet", "E-Nabız", "MHRS", "ÖSYM",
                // Turkey - Operators / Local
                "Turkcell", "Vodafone", "Türk Telekom", "Türknet"
            };
            var services_main = new List<string>(globalServices);
            var get_region = new RegionInfo(CultureInfo.CurrentCulture.LCID);
            if (get_region.TwoLetterISORegionName == "TR")
            {
                services_main.AddRange(turkeyServices);
            }
            string[] content_services = services_main.ToArray();
            Array.Sort(content_services, StringComparer.CurrentCultureIgnoreCase);
            CmbService.Items.Clear();
            CmbService.Items.AddRange(content_services);
            CmbService.SelectedIndex = 0;
        }
        // Preserve exception types and technical details for diagnostics, while
        // resolving only explicit, application-owned message keys in the UI.
        private static InvalidDataException CreateDataError(string key, string technicalMessage, params object[] args)
        {
            var error = new InvalidDataException(technicalMessage);
            error.Data["AstelSecurityLanguageKey"] = key;
            error.Data["AstelSecurityLanguageArgs"] = args;
            return error;
        }

        private static string LocalizedOperationError(Exception error, TSGetLangs software_lang)
        {
            string key = error.Data["AstelSecurityLanguageKey"] as string;
            object[] args = error.Data["AstelSecurityLanguageArgs"] as object[];
            if (!string.IsNullOrEmpty(key))
            {
                string value = software_lang.TSReadLangs("SecurityMessages", key);
                try { return string.Format(value, args ?? new object[0]); }
                catch (FormatException) { }
            }
            // Do not expose raw exception content, paths, or imported values.
            if (error is UnauthorizedAccessException || error is SecurityException)
                key = "access_denied";
            else if (error is FileNotFoundException || error is DirectoryNotFoundException)
                key = "file_unavailable";
            else if (error is XmlException || error is InvalidDataException)
                key = "invalid_data";
            else if (error is CryptographicException)
                key = "vault_cryptography_failed";
            else if (error is DecoderFallbackException || error is EncoderFallbackException)
                key = "invalid_text_encoding";
            else if (error is IOException)
                key = "file_operation_failed";
            else
                key = "operation_failed";
            return software_lang.TSReadLangs("SecurityMessages", key);
        }

        private bool HandleActiveRevisionError(Exception error, TSGetLangs language)
        {
            VaultUnlockStatus status = ClassifyVaultException(error);
            if (status != VaultUnlockStatus.RollbackDetected && status != VaultUnlockStatus.RevisionAnchorUnavailable)
                return false;
            if (IsSessionActive)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("SecurityMessages", VaultUnlockErrorKey(status)));
                // Do not continue operating on a revision the local protected
                // record does not trust. Login can offer explicit recovery.
                AutoLock();
            }
            return true;
        }

        // A vault is authenticated before any trusted read or edit.
        private static XDocument LoadVerifiedVault(string path)
        {
            XDocument doc = LoadVaultDocument(path);
            if (!VerifyVault(doc))
                throw CreateDataError("vault_authentication_failed", "The vault failed authentication.");
            // This helper is only used for authenticated active-vault reads.
            EnsureActiveVaultRevision(doc);
            return doc;
        }

        // Only application-created backup names participate in automatic retention.
        private static IEnumerable<FileInfo> GetOwnedBackupFiles()
        {
            if (!Directory.Exists(ts_data_backup_folder)) return Enumerable.Empty<FileInfo>();
            string prefix = Path.GetFileNameWithoutExtension(ts_data_xml_path) + "_";
            return new DirectoryInfo(ts_data_backup_folder).GetFiles("*" + ts_data_backup_extension_astel)
                .Where(file =>
                {
                    string name = Path.GetFileNameWithoutExtension(file.Name);
                    return name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                           Guid.TryParseExact(name.Substring(prefix.Length), "N", out _);
                });
        }

        // Required before destructive imports. A failed backup aborts the operation.
        private static void CreateDefensiveBackup(XDocument current)
        {
            Directory.CreateDirectory(ts_data_backup_folder);
            string backupFile = Path.Combine(ts_data_backup_folder,
                Path.GetFileNameWithoutExtension(ts_data_xml_path) + "_" + Guid.NewGuid().ToString("N") + ts_data_backup_extension_astel);
            TSXmlAtomicCreate(current, backupFile);
        }

        // LOADS THE XML DATA AND PASSES IT TO THE DATATABLE
        // ======================================================================================================
        private string _displayedVaultTag;
        private static readonly string[] DisplayFields = { "Service", "Email", "Password", "Url", "Note", "PassChangeDate" };

        private void AstelLoadXMLData()
        {
            var doc = LoadVerifiedVault(ts_data_xml_path);
            // Decrypt and validate every field before a metadata-only write.
            DataTable table = BuildVaultDataTable(doc, CancellationToken.None);
            try
            {
                string version = TS_VersionEngine.TS_SoftwareVersion(1);
                if (doc.Root.Attribute("SV")?.Value != version)
                {
                    doc.Root.SetAttributeValue("SV", version);
                    TSXmlAtomicSave(doc, ts_data_xml_path);
                }
                BindPreparedVault(doc, table);
            }
            catch
            {
                if (!ReferenceEquals(DataMainTable.DataSource, table))
                {
                    table.Clear();
                    table.Dispose();
                }
                throw;
            }
        }

        // Only callers with an authenticated disk snapshot or successful atomic commit may bind it.
        private static object[] ReadDisplayRow(XElement element)
        {
            var values = new object[DisplayFields.Length + 1];
            values[0] = (int)element.Element("ID");
            for (int i = 0; i < DisplayFields.Length; i++)
                values[i + 1] = TS_AES_Encryption.TS_AES_Decrypt(element.Element(DisplayFields[i]).Value);
            return values;
        }

        private static DataTable BuildVaultDataTable(XDocument doc, CancellationToken token)
        {
            var table = new DataTable("Datas");
            table.Columns.Add("ID", typeof(int));
            foreach (string field in DisplayFields)
                table.Columns.Add(field, typeof(string));
            try
            {
                token.ThrowIfCancellationRequested();
                table.BeginLoadData();
                try
                {
                    foreach (XElement element in doc.Root.Elements("Data"))
                    {
                        token.ThrowIfCancellationRequested();
                        table.Rows.Add(ReadDisplayRow(element));
                    }
                }
                finally { table.EndLoadData(); }
                table.AcceptChanges();
                return table;
            }
            catch
            {
                table.Clear();
                table.Dispose();
                throw;
            }
        }

        private void BindVerifiedVault(XDocument doc)
        {
            BindPreparedVault(doc, BuildVaultDataTable(doc, CancellationToken.None));
        }

        private void BindPreparedVault(XDocument doc, DataTable table)
        {
            _displayedVaultTag = null;
            _rebindingData = true;
            var previous = DataMainTable.DataSource as DataTable;
            try
            {
                DataMainTable.DataSource = table;
                ClearRecordSelection();
                _displayedVaultTag = doc.Root.Attribute("MAC")?.Value;
                if (previous != null && !ReferenceEquals(previous, table))
                {
                    previous.Clear();
                    previous.Dispose();
                }
            }
            finally { _rebindingData = false; }
        }

        private void ClearRecordSelection()
        {
            DataMainTable.ClearSelection();
            DataMainTable.CurrentCell = null;
            NodeClearInput();
            _isFirstKeyNavigation = true;
        }

        // The tag only identifies the displayed revision AFTER fresh full authentication.
        // Do not use displayed plaintext to make decisions for another disk snapshot.
        private bool IsDisplayedVault(XDocument doc, DataTable table)
        {
            if (table == null || !ReferenceEquals(DataMainTable.DataSource, table) ||
                string.IsNullOrEmpty(_displayedVaultTag) ||
                !StringComparer.Ordinal.Equals(_displayedVaultTag, doc.Root.Attribute("MAC")?.Value))
                return false;
            int index = 0;
            foreach (XElement element in doc.Root.Elements("Data"))
            {
                if (index >= table.Rows.Count || (int)table.Rows[index]["ID"] != (int)element.Element("ID"))
                    return false;
                index++;
            }
            return index == table.Rows.Count;
        }

        private bool TryGetDisplayedVault(XDocument doc, TSGetLangs language, out DataTable table)
        {
            table = DataMainTable.DataSource as DataTable;
            if (IsDisplayedVault(doc, table)) return true;
            BindVerifiedVault(doc);
            TS_MessageBoxEngine.TS_MessageBox(this, 2, language.TSReadLangs("SecurityMessages", "vault_snapshot_changed"));
            table = null;
            return false;
        }

        // Apply only the committed row; delete preserves existing XML renumbering rules.
        private void ApplyCommittedRowChange(XDocument doc, DataTable table, int? deletedId, XElement changedRow)
        {
            _displayedVaultTag = null;
            _rebindingData = true;
            try
            {
                if (deletedId.HasValue)
                {
                    DataRow row = table.Rows.Cast<DataRow>().First(r => (int)r["ID"] == deletedId.Value);
                    table.Rows.Remove(row);
                    int index = 0;
                    foreach (XElement element in doc.Root.Elements("Data"))
                    {
                        int id = (int)element.Element("ID");
                        if ((int)table.Rows[index]["ID"] != id)
                            table.Rows[index]["ID"] = id;
                        index++;
                    }
                }
                else
                {
                    object[] values = ReadDisplayRow(changedRow);
                    int id = (int)values[0];
                    DataRow row = table.Rows.Cast<DataRow>().FirstOrDefault(r => (int)r["ID"] == id);
                    if (row == null) table.Rows.Add(values);
                    else row.ItemArray = values;
                }
                table.AcceptChanges();
                ClearRecordSelection();
                _displayedVaultTag = doc.Root.Attribute("MAC")?.Value;
            }
            catch
            {
                // The data is already committed. Rebuild from that snapshot if UI binding failed.
                BindVerifiedVault(doc);
            }
            finally { _rebindingData = false; }
        }
        private void DataMainTable_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.Value != null && e.Value is string pwd && pwd != "")
            {
                if (password_mask_status == 1)
                {
                    e.Value = MaskPasswordForDisplay(pwd);
                    e.FormattingApplied = true;
                }
            }
        }
        // SECURE ID GENERATOR & REORDER ID
        // ======================================================================================================
        private static int TSGenerateNewID(XDocument confirmedDocument)
        {
            return checked(confirmedDocument.Root.Elements("Data")
                .Select(row => (int)row.Element("ID")).DefaultIfEmpty(0).Max() + 1);
        }
        private void TSReorderID(XDocument xDoc)
        {
            var root = xDoc.Element("Datas");
            var allDataElements = root.Elements("Data").ToList();
            int counter = 1;
            foreach (var element in allDataElements)
            {
                element.SetElementValue("ID", counter++);
            }
        }
        // ADD DATA
        // ======================================================================================================
        private void AddBtn_Click(object sender, EventArgs e)
        {
            ProgressData(false);
            DataMainTable.Focus();
        }
        // UPDATE DATA
        // ======================================================================================================
        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            ProgressData(true);
            DataMainTable.Focus();
        }
        // VALIDATE AND PROGRESS FUNCTIONS
        // ======================================================================================================
        private bool ValidateInputs(bool isUpdate, out string in_service, out string in_email, out string in_password, out string in_url, out string in_note, out string errorMsg)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            in_service = TxtService.Text;
            in_email = TxtEmail.Text;
            in_password = TxtPassword.Text;
            in_url = TxtUrl.Text;
            in_note = TxtNote.Text;
            errorMsg = "";
            if (isUpdate && !TryGetBoundRecordId(out _))
            {
                errorMsg = software_lang.TSReadLangs("AstelHome", "ah_update_select_info");
                return false;
            }
            bool emailUnchanged = isUpdate && StringComparer.Ordinal.Equals(in_email, _originalEmail);
            bool passwordUnchanged = isUpdate && StringComparer.Ordinal.Equals(in_password, _originalPassword);
            if (isUpdate)
            {
                // For unedited fields use the exact displayed snapshot value, not a textbox's rendering.
                DataGridViewRow row = DataMainTable.SelectedRows[0];
                if (StringComparer.Ordinal.Equals(in_service, _originalService)) in_service = (string)row.Cells["Service"].Value;
                if (emailUnchanged) in_email = (string)row.Cells["Email"].Value;
                if (passwordUnchanged) in_password = (string)row.Cells["Password"].Value;
                if (StringComparer.Ordinal.Equals(in_url, _originalUrl)) in_url = (string)row.Cells["Url"].Value;
                if (StringComparer.Ordinal.Equals(in_note, _originalNote)) in_note = (string)row.Cells["Note"].Value;
            }
            // Existing imported blank usernames/passwords and weak passwords may remain unchanged;
            // a new entry or an intentionally changed credential still follows normal validation.
            if (string.IsNullOrEmpty(in_email) && !emailUnchanged)
            {
                errorMsg = string.Format(software_lang.TSReadLangs("AstelHome", "ah_add_email_info"), "\n");
                return false;
            }
            if (string.IsNullOrEmpty(in_password) && !passwordUnchanged)
            {
                errorMsg = software_lang.TSReadLangs("AstelHome", "ah_add_password_info");
                return false;
            }
            if (safety_warnings_status == 1 && !passwordUnchanged)
            {
                var (isStrongPassword, passwordDetails) = CheckPasswordStrength(in_password);
                if (!isStrongPassword)
                {
                    string passWeaks = string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_weak"), "\n\n", "\n\n");
                    foreach (var passwordDetail in passwordDetails)
                    {
                        if (!passwordDetail.Value)
                        {
                            passWeaks += "- " + passwordDetail.Key + "\n";
                        }
                    }
                    errorMsg = string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_weak_last"), passWeaks + "\n", "\n\n");
                    return false;
                }
            }
            return true;
        }
        // STRONG PASSWORD CHECK SYSTEM
        // ======================================================================================================
        static (bool isStrongPassword, Dictionary<string, bool> passwordDetails) CheckPasswordStrength(string password)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            var checksPasswordRequire = new Dictionary<string, bool>{
                { string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_req_1"), 8), password.Length >= 8 },
                { string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_req_2"), 1), Regex.IsMatch(password, "[A-Z]") },
                { string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_req_3"), 1), Regex.IsMatch(password, "[a-z]") },
                { string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_req_4"), 1), Regex.IsMatch(password, "[0-9]") },
                { string.Format(software_lang.TSReadLangs("SafetyWarningsPassword", "swp_pass_req_5"), 1), Regex.IsMatch(password, "[!@#$%^&*()\\-_=+?]") }
            };
            bool strongPassword = true;
            foreach (var checkPasswordReq in checksPasswordRequire.Values)
            {
                if (!checkPasswordReq)
                {
                    strongPassword = false;
                    break;
                }
            }
            return (strongPassword, checksPasswordRequire);
        }
        private void ProgressData(bool isUpdate)
        {
            if (!IsSessionActive) return;
            if (_csvImportCts != null) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                int selectedId = 0;
                if (isUpdate && !TryGetBoundRecordId(out selectedId))
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelHome", "ah_update_select_info"));
                    return;
                }
                if (!ValidateInputs(isUpdate, out var in_service, out var in_email, out var in_password, out var in_url, out var in_note, out var errorMsg))
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, errorMsg);
                    return;
                }
                int bindingRevision = _editorBindingRevision;
                // UPDATE CHANGE CHECK
                // =====================================================================
                if (isUpdate)
                {
                    string currentService = TxtService.Text;
                    string currentEmail = TxtEmail.Text;
                    string currentPassword = TxtPassword.Text;
                    string currentUrl = TxtUrl.Text;
                    string currentNote = TxtNote.Text;
                    if (currentService == _originalService && currentEmail == _originalEmail && currentPassword == _originalPassword && currentUrl == _originalUrl && currentNote == _originalNote)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("AstelHome", "ah_update_no_changes"));
                        return;
                    }
                    var confirm = TS_MessageBoxEngine.TS_MessageBox(this, 4, string.Format(software_lang.TSReadLangs("AstelHome", "ah_update_question_info"), DataMainTable.SelectedRows[0].Cells["Service"].Value?.ToString() ?? ""));
                    if (confirm != DialogResult.Yes || !IsSessionActive)
                    {
                        return;
                    }
                    if (_editorBindingRevision != bindingRevision || !TryGetBoundRecordId(out int currentId) || currentId != selectedId)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelHome", "ah_update_select_info"));
                        return;
                    }
                }
                if (!IsSessionActive) return;
                var ts_xDoc = LoadVerifiedVault(ts_data_xml_path);
                var ts_xml_root = ts_xDoc.Element("Datas");
                if (!TryGetDisplayedVault(ts_xDoc, software_lang, out DataTable displayed)) return;
                // DUPLICATE CHECK
                // =====================================================================
                var match = ClassifyDisplayedCredential(displayed, isUpdate ? (int?)selectedId : null, in_service, in_email, in_url, in_password, in_note);
                if (match == CredentialMatch.Duplicate)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("AstelHome", "ah_duplicate_entry"), in_service, in_email));
                    return;
                }
                if (match == CredentialMatch.Conflict)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, CredentialConflictMessage());
                    return;
                }
                // UPDATE
                // =====================================================================
                XElement changedRow;
                if (isUpdate)
                {
                    var elementToUpdate = ts_xml_root.Elements("Data").FirstOrDefault(x => (int)x.Element("ID") == selectedId)
                        ?? throw CreateDataError("vault_record_missing", "The selected record no longer exists.");
                    changedRow = elementToUpdate;
                    DataRow previous = displayed.Rows.Cast<DataRow>().First(r => (int)r["ID"] == selectedId);
                    var inputs = new[] { in_service, in_email, in_password, in_url, in_note };
                    bool passwordChanged = !StringComparer.Ordinal.Equals((string)previous["Password"], in_password);
                    for (int i = 0; i < inputs.Length; i++)
                    {
                        string field = DisplayFields[i];
                        if (!StringComparer.Ordinal.Equals((string)previous[field], inputs[i]))
                            elementToUpdate.SetElementValue(field, TS_AES_Encryption.TS_AES_Encrypt(inputs[i]));
                    }
                    if (passwordChanged)
                        elementToUpdate.SetElementValue("PassChangeDate", TS_AES_Encryption.TS_AES_Encrypt(DateTime.Now.ToString("dd.MM.yyyy - HH:mm")));
                }
                else
                {
                    // ADD
                    // =================================================================
                    changedRow = new XElement("Data",
                            new XElement("ID", TSGenerateNewID(ts_xDoc)),
                            new XElement("Service", TS_AES_Encryption.TS_AES_Encrypt(in_service)),
                            new XElement("Email", TS_AES_Encryption.TS_AES_Encrypt(in_email)),
                            new XElement("Password", TS_AES_Encryption.TS_AES_Encrypt(in_password)),
                            new XElement("Url", TS_AES_Encryption.TS_AES_Encrypt(in_url)),
                            new XElement("Note", TS_AES_Encryption.TS_AES_Encrypt(in_note)),
                            new XElement("PassChangeDate", TS_AES_Encryption.TS_AES_Encrypt(DateTime.Now.ToString("dd.MM.yyyy - HH:mm"))));
                    ts_xml_root.Add(changedRow);
                }
                // SAVE
                // =====================================================================
                TSXmlAtomicSave(ts_xDoc, ts_data_xml_path);
                ApplyCommittedRowChange(ts_xDoc, displayed, null, changedRow);
                DataMainTable.Focus();
                DataMainTable.ClearSelection();
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("AstelHome", isUpdate ? "ah_update_success" : "ah_add_success"));
            }
            catch (Exception ex)
            {
                if (!HandleActiveRevisionError(ex, software_lang))
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("AstelHome", isUpdate ? "ah_update_failed" : "ah_add_failed"), "\n"));
            }
        }
        // DELETE DATA
        // ======================================================================================================
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive) return;
            if (_csvImportCts != null) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                if (!TryGetSelectedRecordId(out int selectedId))
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AstelHome", "ah_delete_info"));
                    return;
                }
                //
                int bindingRevision = _editorBindingRevision;
                string selectedService = DataMainTable.SelectedRows[0].Cells["Service"].Value?.ToString() ?? "";
                string deleteMsg = string.Format(software_lang.TSReadLangs("AstelHome", "ah_delete_question_info"), selectedService);
                DialogResult checkDeleteQuery = TS_MessageBoxEngine.TS_MessageBox(this, 4, deleteMsg);
                if (checkDeleteQuery == DialogResult.Yes && IsSessionActive && _editorBindingRevision == bindingRevision &&
                    TryGetSelectedRecordId(out int currentId) && currentId == selectedId)
                {
                    var ts_xDoc = LoadVerifiedVault(ts_data_xml_path);
                    var ts_xml_root = ts_xDoc.Element("Datas");
                    if (!TryGetDisplayedVault(ts_xDoc, software_lang, out DataTable displayed)) return;
                    //
                    var elementToDelete = ts_xml_root.Elements("Data").FirstOrDefault(x => (int)x.Element("ID") == selectedId)
                        ?? throw CreateDataError("vault_record_missing", "The selected record no longer exists.");
                    elementToDelete.Remove();
                    //
                    TSReorderID(ts_xDoc);
                    TSXmlAtomicSave(ts_xDoc, ts_data_xml_path);
                    ApplyCommittedRowChange(ts_xDoc, displayed, selectedId, null);
                    //
                    DataMainTable.ClearSelection();
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("AstelHome", "ah_delete_success"));
                }
            }
            catch (Exception ex)
            {
                if (!HandleActiveRevisionError(ex, software_lang))
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("AstelHome", "ah_delete_failed"), "\n"));
            }
            finally
            {
                if (IsSessionActive)
                {
                    DataMainTable.Focus();
                    DataMainTable.ClearSelection();
                }
            }
        }
        // CLEAR INPUT (Memory Safe)
        // ======================================================================================================
        private void NodeClearInput()
        {
            _boundRecordId = null;
            unchecked { _editorBindingRevision++; }
            _originalService = "";
            _originalEmail = "";
            _originalPassword = "";
            _originalUrl = "";
            _originalNote = "";
            ClearSecureTextBox(TxtService);
            ClearSecureTextBox(TxtPassword);
            ClearSecureTextBox(TxtEmail);
            ClearSecureTextBox(TxtUrl);
            ClearSecureTextBox(TxtNote);
        }
        private static void ClearSecureTextBox(TextBox tb)
        {
            if (tb == null || string.IsNullOrEmpty(tb.Text)) return;
            tb.Text = string.Empty;
        }
        // CLEAR SELECTION WITH ESCAPE KEY
        // ======================================================================================================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (DataMainTable.ContainsFocus && IsGridCopyKey(keyData))
            {
                CopySelectedGridText();
                return true;
            }
            if (keyData == Keys.Escape)
            {
                DataMainTable.ClearSelection();
                DataMainTable.CurrentCell = null;
                NodeClearInput();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        // COPY DATA (Windows clipboard history/cloud exclusion + ownership-safe expiry)
        // ======================================================================================================
        internal static void ProtectCredentialTextBox(Form owner, TextBoxBase box, Func<string> languagePath)
        {
            TSGetLangs language = null;
            string currentPath = null;
            string Localize(string key)
            {
                string path = languagePath();
                if (language == null || !StringComparer.Ordinal.Equals(path, currentPath))
                {
                    currentPath = path;
                    language = new TSGetLangs(path);
                }
                return language.TSReadLangs("SecurityMessages", key);
            }
            TSClipboardSecurity.ProtectTextBox(box,
                () => ShowClipboardCopyFailure(owner, languagePath()), Localize,
                () => CanCopyFromForm(owner));
        }

        private static bool CanCopyFromForm(Form owner)
        {
            if (owner == null || owner.IsDisposed || owner.Disposing || !owner.Enabled) return false;
            if (owner is AstelMain main && !main.IsClipboardSessionActive) return false;
            if (owner.Owner is AstelMain parent && parent.VaultLockPending) return false;
            return true;
        }

        internal static void ShowClipboardCopyFailure(Form owner, string languagePath)
        {
            if (!CanCopyFromForm(owner)) return;
            var language = new TSGetLangs(languagePath);
            TS_MessageBoxEngine.TS_MessageBox(owner, 3, language.TSReadLangs("SecurityMessages", "clipboard_copy_failed"));
        }

        private static bool IsGridCopyKey(Keys keys)
        {
            return keys == (Keys.Control | Keys.C) || keys == (Keys.Control | Keys.Insert);
        }

        private static string QuoteGridClipboardField(string value)
        {
            if (value.IndexOfAny(new[] { '\t', '\r', '\n', '"' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private static string MaskPasswordForDisplay(string value)
        {
            return new string('●', Math.Min(value.Length, 20));
        }

        private static string GetGridClipboardValue(DataGridViewRow row, DataGridViewColumn column)
        {
            // Fail closed even if CellFormatting is not yet attached or is skipped by WinForms.
            if (password_mask_status == 1 && StringComparer.OrdinalIgnoreCase.Equals(column.Name, "Password"))
                return MaskPasswordForDisplay(Convert.ToString(row.Cells[column.Index].Value, CultureInfo.CurrentCulture) ?? string.Empty);
            return Convert.ToString(row.Cells[column.Index].FormattedValue, CultureInfo.CurrentCulture) ?? string.Empty;
        }

        private static string BuildGridCopyText(DataGridView grid)
        {
            if (grid.SelectedRows.Count != 1) return string.Empty;
            DataGridViewRow row = grid.SelectedRows[0];
            // Use the rendered values, not the underlying unmasked password cell value.
            return string.Join("\t", grid.Columns.Cast<DataGridViewColumn>()
                .Where(column => column.Visible).OrderBy(column => column.DisplayIndex)
                .Select(column => QuoteGridClipboardField(GetGridClipboardValue(row, column))));
        }

        private void CopySelectedGridText()
        {
            if (!IsSessionActive) return;
            string text = BuildGridCopyText(DataMainTable);
            if (string.IsNullOrEmpty(text)) return;
            try { TSClipboardSecurity.CopyText(text); }
            catch (Exception) { ShowClipboardCopyFailure(this, lang_path); }
        }

        private void CopyCredentialText(string text, string successKey)
        {
            if (!IsSessionActive || string.IsNullOrEmpty(text)) return;
            try { TSClipboardSecurity.CopyText(text); }
            catch (Exception)
            {
                ShowClipboardCopyFailure(this, lang_path);
                return;
            }
            TSGetLangs language = new TSGetLangs(lang_path);
            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("AstelHome", successKey));
        }

        private void BtnCopyEmail_Click(object sender, EventArgs e)
        {
            CopyCredentialText(TxtEmail.Text, "ah_copy_email");
        }
        private void BtnCopyPassword_Click(object sender, EventArgs e)
        {
            CopyCredentialText(TxtPassword.Text, "ah_copy_password");
        }
        private void BtnCopyUrl_Click(object sender, EventArgs e)
        {
            CopyCredentialText(TxtUrl.Text, "ah_copy_url");
        }
        // RANDOM PASSWORD GENERATOR (Cryptographically Secure)
        // ======================================================================================================
        private readonly RandomNumberGenerator _secureRng = RandomNumberGenerator.Create();
        private void BtnRndPssGen_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive) return;
            GenerateRandomPassword(SecureRandomIndex(5) + 12);
        }
        private void GenerateRandomPassword(int passwordLength = 14)
        {
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*()-_=+";
            //
            string[] categories = { upper, lower, digits, symbols };
            string allChars = string.Concat(categories);
            //
            char[] password = new char[passwordLength];
            //
            for (int i = 0; i < categories.Length; i++)
            {
                password[i] = categories[i][SecureRandomIndex(categories[i].Length)];
            }
            //
            for (int i = categories.Length; i < passwordLength; i++)
            {
                password[i] = allChars[SecureRandomIndex(allChars.Length)];
            }
            //
            for (int i = passwordLength - 1; i > 0; i--)
            {
                int j = SecureRandomIndex(i + 1);
                (password[i], password[j]) = (password[j], password[i]);
            }
            //
            TxtPassword.Text = new string(password);
        }
        private int SecureRandomIndex(int maxExclusive)
        {
            int threshold = 256 - (256 % maxExclusive);
            byte[] buffer = new byte[1];
            //
            while (true)
            {
                _secureRng.GetBytes(buffer);
                if (buffer[0] < threshold)
                {
                    return buffer[0] % maxExclusive;
                }
            }
        }
        // OPEN URL TO BROWSER
        // ======================================================================================================
        private void BtnOpenUrl_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive) return;
            try
            {
                string safeUrl = TryBuildSafeUrl(TxtUrl.Text.Trim());
                if (!string.IsNullOrEmpty(safeUrl))
                {
                    Process.Start(new ProcessStartInfo(safeUrl) { UseShellExecute = true });
                }
            }
            catch (Exception) { }
        }
        // TEXTBOX ROTATE DATA
        // ======================================================================================================
        private void DataMainTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!IsSessionActive) return;
            try
            {
                if (e.RowIndex >= 0)
                {
                    _isFirstKeyNavigation = false;
                    LoadSelectedRowData(e.RowIndex);
                }
            }
            catch (Exception)
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("AstelHome", "ah_select_failed"), "\n"));
            }
        }
        // The native grid can change CurrentCell and Selection in different event orders.
        // Never bind an editor to a row unless both point to the same record.
        private bool TryGetSelectedRecordId(out int id)
        {
            id = 0;
            if (DataMainTable.SelectedRows.Count != 1 || DataMainTable.CurrentCell == null ||
                DataMainTable.SelectedRows[0].Index != DataMainTable.CurrentCell.RowIndex ||
                !DataMainTable.Columns.Contains("ID"))
                return false;
            object value = DataMainTable.SelectedRows[0].Cells["ID"].Value;
            return value is int recordId && recordId > 0 && (id = recordId) > 0;
        }
        private bool TryGetBoundRecordId(out int id)
        {
            return TryGetSelectedRecordId(out id) && _boundRecordId == id;
        }
        private void DataMainTable_SelectionChanged(object sender, EventArgs e)
        {
            if (_rebindingData || !IsSessionActive) return;
            if (DataMainTable.SelectedRows.Count == 0)
            {
                // An unbound manual-entry draft is not erased by redundant selection events.
                if (_boundRecordId.HasValue) NodeClearInput();
                return;
            }
            if (TryGetSelectedRecordId(out int id) && _boundRecordId != id)
            {
                _isFirstKeyNavigation = false;
                LoadSelectedRowData(DataMainTable.SelectedRows[0].Index);
            }
        }
        // LOAD SELECTED ROW DATA TO TEXTBOXES
        // ======================================================================================================
        private void LoadSelectedRowData(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= DataMainTable.Rows.Count) return;
            DataGridViewRow xml_select_row = DataMainTable.Rows[rowIndex];
            if (!DataMainTable.Columns.Contains("ID") || !(xml_select_row.Cells["ID"].Value is int recordId) || recordId <= 0)
            {
                NodeClearInput();
                return;
            }
            // Invalidate old binding before any textbox event can run.
            _boundRecordId = null;
            unchecked { _editorBindingRevision++; }
            TxtService.Text = xml_select_row.Cells[1].Value.ToString();
            TxtEmail.Text = xml_select_row.Cells[2].Value.ToString();
            TxtPassword.Text = xml_select_row.Cells[3].Value.ToString();
            TxtUrl.Text = xml_select_row.Cells[4].Value.ToString();
            TxtNote.Text = xml_select_row.Cells[5].Value.ToString();
            // STORE ORIGINAL VALUES FOR CHANGE DETECTION
            _originalService = TxtService.Text;
            _originalEmail = TxtEmail.Text;
            _originalPassword = TxtPassword.Text;
            _originalUrl = TxtUrl.Text;
            _originalNote = TxtNote.Text;
            _boundRecordId = recordId;
        }
        // FORM-LEVEL KEY DOWN
        // ======================================================================================================
        private void AstelMain_KeyDown(object sender, KeyEventArgs e)
        {
            _idleClock.Restart();
            if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) && !DataMainTable.Focused)
            {
                e.Handled = true;
                DataMainTable.Focus();
                DataMainTable_KeyDown(DataMainTable, e);
            }
        }
        private static bool RequiresSessionLock(SessionSwitchReason reason)
        {
            return reason == SessionSwitchReason.SessionLock || reason == SessionSwitchReason.SessionUnlock ||
                reason == SessionSwitchReason.SessionLogoff || reason == SessionSwitchReason.ConsoleDisconnect ||
                reason == SessionSwitchReason.RemoteDisconnect;
        }
        private static bool RequiresPowerLock(PowerModes mode)
        {
            return mode == PowerModes.Suspend || mode == PowerModes.Resume;
        }
        private void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (RequiresSessionLock(e.Reason)) QueueSystemLock();
        }
        private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (RequiresPowerLock(e.Mode)) QueueSystemLock();
        }
        private void QueueSystemLock()
        {
            // The event can arrive off the UI thread. Mark first, even if the UI is busy.
            if (Interlocked.Exchange(ref _systemLockPending, 1) != 0) return;
            try
            {
                if (IsHandleCreated && !IsDisposed && !Disposing)
                    BeginInvoke(new Action(AutoLock));
            }
            catch (InvalidOperationException) { } // Handle closing; pending timer is the fallback.
        }
        private bool HasBusyPasswordDialog()
        {
            return Application.OpenForms.OfType<AstelChangePassword>().Any(f => f.IsBusy) ||
                Application.OpenForms.OfType<AstelPasswordPrompt>().Any(f => f.IsBusy);
        }
        private void IdleTimer_Tick(object sender, EventArgs e)
        {
            if (IsLockPending) { AutoLock(); return; }
            if (HasBusyPasswordDialog()) return;
            if (_idleClock.Elapsed >= TimeSpan.FromMinutes(5)) AutoLock();
        }
        // AUTO LOCK
        // ======================================================================================================
        private bool DeferSessionLockIfBusy()
        {
            Interlocked.Exchange(ref _systemLockPending, 1);
            if (auto_backup != null) _lockBackupDrain = auto_backup;
            StopAutoBackup();

            if (_csvImportCts != null)
            {
                _csvLockRequested = true;
                _csvImportCts.Cancel();
            }
            bool busyDialog = HasBusyPasswordDialog();
            if (_csvImportCts == null && !busyDialog &&
                (_lockBackupDrain == null || _lockBackupDrain.IsCompleted))
            {
                _lockBackupDrain = null;
                return false;
            }

            // Keep the key available until the last worker completes. Never Hide a busy
            // modal dialog: that can end ShowDialog and dispose its in-progress worker.
            Enabled = false;
            Hide();
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form == this || form is AstelLogin || form is AstelSignIn || form.IsDisposed) continue;
                if ((form is AstelChangePassword change && change.IsBusy) ||
                    (form is AstelPasswordPrompt prompt && prompt.IsBusy))
                {
                    form.Enabled = false;
                    form.Opacity = 0;
                }
                else form.Close();
            }
            _idleTimer.Interval = 250;
            _idleTimer.Start();
            return true;
        }
        private void AutoLock()
        {
            if (!CanCloseSession || DeferSessionLockIfBusy()) return;
            _autoLocking = true;
            _idleTimer.Stop();
            CloseOpenToolDialogs();
            NodeClearInput();
            if (DataMainTable.DataSource is DataTable dt)
            {
                dt.Clear();
            }
            DataMainTable.DataSource = null;
            _displayedVaultTag = null;
            TS_AES_Encryption.ClearKey();
            Close();
        }
        private void ShowLoginAfterLock()
        {
            AstelLogin login = Application.OpenForms.OfType<AstelLogin>().FirstOrDefault() ?? new AstelLogin();
            login.ResetForRelogin();
            login.Show();
            login.Activate();
        }
        private void CloseOpenToolDialogs()
        {
            try
            {
                foreach (Form openForm in Application.OpenForms.Cast<Form>().ToList())
                {
                    if (openForm == this || openForm is AstelLogin || openForm is AstelSignIn || openForm.IsDisposed)
                    {
                        continue;
                    }
                    openForm.Close();
                }
            }
            catch (Exception) { }
        }
        // KEY NAVIGATION FOR TABLE (UP/DOWN ARROW with WRAP)
        // ======================================================================================================
        private void DataMainTable_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.Handled = true;
                int rowCount = DataMainTable.Rows.Count;
                if (rowCount == 0) return;
                if (_isFirstKeyNavigation)
                {
                    _isFirstKeyNavigation = false;
                    DataMainTable.ClearSelection();
                    DataMainTable.Rows[0].Selected = true;
                    DataMainTable.CurrentCell = DataMainTable.Rows[0].Cells[0];
                    LoadSelectedRowData(0);
                    return;
                }
                int currentIndex = (DataMainTable.CurrentCell != null) ? DataMainTable.CurrentCell.RowIndex : -1;
                if (currentIndex < 0)
                {
                    DataMainTable.Rows[0].Selected = true;
                    DataMainTable.CurrentCell = DataMainTable.Rows[0].Cells[0];
                    LoadSelectedRowData(0);
                    return;
                }
                int newIndex;
                if (e.KeyCode == Keys.Down)
                {
                    newIndex = (currentIndex + 1) % rowCount;
                }
                else
                {
                    newIndex = (currentIndex - 1 + rowCount) % rowCount;
                }
                DataMainTable.ClearSelection();
                DataMainTable.Rows[newIndex].Selected = true;
                DataMainTable.CurrentCell = DataMainTable.Rows[newIndex].Cells[0];
                LoadSelectedRowData(newIndex);
            }
        }
        // CMB SELECT CHANGE
        // ======================================================================================================
        private void CmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressComboBoxEvent) return;
            if (CmbService.SelectedIndex > 0)
            {
                TxtService.Text = CmbService.SelectedItem.ToString();
            }
            else
            {
                TxtService.Clear();
            }
            this.ActiveControl = null;
        }
        private void CmbService_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        // TXT SERVICE SELECT CHANGE
        // ======================================================================================================
        private void TxtService_TextChanged(object sender, EventArgs e)
        {
            string text = TxtService.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                suppressComboBoxEvent = true;
                CmbService.SelectedIndex = 0;
                suppressComboBoxEvent = false;
                return;
            }
            int bestDistance = int.MaxValue;
            int bestIndex = 0;
            int threshold = 3;
            for (int i = 1; i < CmbService.Items.Count; i++)
            {
                string item = CmbService.Items[i].ToString();
                int distance = LevenshteinDistance(text, item);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestIndex = i;
                }
            }
            suppressComboBoxEvent = true;
            if (bestDistance <= threshold)
                CmbService.SelectedIndex = bestIndex;
            else
                CmbService.SelectedIndex = 0;
            suppressComboBoxEvent = false;
        }
        // LEVENSHTEIN FUNCTION
        // ======================================================================================================
        private int LevenshteinDistance(string a, string b)
        {
            int[,] d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = (a[i - 1] == b[j - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            }
            return d[a.Length, b.Length];
        }
        // ======================================================================================================
        // AUTO BACKUP DATA
        private const int MaxBackupFiles = 30;
        private readonly SemaphoreSlim _backupLock = new SemaphoreSlim(1, 1);
        private readonly ToolStripMenuItem _backupSuccessItem = new ToolStripMenuItem { Enabled = false };
        private readonly ToolStripMenuItem _backupFailureItem = new ToolStripMenuItem { Enabled = false };
        private readonly ToolStripMenuItem _backupExistingItem = new ToolStripMenuItem { Enabled = false };
        private DateTime? _lastBackupSuccessUtc, _lastBackupFailureUtc, _lastExistingBackupUtc;
        private bool _lastBackupErrorWasCleanup, _backupHasWarning;

        private sealed class BackupCycleResult
        {
            public DateTime? CreatedUtc, ExistingFileUtc;
            public bool RetentionFailed;
        }

        private static string FormatBackupTime(DateTime value)
        {
            return value.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);
        }
        private void RefreshAutoBackupStatus()
        {
            var language = new TSGetLangs(lang_path);
            _backupSuccessItem.Text = _lastBackupSuccessUtc.HasValue
                ? string.Format(language.TSReadLangs("AutoBackup", "ab_status_success"), FormatBackupTime(_lastBackupSuccessUtc.Value))
                : language.TSReadLangs("AutoBackup", "ab_status_success_none");
            _backupFailureItem.Text = _lastBackupFailureUtc.HasValue
                ? string.Format(language.TSReadLangs("AutoBackup", _lastBackupErrorWasCleanup ? "ab_status_cleanup" : "ab_status_failure"), FormatBackupTime(_lastBackupFailureUtc.Value))
                : language.TSReadLangs("AutoBackup", "ab_status_failure_none");
            _backupExistingItem.Text = _lastExistingBackupUtc.HasValue
                ? string.Format(language.TSReadLangs("AutoBackup", "ab_status_recent"), FormatBackupTime(_lastExistingBackupUtc.Value))
                : language.TSReadLangs("AutoBackup", "ab_status_recent_none");
            string title = language.TSReadLangs("HeaderMenu", "header_menu_auto_backup");
            autoDataBackupToolStripMenuItem.Text = _backupHasWarning
                ? string.Format(language.TSReadLangs("AutoBackup", "ab_status_warning"), title)
                : title;
        }
        private void RecordAutoBackupCycle(BackupCycleResult result)
        {
            if (result.ExistingFileUtc.HasValue) _lastExistingBackupUtc = result.ExistingFileUtc;
            if (result.CreatedUtc.HasValue)
            {
                _lastBackupSuccessUtc = result.CreatedUtc;
                _backupHasWarning = false;
                if (result.RetentionFailed) RecordAutoBackupFailure(DateTime.UtcNow, true);
            }
            RefreshAutoBackupStatus();
        }
        private void RecordAutoBackupFailure(DateTime failedUtc, bool cleanup)
        {
            _lastBackupFailureUtc = failedUtc;
            _lastBackupErrorWasCleanup = cleanup;
            _backupHasWarning = true;
            RefreshAutoBackupStatus();
        }
        private async Task StartAutoBackup(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (DataMainTable.Rows.Count > 0 && IsSessionActive &&
                        _csvImportCts == null && !Application.OpenForms.OfType<AstelChangePassword>().Any(f => f.IsBusy))
                    {
                        await Task.Delay(500, token);
                        if (!IsSessionActive || token.IsCancellationRequested) break;
                        if (_csvImportCts == null && !Application.OpenForms.OfType<AstelChangePassword>().Any(f => f.IsBusy))
                        {
                            await _backupLock.WaitAsync(token);
                            try
                            {
                                BackupCycleResult result = await Task.Run(() => RunAutoBackupCycle(token), token);
                                if (!token.IsCancellationRequested && IsSessionActive) RecordAutoBackupCycle(result);
                            }
                            finally { _backupLock.Release(); }
                        }
                    }
                    await Task.Delay(60000, token);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex, "AutoBackup");
                    if (!token.IsCancellationRequested && IsSessionActive)
                    {
                        RecordAutoBackupFailure(DateTime.UtcNow, false);
                        if (HandleActiveRevisionError(ex, new TSGetLangs(lang_path))) break;
                    }
                    try { await Task.Delay(60000, token); }
                    catch (OperationCanceledException) { break; }
                }
            }
        }

        // No WinForms control access and no signing of a snapshot after an unrelated key change.
        private static BackupCycleResult RunAutoBackupCycle(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            lock (VaultOperationLock)
            {
                token.ThrowIfCancellationRequested();
                var result = new BackupCycleResult();
                var backups = GetOwnedBackupFiles().OrderByDescending(f => f.CreationTimeUtc).ToArray();
                if (backups.Length > 0 && DateTime.UtcNow - backups[0].CreationTimeUtc < TimeSpan.FromHours(1))
                {
                    result.ExistingFileUtc = backups[0].CreationTimeUtc;
                    return result;
                }
                XDocument snapshot = LoadVaultDocument(ts_data_xml_path);
                if (!snapshot.Root.Elements("Data").Any()) return result;
                token.ThrowIfCancellationRequested();
                Directory.CreateDirectory(ts_data_backup_folder);
                string backupFile = Path.Combine(ts_data_backup_folder,
                    Path.GetFileNameWithoutExtension(ts_data_xml_path) + "_" + Guid.NewGuid().ToString("N") + ts_data_backup_extension_astel);
                TSXmlAtomicCreateAuthenticatedSnapshot(snapshot, backupFile, token);
                result.CreatedUtc = DateTime.UtcNow;
                token.ThrowIfCancellationRequested();
                foreach (var oldFile in GetOwnedBackupFiles().OrderByDescending(f => f.CreationTimeUtc).Skip(MaxBackupFiles))
                {
                    token.ThrowIfCancellationRequested();
                    try { oldFile.Delete(); }
                    catch (IOException) { result.RetentionFailed = true; }
                    catch (UnauthorizedAccessException) { result.RetentionFailed = true; }
                }
                return result;
            }
        }
        // ======================================================================================================
        // THEME SETTINGS
        private ToolStripMenuItem selected_theme = null;
        private void Select_theme_active(object target_theme)
        {
            if (target_theme == null)
                return;
            ToolStripMenuItem clicked_theme = (ToolStripMenuItem)target_theme;
            if (selected_theme == clicked_theme)
                return;
            Select_theme_deactive();
            selected_theme = clicked_theme;
            selected_theme.Checked = true;
        }
        private void Select_theme_deactive()
        {
            foreach (ToolStripMenuItem theme in themeToolStripMenuItem.DropDownItems)
            {
                theme.Checked = false;
            }
        }
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme()
        {
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts)
        {
            // SAVE CURRENT THEME
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }
            catch (Exception) { }
        }
        private void Theme_engine(int ts)
        {
            try
            {
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1)
                {
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(changePasswordToolStripMenuItem, Resources.tm_change_password_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(dataTransferToolStripMenuItem, Resources.tm_data_transfer_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(exportDataToolStripMenuItem, Resources.tm_data_export_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(importDataToolStripMenuItem, Resources.tm_data_import_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(autoDataBackupToolStripMenuItem, Resources.tm_auto_backup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(safetyWarningsToolStripMenuItem, Resources.tm_safety_warnings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(PassMaskStatusToolStripMenuItem, Resources.tm_password_mask_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(passwordGeneratorToolStripMenuItem, Resources.tm_password_generator_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(AddBtn, Resources.ct_add_light, 23, ContentAlignment.MiddleLeft);
                    TSImageRenderer(UpdateBtn, Resources.ct_update_light, 23, ContentAlignment.MiddleLeft);
                    TSImageRenderer(DeleteBtn, Resources.ct_delete_light, 23, ContentAlignment.MiddleLeft);
                    //
                    TSImageRenderer(BtnCopyEmail, Resources.ct_copy_light, 12);
                    TSImageRenderer(BtnCopyPassword, Resources.ct_copy_light, 12);
                    TSImageRenderer(BtnCopyUrl, Resources.ct_copy_light, 12);
                    TSImageRenderer(BtnRndPssGen, Resources.ct_generate_light, 12);
                    TSImageRenderer(BtnOpenUrl, Resources.ct_link_mc_light, 12);
                }
                else if (theme == 0)
                {
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(changePasswordToolStripMenuItem, Resources.tm_change_password_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(dataTransferToolStripMenuItem, Resources.tm_data_transfer_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(exportDataToolStripMenuItem, Resources.tm_data_export_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(importDataToolStripMenuItem, Resources.tm_data_import_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(autoDataBackupToolStripMenuItem, Resources.tm_auto_backup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(safetyWarningsToolStripMenuItem, Resources.tm_safety_warnings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(PassMaskStatusToolStripMenuItem, Resources.tm_password_mask_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(passwordGeneratorToolStripMenuItem, Resources.tm_password_generator_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(AddBtn, Resources.ct_add_dark, 23, ContentAlignment.MiddleLeft);
                    TSImageRenderer(UpdateBtn, Resources.ct_update_dark, 23, ContentAlignment.MiddleLeft);
                    TSImageRenderer(DeleteBtn, Resources.ct_delete_dark, 23, ContentAlignment.MiddleLeft);
                    //
                    TSImageRenderer(BtnCopyEmail, Resources.ct_copy_dark, 12);
                    TSImageRenderer(BtnCopyPassword, Resources.ct_copy_dark, 12);
                    TSImageRenderer(BtnCopyUrl, Resources.ct_copy_dark, 12);
                    TSImageRenderer(BtnRndPssGen, Resources.ct_generate_dark, 12);
                    TSImageRenderer(BtnOpenUrl, Resources.ct_link_mc_dark, 12);
                }
                header_colors[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                header_colors[1] = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                header_colors[2] = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                HeaderMenu.Renderer = new HeaderMenuColors();
                // TOOLTIP
                MainToolTip.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                MainToolTip.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // HEADER MENU
                var bg = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                var fg = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HeaderMenu.ForeColor = fg;
                HeaderMenu.BackColor = bg;
                SetMenuStripColors(HeaderMenu, bg, fg);
                // CONTENT BG
                BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // ALL LABEL
                foreach (Control control in Panel_Footer.Controls)
                {
                    if (control is Label label)
                    {
                        label.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                    }
                }
                // ALL TEXTBOX
                foreach (Control control in Panel_Footer.Controls)
                {
                    if (control is TextBox textbox)
                    {
                        textbox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                        textbox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                    }
                }
                // ALL BUTTON
                var combinedBtnsControls = FLP_Btns.Controls.Cast<Control>().Concat(Panel_Footer.Controls.Cast<Control>());
                foreach (Control control in combinedBtnsControls)
                {
                    if (control is Button button)
                    {
                        button.ForeColor = TS_ThemeEngine.ColorMode(theme, "DynamicThemeActiveBtnBGColor");
                        button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                    }
                }
                CmbService.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                CmbService.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                CmbService.HoverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                CmbService.ButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                CmbService.ArrowColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                CmbService.HoverButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                CmbService.BorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxBorderColor");
                CmbService.FocusedBorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxBorderColor");
                CmbService.HoverForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                CmbService.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                CmbService.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                // DATA TABLE
                DataMainTable.BackgroundColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                DataMainTable.GridColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxBorderColor");
                DataMainTable.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                DataMainTable.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                DataMainTable.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                DataMainTable.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                DataMainTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                DataMainTable.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "DynamicThemeActiveBtnBGColor");
                DataMainTable.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                DataMainTable.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "DynamicThemeActiveBtnBGColor");
                //
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor)
        {
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor)
        {
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem subMenuItem)
                {
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang)
        {
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive()
        {
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems)
            {
                disabled_lang.Checked = false;
            }
        }
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode)
            {
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode))
                {
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code)
        {
            Lang_engine(lang_type, lang_code);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }
            catch (Exception) { }
        }
        private void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                // PROTECTION ERRORS
                TSProtectionErrorMessages.Messages["AES_MasterKeyNotSet"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_master_key_not_set");
                TSProtectionErrorMessages.Messages["AES_KeyNull"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_key_null");
                TSProtectionErrorMessages.Messages["AES_KeyLengthInvalid"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_key_length_invalid");
                TSProtectionErrorMessages.Messages["AES_PlainTextNull"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_plain_text_null");
                TSProtectionErrorMessages.Messages["AES_Base64InputNull"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_base64_input_null");
                TSProtectionErrorMessages.Messages["AES_KeyDerivationFailed"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_key_derivation_failed");
                TSProtectionErrorMessages.Messages["AES_KeyDerivationFailedDecrypt"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_key_derivation_failed_decrypt");
                TSProtectionErrorMessages.Messages["AES_InvalidBase64"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_invalid_base64");
                TSProtectionErrorMessages.Messages["AES_InvalidCipherFormat"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_invalid_cipher_format");
                TSProtectionErrorMessages.Messages["AES_UnsupportedVersion"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_unsupported_version");
                TSProtectionErrorMessages.Messages["AES_InvalidCipherLength"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_invalid_cipher_length");
                TSProtectionErrorMessages.Messages["AES_HMACValidationFailed"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_hmac_validation_failed");
                TSProtectionErrorMessages.Messages["AES_InvalidUTF8"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_invalid_utf8");
                TSProtectionErrorMessages.Messages["AES_EncryptionFailed"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_encryption_failed");
                TSProtectionErrorMessages.Messages["AES_DecryptionFailed"] = software_lang.TSReadLangs("TSProtection", "tsp_aes_decryption_failed");
                TSProtectionErrorMessages.Messages["HKDF_InputKeyNull"] = software_lang.TSReadLangs("TSProtection", "tsp_hkdf_input_key_null");
                TSProtectionErrorMessages.Messages["HKDF_OutputLengthInvalid"] = software_lang.TSReadLangs("TSProtection", "tsp_hkdf_output_length_invalid");
                TSProtectionErrorMessages.Messages["HKDF_OutputLengthTooLarge"] = software_lang.TSReadLangs("TSProtection", "tsp_hkdf_output_length_too_large");
                TSProtectionErrorMessages.Messages["DeriveSubKey_MasterKeyNull"] = software_lang.TSReadLangs("TSProtection", "tsp_derive_subkey_master_key_null");
                TSProtectionErrorMessages.Messages["DeriveSubKey_SaltNull"] = software_lang.TSReadLangs("TSProtection", "tsp_derive_subkey_salt_null");
                TSProtectionErrorMessages.Messages["DeriveSubKey_InfoEmpty"] = software_lang.TSReadLangs("TSProtection", "tsp_derive_subkey_info_empty");
                TSProtectionErrorMessages.Messages["TempKey_Null"] = software_lang.TSReadLangs("TSProtection", "tsp_temp_key_null");
                TSProtectionErrorMessages.Messages["PBKDF2_PasswordNull"] = software_lang.TSReadLangs("TSProtection", "tsp_pbkdf2_password_null");
                TSProtectionErrorMessages.Messages["PBKDF2_SaltNull"] = software_lang.TSReadLangs("TSProtection", "tsp_pbkdf2_salt_null");
                TSProtectionErrorMessages.Messages["PBKDF2_IterationsInvalid"] = software_lang.TSReadLangs("TSProtection", "tsp_pbkdf2_iterations_invalid");
                TSProtectionErrorMessages.Messages["PBKDF2_OutputBytesInvalid"] = software_lang.TSReadLangs("TSProtection", "tsp_pbkdf2_output_bytes_invalid");
                TSProtectionErrorMessages.Messages["Salt_SizeInvalid"] = software_lang.TSReadLangs("TSProtection", "tsp_salt_size_invalid");
                TSProtectionErrorMessages.Messages["UnknownError"] = software_lang.TSReadLangs("SecurityMessages", "operation_failed");
                // SETTINGS
                settingsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_settings");
                // THEMES
                themeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_theme");
                lightThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_light");
                darkThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_dark");
                systemThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_system");
                // LANGS
                languageToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_language");
                arabicToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ar");
                chineseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_zh");
                englishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_en");
                dutchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_nl");
                frenchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_fr");
                germanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_de");
                hindiToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_hi");
                italianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_it");
                japaneseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ja");
                koreanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ko");
                polishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pl");
                portugueseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pt");
                russianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ru");
                slovenianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_sl");
                spanishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_es");
                turkishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_tr");
                // STARTUP MODE
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // DATA TRANSFER
                dataTransferToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_data_transfer");
                exportDataToolStripMenuItem.Text = software_lang.TSReadLangs("DataTransfer", "hdt_export");
                importDataToolStripMenuItem.Text = software_lang.TSReadLangs("DataTransfer", "hdt_import");
                cSVExportFileToolStripMenuItem.Text = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_csv"), ts_data_backup_extension_csv_name, string.Format("*.{0}", ts_data_backup_extension_csv_name.ToLower()));
                astelExportFileToolStripMenuItem.Text = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_astel"), Application.ProductName, string.Format("*.{0}", Application.ProductName.ToLower()));
                astelImportDataToolStripMenuItem.Text = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_astel"), Application.ProductName, string.Format("*.{0}", Application.ProductName.ToLower()));
                cSVImportDataToolStripMenuItem.Text = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_csv"), ts_data_backup_extension_csv_name, string.Format("*.{0}", ts_data_backup_extension_csv_name.ToLower()));
                // AUTO BACKUP
                autoDataBackupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_auto_backup");
                autoDataBackupOnToolStripMenuItem.Text = software_lang.TSReadLangs("AutoBackup", "ab_on");
                autoDataBackupOffToolStripMenuItem.Text = software_lang.TSReadLangs("AutoBackup", "ab_off");
                autoDataBackupFolderToolStripMenuItem.Text = software_lang.TSReadLangs("AutoBackup", "ab_folder");
                RefreshAutoBackupStatus();
                // SAFETY WARNINGS
                safetyWarningsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_safety_warnings");
                safetyWarningsOnToolStripMenuItem.Text = software_lang.TSReadLangs("SafetyWarnings", "sw_on");
                safetyWarningsOffToolStripMenuItem.Text = software_lang.TSReadLangs("SafetyWarnings", "sw_off");
                // MASK PASSOWRD
                PassMaskStatusToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_password_mask");
                PMaskActiveToolStripMenuItem.Text = software_lang.TSReadLangs("PasswordMask", "pm_on");
                PMaskDisabledToolStripMenuItem.Text = software_lang.TSReadLangs("PasswordMask", "pm_off");
                // CHANGE PASSWORD
                changePasswordToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_change_password");
                // UPDATE CHECK
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // PASS GEN
                passwordGeneratorToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_pass_gen");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                // HOME
                DGVColumnFormatter();
                //
                LabelService.Text = software_lang.TSReadLangs("AstelHome", "ah_label_service");
                LabelMail.Text = software_lang.TSReadLangs("AstelHome", "ah_label_mail");
                LabelPassword.Text = software_lang.TSReadLangs("AstelHome", "ah_label_password");
                LabelUrl.Text = software_lang.TSReadLangs("AstelHome", "ah_label_url");
                LabelNote.Text = software_lang.TSReadLangs("AstelHome", "ah_label_note");
                //
                MainToolTip.RemoveAll();
                MainToolTip.SetToolTip(BtnCopyEmail, software_lang.TSReadLangs("AstelHome", "ah_copy_hover"));
                MainToolTip.SetToolTip(BtnCopyPassword, software_lang.TSReadLangs("AstelHome", "ah_copy_hover"));
                MainToolTip.SetToolTip(BtnCopyUrl, software_lang.TSReadLangs("AstelHome", "ah_copy_hover"));
                MainToolTip.SetToolTip(BtnRndPssGen, software_lang.TSReadLangs("AstelHome", "ah_secure_pass_hover"));
                MainToolTip.SetToolTip(BtnOpenUrl, software_lang.TSReadLangs("AstelHome", "ah_open_url_hover"));
                //
                AddBtn.Text = " " + software_lang.TSReadLangs("AstelHome", "ah_button_add");
                UpdateBtn.Text = " " + software_lang.TSReadLangs("AstelHome", "ah_button_update");
                DeleteBtn.Text = " " + software_lang.TSReadLangs("AstelHome", "ah_button_delete");
                //
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        // DGV COLUMN FORMATTER
        // ============================
        private void DGVColumnFormatter()
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            DataMainTable.Columns[1].HeaderText = software_lang.TSReadLangs("AstelHome", "ah_table_service");
            DataMainTable.Columns[2].HeaderText = software_lang.TSReadLangs("AstelHome", "ah_table_mail");
            DataMainTable.Columns[3].HeaderText = software_lang.TSReadLangs("AstelHome", "ah_table_password");
            DataMainTable.Columns[4].HeaderText = software_lang.TSReadLangs("AstelHome", "ah_table_url");
            DataMainTable.Columns[5].HeaderText = software_lang.TSReadLangs("AstelHome", "ah_table_note");
            DataMainTable.Columns[6].HeaderText = software_lang.TSReadLangs("AstelHome", "ah_table_update_date");
        }
        private void Software_other_page_preloader()
        {
            // CHANGE PASSWORD PAGE
            try
            {
                AstelChangePassword software_change_password = new AstelChangePassword();
                string software_change_password_name = "astel_change_password";
                software_change_password.Name = software_change_password_name;
                if (Application.OpenForms[software_change_password_name] != null)
                {
                    software_change_password = (AstelChangePassword)Application.OpenForms[software_change_password_name];
                    software_change_password.Change_password_system_preloader();
                }
            }
            catch (Exception) { }
            // PASSWORD GENERATOR
            try
            {
                AstelPasswordGenerator software_pass_generator = new AstelPasswordGenerator();
                string software_pass_generator_name = "astel_password_generator";
                software_pass_generator.Name = software_pass_generator_name;
                if (Application.OpenForms[software_pass_generator_name] != null)
                {
                    software_pass_generator = (AstelPasswordGenerator)Application.OpenForms[software_pass_generator_name];
                    software_pass_generator.Password_generator_preloader();
                }
            }
            catch (Exception) { }
            // SOFTWARE ABOUT
            try
            {
                AstelAbout software_about = new AstelAbout();
                string software_about_name = "astel_about";
                software_about.Name = software_about_name;
                if (Application.OpenForms[software_about_name] != null)
                {
                    software_about = (AstelAbout)Application.OpenForms[software_about_name];
                    software_about.About_Preloader();
                }
            }
            catch (Exception) { }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode)
        {
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems)
            {
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 0) { startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 1) { startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }
            catch (Exception) { }
        }
        // SAFETY WARNINGS SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_safety_mode = null;
        private void Safety_warnings_mode_active(object target_safety_mode)
        {
            if (target_safety_mode == null)
                return;
            ToolStripMenuItem clicked_safety_mode = (ToolStripMenuItem)target_safety_mode;
            if (selected_safety_mode == clicked_safety_mode)
                return;
            Safety_warnings_mode_deactive();
            selected_safety_mode = clicked_safety_mode;
            selected_safety_mode.Checked = true;
        }
        private void Safety_warnings_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_safety in safetyWarningsToolStripMenuItem.DropDownItems)
            {
                disabled_safety.Checked = false;
            }
        }
        private void SafetyWarningsOnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (safety_warnings_status != 1) { safety_warnings_status = 1; Safety_warnings_mode_settings("1"); Safety_warnings_mode_active(sender); }
        }
        private void SafetyWarningsOffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (safety_warnings_status != 0) { safety_warnings_status = 0; Safety_warnings_mode_settings("0"); Safety_warnings_mode_active(sender); }
        }
        private void Safety_warnings_mode_settings(string get_safety_warnings_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "SafetyWarnings", get_safety_warnings_value);
            }
            catch (Exception) { }
        }
        // PASSWORD MASK SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_mask_mode = null;
        private void Password_mask_mode_active(object target_mask_mode)
        {
            if (target_mask_mode == null)
                return;
            ToolStripMenuItem clicked_mask_mode = (ToolStripMenuItem)target_mask_mode;
            if (selected_mask_mode == clicked_mask_mode)
                return;
            Password_mask_mode_deactive();
            selected_mask_mode = clicked_mask_mode;
            selected_mask_mode.Checked = true;
        }
        private void Password_mask_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_mask in PassMaskStatusToolStripMenuItem.DropDownItems)
            {
                disabled_mask.Checked = false;
            }
        }
        private void PCVMActiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (password_mask_status != 1) { password_mask_status = 1; DataMainTable.Refresh(); Password_mask_mode_settings("1"); Password_mask_mode_active(sender); }
        }
        private void PCVMDisabledToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (password_mask_status != 0) { password_mask_status = 0; DataMainTable.Refresh(); Password_mask_mode_settings("0"); Password_mask_mode_active(sender); }
        }
        private void Password_mask_mode_settings(string get_password_mask_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "PasswordMask", get_password_mask_value);
            }
            catch (Exception) { }
        }
        // AUTO BACKUP SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_abackup_mode = null;
        private void Select_abackup_mode_active(object target_abackup_mode)
        {
            if (target_abackup_mode == null)
                return;
            ToolStripMenuItem clicked_abackup_mode = (ToolStripMenuItem)target_abackup_mode;
            if (selected_abackup_mode == clicked_abackup_mode)
                return;
            Select_abackup_mode_deactive();
            selected_abackup_mode = clicked_abackup_mode;
            selected_abackup_mode.Checked = true;
        }
        private void Select_abackup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_abackup in autoDataBackupToolStripMenuItem.DropDownItems)
            {
                disabled_abackup.Checked = false;
            }
        }
        private void AutoDataBackupOnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive) return;
            if (auto_backup_status != 1)
            {
                auto_backup_status = 1;
                Auto_backup_mode_settings("1");
                Select_abackup_mode_active(sender);
                try
                {
                    if (auto_backup == null || auto_backup.IsCompleted)
                    {
                        cts = new CancellationTokenSource();
                        auto_backup = StartAutoBackup(cts.Token);
                    }
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    DialogResult open_backup_folder_query = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("AutoBackup", "ab_info"), "\n\n", ts_data_backup_folder, "\n\n"));
                    if (open_backup_folder_query == DialogResult.Yes)
                    {
                        Backup_folder_open();
                    }
                }
                catch (Exception) { }
            }
        }
        private void AutoDataBackupOffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive) return;
            if (auto_backup_status != 0) { auto_backup_status = 0; Auto_backup_mode_settings("0"); Select_abackup_mode_active(sender); StopAutoBackup(); }
        }
        private void Auto_backup_mode_settings(string get_abackup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "AutoBackupStatus", get_abackup_value);
            }
            catch (Exception) { }
        }
        private void AutoDataBackupFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Backup_folder_open();
        }
        private void Backup_folder_open()
        {
            try
            {
                if (Directory.Exists(ts_data_backup_folder))
                {
                    string folderPath = Path.GetFullPath(ts_data_backup_folder);
                    Process.Start(new ProcessStartInfo("explorer.exe", folderPath) { UseShellExecute = true });
                }
                else
                {
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("AutoBackup", "ab_not_available"));
                }
            }
            catch (Exception) { }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = Software_update_check(1);
            }
            catch (Exception) { }
        }
        private int _tsUpdateCheckActive;

        private bool CanRunUpdateCheck() => IsSessionActive && !IsDisposed && !Disposing && _csvImportCts == null && !HasBusyPasswordDialog();

        public async Task Software_update_check(int _check_update_ui)
        {
            if (!CanRunUpdateCheck() || Interlocked.Exchange(ref _tsUpdateCheckActive, 1) != 0) return;
            try
            {
                var language = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!TSUpdaterBridge.TryVersion(Application.ProductVersion, out Version local))
                    throw new InvalidDataException();
                Version online = await TSUpdaterBridge.CheckOnlineAsync(Application.ProductName, TS_LinkSystem.github_link_lv);
                if (!CanRunUpdateCheck()) return;
                string current = TSUpdaterBridge.DisplayVersion(local);
                string latest = TSUpdaterBridge.DisplayVersion(online);
                string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                if (online > local)
                {
                    DialogResult answer = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                        string.Format(language.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", current, "\n", latest, "\n\n"), title);
                    if (answer != DialogResult.Yes || !CanRunUpdateCheck()) return;
                    var launch = await TSUpdaterBridge.LaunchAsync(Application.StartupPath, Program.updater_exe_name, Application.ProductName);
                    if (!CanRunUpdateCheck()) return;
                    switch (launch)
                    {
                        case UpdaterLaunchResult.Ready:
                            Application.Exit();
                            return;
                        case UpdaterLaunchResult.Busy:
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), title);
                            return;
                        case UpdaterLaunchResult.Missing:
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), title);
                            Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                            return;
                        case UpdaterLaunchResult.Untrusted:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_release_integrity"), title);
                            return;
                        default:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_during_operation"), title);
                            return;
                    }
                }
                if (_check_update_ui == 1)
                {
                    string result = local == online
                        ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", current)
                        : string.Format(language.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{current}");
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, result, title);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && CanRunUpdateCheck())
                {
                    var language = new TSGetLangs(lang_path);
                    string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                    string message = ex is InvalidDataException
                        ? language.TSReadLangs("TSUpdater", "tsu_error_version_invalid")
                        : (ex is HttpRequestException || ex is TaskCanceledException
                            ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n")
                            : language.TSReadLangs("TSUpdater", "tsu_error_during_operation"));
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, message, title);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _tsUpdateCheckActive, 0);
                if (!IsDisposed && !Disposing) SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled)
        {
            try
            {
                if (IsDisposed || Disposing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled));
                }
                else
                {
                    checkForUpdatesToolStripMenuItem.Enabled = enabled;
                }
            }
            catch { }
        }
        // DATA TRANSFER
        // ======================================================================================================
        // EXPORT
        // ==========================
        private async void AstelExportFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive || _csvImportCts != null) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                if (!BackupDataCount())
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("DataTransfer", "hdt_export_not_data"));
                    return;
                }
                string destination;
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Title = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_save_location"), Application.ProductName);
                    sfd.Filter = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_save_file_name"), Application.ProductName, string.Format("(*{0})|*{1}", ts_data_backup_extension_astel, ts_data_backup_extension_astel));
                    sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    sfd.FileName = $"{Path.GetFileNameWithoutExtension(ts_data_xml_path)}_{DateTime.Now:dd.MM.yyyy_HH_mm}{ts_data_backup_extension_astel}";
                    if (sfd.ShowDialog(this) != DialogResult.OK || !IsSessionActive) return;
                    destination = sfd.FileName;
                }
                DialogResult passwordWarning = TS_MessageBoxEngine.TS_MessageBox(this, 6,
                    string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_astel_password_warning"), "\n\n", "\n\n", ts_data_backup_extension_astel));
                if (passwordWarning != DialogResult.Yes || !IsSessionActive) return;

                ExportTransferResult result = await RunExportWorker((table, tag, token) => ExportAstelCore(destination, table, tag, token));
                if (!AcceptExportRevision(result, software_lang)) return;
                if (result.ExportedCount == 0)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("DataTransfer", "hdt_export_not_data"));
                    return;
                }
                ShowExportSuccess(destination, software_lang);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (IsSessionActive && !HandleActiveRevisionError(ex, software_lang))
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_failed"), "\n", "\n\n", LocalizedOperationError(ex, software_lang)));
            }
        }

        private async void CSVExportFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive || _csvImportCts != null) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                if (!BackupDataCount())
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("DataTransfer", "hdt_export_not_data"));
                    return;
                }

                AstelCsvExportFormat format;
                using (var formatPrompt = new AstelCSVExportPrompt())
                {
                    if (formatPrompt.ShowDialog(this) != DialogResult.OK || !IsSessionActive) return;
                    format = formatPrompt.SelectedFormat;
                }

                // Only Firefox needs a preflight pass because it can omit entries.
                // Standard/Apple export all rows; defer disk verification until the
                // approved write instead of loading the same vault twice.
                ExportTransferResult preview;
                if (format == AstelCsvExportFormat.Firefox)
                    preview = await RunExportWorker((table, tag, token) => PreviewCsvExportCore(table, tag, format, token));
                else
                {
                    if (!(DataMainTable.DataSource is DataTable displayed)) return;
                    preview = new ExportTransferResult
                    {
                        ExportedCount = displayed.Rows.Count,
                        VaultTag = _displayedVaultTag
                    };
                }
                if (!AcceptExportRevision(preview, software_lang)) return;
                if (preview.ExportedCount == 0)
                {
                    string emptyExportKey = format == AstelCsvExportFormat.Firefox
                        ? "hdt_export_firefox_none" : "hdt_export_not_data";
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("DataTransfer", emptyExportKey));
                    return;
                }
                if (preview.SkippedCount > 0)
                {
                    DialogResult skipInvalidRows = TS_MessageBoxEngine.TS_MessageBox(this, 6,
                        string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_firefox_skipped"), preview.SkippedCount));
                    if (skipInvalidRows != DialogResult.Yes || !IsSessionActive) return;
                }

                string destination;
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Title = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_save_location"), Application.ProductName);
                    sfd.Filter = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_save_file_name"), ts_data_backup_extension_csv_name, string.Format("(*{0})|*{1}", ts_data_backup_extension_csv, ts_data_backup_extension_csv));
                    sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    sfd.FileName = $"{Path.GetFileNameWithoutExtension(ts_data_xml_path)}_{DateTime.Now:dd.MM.yyyy_HH_mm}{ts_data_backup_extension_csv}";
                    if (sfd.ShowDialog(this) != DialogResult.OK || !IsSessionActive) return;
                    destination = sfd.FileName;
                }
                DialogResult plaintextWarning = TS_MessageBoxEngine.TS_MessageBox(this, 6,
                    string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_csv_plaintext_warning"), "\n\n", "\n\n", ts_data_backup_extension_csv_name) +
                    "\n\n" + software_lang.TSReadLangs("SecurityMessages", "csv_spreadsheet_warning"));
                if (plaintextWarning != DialogResult.Yes || !IsSessionActive) return;

                // Revalidate the same revision after the dialogs. Stream directly to a
                // restricted temporary file; only publish after successful write/flush.
                ExportTransferResult result = await RunExportWorker((table, tag, token) =>
                    ExportCsvCore(destination, table, preview.VaultTag, format, preview.ExportedCount, preview.SkippedCount, token));
                if (!AcceptExportRevision(result, software_lang)) return;
                ShowExportSuccess(destination, software_lang);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (IsSessionActive && !HandleActiveRevisionError(ex, software_lang))
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_export_failed"), "\n", "\n\n", LocalizedOperationError(ex, software_lang)));
            }
        }
        private sealed class ExportTransferResult
        {
            public int ExportedCount, SkippedCount;
            public bool SnapshotChanged;
            public XDocument Document;
            public DataTable Table;
            public string VaultTag;
        }

        // Called only under VaultOperationLock. The displayed table is read-only and
        // its UI owner is disabled for the entire worker lifetime.
        private static ExportTransferResult PrepareExportRevision(DataTable table, string displayedTag,
            CancellationToken token, out XDocument doc)
        {
            token.ThrowIfCancellationRequested();
            doc = LoadVerifiedVault(ts_data_xml_path);
            string actualTag = doc.Root.Attribute("MAC")?.Value;
            var result = new ExportTransferResult { VaultTag = actualTag };
            bool matches = table != null && !string.IsNullOrEmpty(displayedTag) &&
                StringComparer.Ordinal.Equals(displayedTag, actualTag);
            int index = 0;
            if (matches)
            {
                foreach (XElement row in doc.Root.Elements("Data"))
                {
                    token.ThrowIfCancellationRequested();
                    if (index >= table.Rows.Count || table.Rows[index].RowState == DataRowState.Deleted ||
                        !(table.Rows[index]["ID"] is int id) || id != (int)row.Element("ID"))
                    {
                        matches = false;
                        break;
                    }
                    index++;
                }
                matches = matches && index == table.Rows.Count;
            }
            if (!matches)
            {
                result.SnapshotChanged = true;
                result.Document = doc;
                result.Table = BuildVaultDataTable(doc, token);
            }
            return result;
        }

        // Enumerate existing displayed plaintext without making another list or giant string.
        // The verified revision and unchanged read-only table are required by the caller.
        private static IEnumerable<AstelCsvExportEntry> EnumerateCsvExportEntries(DataTable table, CancellationToken token)
        {
            foreach (DataRow row in table.Rows)
            {
                token.ThrowIfCancellationRequested();
                yield return new AstelCsvExportEntry(
                    (string)row["Service"], (string)row["Url"], (string)row["Email"],
                    (string)row["Password"], (string)row["Note"]);
            }
        }

        private static ExportTransferResult PreviewCsvExportCore(DataTable table, string displayedTag,
            AstelCsvExportFormat format, CancellationToken token)
        {
            lock (VaultOperationLock)
            {
                ExportTransferResult result = PrepareExportRevision(table, displayedTag, token, out _);
                if (result.SnapshotChanged) return result;
                foreach (AstelCsvExportEntry entry in EnumerateCsvExportEntries(table, token))
                {
                    if (AstelCSVExportEngine.CanExportEntry(entry, format)) result.ExportedCount++;
                    else result.SkippedCount++;
                }
                return result;
            }
        }

        private static ExportTransferResult ExportCsvCore(string destination, DataTable table, string displayedTag,
            AstelCsvExportFormat format, int expectedExported, int expectedSkipped, CancellationToken token)
        {
            lock (VaultOperationLock)
            {
                ExportTransferResult result = PrepareExportRevision(table, displayedTag, token, out _);
                if (result.SnapshotChanged) return result;
                if (expectedExported <= 0)
                    throw CreateDataError("invalid_data", "No approved CSV export records.");
                TSAtomicExportCsv(destination, writer =>
                {
                    AstelCsvExportResult written = AstelCSVExportEngine.Write(
                        EnumerateCsvExportEntries(table, token), format, writer, token);
                    // The approval covered the preview counts. Never replace an existing
                    // destination if the records or filtering changed during preparation.
                    if (written.ExportedCount != expectedExported || written.SkippedCount != expectedSkipped)
                        throw CreateDataError("invalid_data", "CSV export counts changed after preview.");
                    result.ExportedCount = written.ExportedCount;
                    result.SkippedCount = written.SkippedCount;
                }, token);
                return result;
            }
        }

        private static ExportTransferResult ExportAstelCore(string destination, DataTable table, string displayedTag,
            CancellationToken token)
        {
            lock (VaultOperationLock)
            {
                ExportTransferResult result = PrepareExportRevision(table, displayedTag, token, out XDocument doc);
                if (result.SnapshotChanged) return result;
                result.ExportedCount = table.Rows.Count;
                if (result.ExportedCount == 0) return result;
                TSXmlAtomicExportAuthenticatedSnapshot(doc, destination, token);
                return result;
            }
        }

        private async Task<ExportTransferResult> RunExportWorker(
            Func<DataTable, string, CancellationToken, ExportTransferResult> work)
        {
            if (!TryBeginFileTransfer(out CancellationTokenSource cancellation, out bool originalEnabled, out string displayedTag))
                return null;
            try
            {
                var language = new TSGetLangs(lang_path);
                var table = (DataTable)DataMainTable.DataSource;
                Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + language.TSReadLangs("AstelHome", "ah_load");
                return await Task.Run(() => work(table, displayedTag, cancellation.Token), cancellation.Token);
            }
            finally { EndFileTransfer(cancellation, originalEnabled); }
        }

        private bool AcceptExportRevision(ExportTransferResult result, TSGetLangs language)
        {
            if (result == null) return false;
            if (result.SnapshotChanged)
            {
                if (IsSessionActive)
                {
                    BindPreparedVault(result.Document, result.Table);
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, language.TSReadLangs("SecurityMessages", "vault_snapshot_changed"));
                }
                else if (result.Table != null)
                {
                    result.Table.Clear();
                    result.Table.Dispose();
                }
                return false;
            }
            return IsSessionActive;
        }

        private void ShowExportSuccess(string destination, TSGetLangs language)
        {
            if (!IsSessionActive) return;
            DialogResult openExport = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                string.Format(language.TSReadLangs("DataTransfer", "hdt_export_success"), "\n\n", destination, "\n\n"));
            if (openExport == DialogResult.Yes && IsSessionActive)
            {
                string exportFileExplorer = $"/select, \"{Path.GetFullPath(destination)}\"";
                Process.Start(new ProcessStartInfo("explorer.exe", exportFileExplorer) { UseShellExecute = true });
            }
        }

        private bool BackupDataCount()
        {
            return DataMainTable.Rows.Count > 0;
        }
        // Consistent credential identity: service ignoring case, exact username and URL.
        // Exact duplicates also require equal password and note. Change dates are metadata.
        private enum CredentialMatch { New, Duplicate, Conflict }

        private sealed class CredentialIdentityComparer : IEqualityComparer<(string Service, string Email, string Url)>
        {
            public bool Equals((string Service, string Email, string Url) x, (string Service, string Email, string Url) y)
            {
                return StringComparer.OrdinalIgnoreCase.Equals(x.Service, y.Service) &&
                       StringComparer.Ordinal.Equals(x.Email, y.Email) &&
                       StringComparer.Ordinal.Equals(x.Url, y.Url);
            }
            public int GetHashCode((string Service, string Email, string Url) key)
            {
                unchecked
                {
                    int hash = StringComparer.OrdinalIgnoreCase.GetHashCode(key.Service ?? "");
                    hash = hash * 397 ^ StringComparer.Ordinal.GetHashCode(key.Email ?? "");
                    return hash * 397 ^ StringComparer.Ordinal.GetHashCode(key.Url ?? "");
                }
            }
        }

        private static string CredentialConflictMessage()
        {
            return new TSGetLangs(lang_path).TSReadLangs("SecurityMessages", "credential_conflict");
        }

        private sealed class CredentialIndex
        {
            private readonly Dictionary<(string Service, string Email, string Url), List<(string Password, string Note)>> entries =
                new Dictionary<(string Service, string Email, string Url), List<(string Password, string Note)>>(new CredentialIdentityComparer());

            public void AddExisting(string service, string email, string url, string password, string note)
            {
                var identity = (service, email, url);
                if (!entries.TryGetValue(identity, out var payloads))
                {
                    payloads = new List<(string Password, string Note)>();
                    entries.Add(identity, payloads);
                }
                if (!payloads.Any(p => StringComparer.Ordinal.Equals(p.Password, password) && StringComparer.Ordinal.Equals(p.Note, note)))
                    payloads.Add((password, note));
            }

            public CredentialMatch Classify(string service, string email, string url, string password, string note)
            {
                if (!entries.TryGetValue((service, email, url), out var payloads))
                    return CredentialMatch.New;
                if (payloads.Any(p => !StringComparer.Ordinal.Equals(p.Password, password) || !StringComparer.Ordinal.Equals(p.Note, note)))
                    return CredentialMatch.Conflict;
                return CredentialMatch.Duplicate;
            }

            public bool TryAddIncoming(string service, string email, string url, string password, string note)
            {
                CredentialMatch match = Classify(service, email, url, password, note);
                if (match == CredentialMatch.Conflict)
                    throw CreateDataError("credential_conflict", "A credential with the same service, username and URL has a different password or note. The operation was canceled; the vault was not changed.");
                if (match == CredentialMatch.Duplicate) return false;
                AddExisting(service, email, url, password, note);
                return true;
            }
        }

        // Use the already decrypted, read-only display only for its freshly verified revision.
        private static CredentialMatch ClassifyDisplayedCredential(DataTable table, int? excludedId,
            string service, string email, string url, string password, string note)
        {
            var comparer = new CredentialIdentityComparer();
            var target = (service, email, url);
            CredentialMatch match = CredentialMatch.New;
            foreach (DataRow row in table.Rows)
            {
                if (excludedId.HasValue && (int)row["ID"] == excludedId.Value) continue;
                if (!comparer.Equals(target, ((string)row["Service"], (string)row["Email"], (string)row["Url"])))
                    continue;
                if (!StringComparer.Ordinal.Equals((string)row["Password"], password) ||
                    !StringComparer.Ordinal.Equals((string)row["Note"], note))
                    return CredentialMatch.Conflict;
                match = CredentialMatch.Duplicate;
            }
            return match;
        }

        private static CredentialIndex ReadCredentialIndexCancellable(XDocument doc, int? excludedId, CancellationToken token)
        {
            var index = new CredentialIndex();
            foreach (XElement row in doc.Root.Elements("Data"))
            {
                token.ThrowIfCancellationRequested();
                if (excludedId.HasValue && (int)row.Element("ID") == excludedId.Value) continue;
                index.AddExisting(
                    TS_AES_Encryption.TS_AES_Decrypt(row.Element("Service").Value),
                    TS_AES_Encryption.TS_AES_Decrypt(row.Element("Email").Value),
                    TS_AES_Encryption.TS_AES_Decrypt(row.Element("Url").Value),
                    TS_AES_Encryption.TS_AES_Decrypt(row.Element("Password").Value),
                    TS_AES_Encryption.TS_AES_Decrypt(row.Element("Note").Value));
            }
            return index;
        }

        private static void RequireValidOverwrite(bool mergeData, int invalidRowCount)
        {
            if (!mergeData && invalidRowCount > 0)
                throw CreateDataError("csv_invalid_overwrite", string.Format("The CSV contains {0} invalid row(s). Overwrite was canceled; the existing vault was not changed.", invalidRowCount), invalidRowCount);
        }

        // Strict row-aware CSV parser: preserve literal field contents and reject malformed quoting.
        private const long MaxCsvFileBytes = 16L * 1024 * 1024;
        private const int MaxCsvRecords = 50000;
        private const int MaxCsvColumns = 128;
        private const int MaxCsvFieldCharacters = 256 * 1024;

        private static List<string[]> ParseCsvFileBounded(string filePath, CancellationToken token)
        {
            var records = new List<string[]>();
            var fields = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            bool afterQuote = false;
            bool fieldStarted = false;
            void AppendField(char value)
            {
                if (field.Length >= MaxCsvFieldCharacters)
                    throw CreateDataError("csv_limits_exceeded", "CSV field size limit exceeded.");
                field.Append(value);
            }
            void EndField()
            {
                if (fields.Count >= MaxCsvColumns)
                    throw CreateDataError("csv_limits_exceeded", "CSV column limit exceeded.");
                fields.Add(field.ToString());
                field.Clear();
                fieldStarted = false;
                afterQuote = false;
            }
            void EndRecord()
            {
                if (!fieldStarted && !afterQuote && field.Length == 0 && fields.Count == 0)
                    return;
                EndField();
                if (records.Count >= MaxCsvRecords)
                    throw CreateDataError("csv_limits_exceeded", "CSV row limit exceeded.");
                records.Add(fields.ToArray());
                fields.Clear();
            }
            token.ThrowIfCancellationRequested();
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length > MaxCsvFileBytes)
                    throw CreateDataError("csv_limits_exceeded", "CSV file size limit exceeded.");
                using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), true))
                {
                    int next;
                    int charsSinceCancellation = 0;
                    while ((next = reader.Read()) >= 0)
                    {
                        if ((++charsSinceCancellation & 4095) == 0) token.ThrowIfCancellationRequested();
                        char c = (char)next;
                        if (inQuotes)
                        {
                            if (c == '"')
                            {
                                if (reader.Peek() == '"')
                                {
                                    reader.Read();
                                    AppendField('"');
                                }
                                else
                                {
                                    inQuotes = false;
                                    afterQuote = true;
                                }
                            }
                            else AppendField(c);
                            continue;
                        }
                        if (afterQuote && c != ',' && c != '\r' && c != '\n')
                            throw CreateDataError("csv_after_quote", "Unexpected text after a quoted CSV field.");
                        if (c == ',')
                        {
                            EndField();
                        }
                        else if (c == '\r' || c == '\n')
                        {
                            if (c == '\r' && reader.Peek() == '\n') reader.Read();
                            EndRecord();
                        }
                        else if (c == '"')
                        {
                            if (fieldStarted)
                                throw CreateDataError("csv_unexpected_quote", "Unexpected quote in an unquoted CSV field.");
                            fieldStarted = true;
                            inQuotes = true;
                        }
                        else
                        {
                            fieldStarted = true;
                            AppendField(c);
                        }
                    }
                }
            }
            token.ThrowIfCancellationRequested();
            if (inQuotes) throw CreateDataError("csv_unclosed_quote", "A quoted CSV field was not closed.");
            EndRecord();
            return records;
        }
        private static string NormalizeCsvHeader(string value)
        {
            return (value ?? string.Empty).Trim().TrimStart('\uFEFF').Trim().ToLowerInvariant().Replace("_", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty);
        }
        private static readonly string[] CsvServiceHeaders = { "name", "service", "title", "sitename" };
        private static readonly string[] CsvUrlHeaders = { "url", "hostname", "website", "origin" };
        private static readonly string[] CsvEmailHeaders = { "username", "user", "email", "login", "userid" };
        private static readonly string[] CsvPasswordHeaders = { "password", "pass" };
        private static readonly string[] CsvNoteHeaders = { "note", "notes", "comment", "comments" };

        private static int FindCsvColumn(string[] header, params string[] names)
        {
            int found = -1;
            for (int i = 0; i < header.Length; i++)
            {
                string normalized = NormalizeCsvHeader(header[i]);
                if (!names.Contains(normalized, StringComparer.Ordinal)) continue;
                if (found >= 0)
                    throw CreateDataError("csv_header_invalid", "Duplicate semantic CSV header.");
                found = i;
            }
            return found;
        }

        private static bool IsPositionalCsvRecord(string[] values)
        {
            if (values.Length != 4 && values.Length != 5) return false;
            // A real URL establishes the positional data layout even if other literal values
            // happen to equal words such as 'password', 'username', 'url' or 'comment'.
            if (Uri.TryCreate(values[1], UriKind.Absolute, out _)) return true;
            if (!string.IsNullOrEmpty(values[1])) return false;

            // Empty URLs are valid. An all-label row in that position is ambiguous, so
            // treat it as a header candidate rather than silently importing header labels.
            int nonEmpty = 0, labels = 0;
            foreach (string value in values)
            {
                string normalized = NormalizeCsvHeader(value);
                if (normalized.Length == 0) continue;
                nonEmpty++;
                if (CsvServiceHeaders.Contains(normalized) || CsvUrlHeaders.Contains(normalized) ||
                    CsvEmailHeaders.Contains(normalized) || CsvPasswordHeaders.Contains(normalized) ||
                    CsvNoteHeaders.Contains(normalized)) labels++;
            }
            return labels < 3 || labels != nonEmpty;
        }

        // IMPORT
        // ==========================================================================================
        private void AstelImportDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                ofd.Title = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_location"), Application.ProductName, ts_data_backup_extension_astel);
                ofd.Filter = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_file_name"), Application.ProductName, string.Format("(*{0})|*{1}", ts_data_backup_extension_astel, ts_data_backup_extension_astel));
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (ofd.ShowDialog(this) == DialogResult.OK && IsSessionActive)
                {
                    bool mergeData = false;
                    if (DataMainTable.Rows.Count > 0)
                    {
                        DialogResult result = TS_MessageBoxEngine.TS_MessageBox(this, 11, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_merge_question"), "\n\n", "\n\n"));
                        if (!IsSessionActive || (result != DialogResult.Yes && result != DialogResult.No))
                        {
                            return;
                        }
                        mergeData = (result == DialogResult.Yes);
                        if (!mergeData && !ConfirmImportOverwrite())
                        {
                            return;
                        }
                    }
                    ImportAstelFromFile(ofd.FileName, mergeData);
                }
            }
        }
        // CSV IMPORT
        // ==========================================================================================
        private void CSVImportDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                ofd.Title = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_location"), Application.ProductName, ts_data_backup_extension_csv);
                ofd.Filter = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_file_name"), ts_data_backup_extension_csv_name, string.Format("(*{0})|*{1}", ts_data_backup_extension_csv, ts_data_backup_extension_csv));
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (ofd.ShowDialog(this) == DialogResult.OK && IsSessionActive)
                {
                    bool mergeData = false;
                    if (DataMainTable.Rows.Count > 0)
                    {
                        DialogResult result = TS_MessageBoxEngine.TS_MessageBox(this, 11, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_merge_question"), "\n\n", "\n\n"));
                        if (!IsSessionActive || (result != DialogResult.Yes && result != DialogResult.No))
                        {
                            return;
                        }
                        mergeData = (result == DialogResult.Yes);
                        if (!mergeData && !ConfirmImportOverwrite())
                        {
                            return;
                        }
                    }
                    ImportCSVFromFile(DataMainTable, ofd.FileName, mergeData);
                }
            }
        }
        // IMPORT ASTEL
        // ==========================================================================================
        // OVERWRITE CONFIRMATION
        private bool ConfirmImportOverwrite()
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            DialogResult confirm = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_overwrite_confirm"), DataMainTable.Rows.Count));
            return IsSessionActive && confirm == DialogResult.Yes;
        }
        private async void ImportAstelFromFile(string filePath, bool mergeData)
        {
            if (!IsSessionActive || _csvImportCts != null) return;
            var language = new TSGetLangs(lang_path);
            byte[] sourceKey = null;
            try
            {
                if (string.Equals(Path.GetFullPath(filePath), Path.GetFullPath(ts_data_xml_path), StringComparison.OrdinalIgnoreCase))
                    throw CreateDataError("source_active_vault", "The source is the active vault.");

                XDocument sourceDoc;
                using (var prompt = new AstelPasswordPrompt(filePath))
                {
                    DialogResult result = prompt.ShowDialog(this);
                    sourceKey = prompt.SourceKey;
                    sourceDoc = prompt.SourceDocument;
                    if (result != DialogResult.OK || !IsSessionActive) return;
                }
                if (sourceKey == null || sourceDoc == null)
                    throw CreateDataError("source_not_unlocked", "The source vault was not unlocked.");

                await ImportAstelPreparedAsync(sourceDoc, sourceKey, mergeData);
            }
            catch (Exception ex)
            {
                if (IsSessionActive && !HandleActiveRevisionError(ex, language))
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(language.TSReadLangs("DataTransfer", "hdt_import_failed"), "\n", "\n\n", LocalizedOperationError(ex, language)));
            }
            finally
            {
                if (sourceKey != null) Array.Clear(sourceKey, 0, sourceKey.Length);
            }
        }

        private sealed class AstelImportResult
        {
            public int AddedCount, SkippedCount;
            public bool Empty, SnapshotChanged;
            public XDocument Document;
            public DataTable Table;
        }

        // The source snapshot is owned by this transfer. Never switch the live key until
        // after the replacement file is durably committed.
        private static AstelImportResult ImportAstelCore(XDocument sourceDoc, byte[] sourceKey, bool mergeData, string displayedTag, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            lock (VaultOperationLock)
            {
                token.ThrowIfCancellationRequested();
                if (!VerifyVault(sourceDoc, sourceKey))
                    throw CreateDataError("source_vault_authentication_failed", "The source vault failed authentication.");
                token.ThrowIfCancellationRequested();
                var result = new AstelImportResult();
                XDocument currentDoc = LoadVerifiedVault(ts_data_xml_path);
                if (!StringComparer.Ordinal.Equals(displayedTag, currentDoc.Root.Attribute("MAC")?.Value))
                {
                    result.SnapshotChanged = true;
                    result.Document = currentDoc;
                    result.Table = BuildVaultDataTable(currentDoc, token);
                    return result;
                }
                if (!sourceDoc.Root.Elements("Data").Any())
                {
                    result.Empty = true;
                    return result;
                }

                DataTable sourceTable = null, currentTable = null;
                try
                {
                    // Decrypt and validate all six fields exactly once, including skipped duplicates.
                    sourceTable = TS_AES_Encryption.WithTempKey(sourceKey, () => BuildVaultDataTable(sourceDoc, token));
                    token.ThrowIfCancellationRequested();
                    var index = new CredentialIndex();
                    if (mergeData)
                    {
                        currentTable = BuildVaultDataTable(currentDoc, token);
                        foreach (DataRow row in currentTable.Rows)
                        {
                            token.ThrowIfCancellationRequested();
                            index.AddExisting((string)row["Service"], (string)row["Email"], (string)row["Url"], (string)row["Password"], (string)row["Note"]);
                        }

                        int lastId = currentDoc.Root.Elements("Data").Select(d => (int)d.Element("ID")).DefaultIfEmpty(0).Max();
                        foreach (DataRow row in sourceTable.Rows)
                        {
                            token.ThrowIfCancellationRequested();
                            if (!index.TryAddIncoming((string)row["Service"], (string)row["Email"], (string)row["Url"], (string)row["Password"], (string)row["Note"]))
                            {
                                result.SkippedCount++;
                                continue;
                            }

                            int id = checked(++lastId);
                            object[] values = row.ItemArray;
                            values[0] = id;
                            var encrypted = new XElement("Data", new XElement("ID", id));
                            for (int i = 0; i < DisplayFields.Length; i++)
                                encrypted.Add(new XElement(DisplayFields[i], TS_AES_Encryption.TS_AES_Encrypt((string)values[i + 1])));
                            currentDoc.Root.Add(encrypted);
                            currentTable.Rows.Add(values);
                            result.AddedCount++;
                        }
                        if (result.AddedCount > 0)
                        {
                            currentTable.AcceptChanges();
                            token.ThrowIfCancellationRequested();
                            TSXmlAtomicSave(currentDoc, ts_data_xml_path);
                            result.Document = currentDoc;
                            result.Table = currentTable;
                            currentTable = null;
                        }
                    }
                    else
                    {
                        // All conflicts and bad fields must fail before any backup or replacement.
                        var duplicates = new HashSet<int>();
                        foreach (DataRow row in sourceTable.Rows)
                        {
                            token.ThrowIfCancellationRequested();
                            if (!index.TryAddIncoming((string)row["Service"], (string)row["Email"], (string)row["Url"], (string)row["Password"], (string)row["Note"]))
                            {
                                duplicates.Add((int)row["ID"]);
                                result.SkippedCount++;
                            }
                        }
                        foreach (XElement row in sourceDoc.Root.Elements("Data").Where(x => duplicates.Contains((int)x.Element("ID"))).ToList())
                        {
                            token.ThrowIfCancellationRequested();
                            row.Remove();
                        }
                        foreach (DataRow row in sourceTable.Rows.Cast<DataRow>().Where(x => duplicates.Contains((int)x["ID"])).ToArray())
                        {
                            token.ThrowIfCancellationRequested();
                            sourceTable.Rows.Remove(row);
                        }
                        result.AddedCount = sourceTable.Rows.Count;
                        sourceTable.AcceptChanges();
                        sourceDoc.Root.SetAttributeValue("SV", TS_VersionEngine.TS_SoftwareVersion(1));
                        token.ThrowIfCancellationRequested();
                        CreateDefensiveBackup(currentDoc);
                        token.ThrowIfCancellationRequested();
                        // The explicitly confirmed restore replaces the trusted active revision,
                        // not an ordinary edit of the incoming source revision.
                        TSXmlAtomicRestoreVault(sourceDoc, ts_data_xml_path, sourceKey, GetVaultRevisionTag(currentDoc));
                        // Never observe cancellation between a successful durable save and key publication.
                        TS_AES_Encryption.SetKey(sourceKey);
                        result.Document = sourceDoc;
                        result.Table = sourceTable;
                        sourceTable = null;
                    }
                    return result;
                }
                finally
                {
                    if (sourceTable != null) { sourceTable.Clear(); sourceTable.Dispose(); }
                    if (currentTable != null) { currentTable.Clear(); currentTable.Dispose(); }
                }
            }
        }

        // Shared file-transfer lifecycle: while a worker owns vault data, close/lock will
        // request cancellation and wait before clearing the session key.
        private bool TryBeginFileTransfer(out CancellationTokenSource cancellation, out bool originalEnabled, out string displayedTag)
        {
            cancellation = null;
            originalEnabled = Enabled;
            displayedTag = _displayedVaultTag;
            if (!IsSessionActive || _csvImportCts != null || !(DataMainTable.DataSource is DataTable)) return false;
            cancellation = new CancellationTokenSource();
            _csvImportCts = cancellation;
            _csvLockRequested = false;
            _csvCloseRequested = false;
            Enabled = false;
            return true;
        }
        private void EndFileTransfer(CancellationTokenSource cancellation, bool originalEnabled)
        {
            _csvImportCts = null;
            cancellation.Dispose();
            if (CanCloseSession)
            {
                if (IsLockPending || _csvLockRequested) AutoLock();
                else
                {
                    Enabled = originalEnabled;
                    Text = TS_VersionEngine.TS_SoftwareVersion(0);
                    if (_csvCloseRequested) Close();
                }
            }
        }

        // Owns and clears the caller's source key, including cancellation before work starts.
        private async Task ImportAstelPreparedAsync(XDocument sourceDoc, byte[] sourceKey, bool mergeData)
        {
            CancellationTokenSource cancellation = null;
            bool originalEnabled = false;
            AstelImportResult result = null;
            try
            {
                if (!TryBeginFileTransfer(out cancellation, out originalEnabled, out string displayedTag)) return;
                var language = new TSGetLangs(lang_path);
                Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + language.TSReadLangs("AstelHome", "ah_load");
                result = await Task.Run(() => ImportAstelCore(sourceDoc, sourceKey, mergeData, displayedTag, cancellation.Token), cancellation.Token);
                if (_csvLockRequested || _csvCloseRequested || !IsSessionActive) return;
                if (result.Table != null)
                {
                    try { BindPreparedVault(result.Document, result.Table); }
                    catch
                    {
                        // A committed replacement that cannot bind must require fresh login.
                        _csvLockRequested = true;
                        throw;
                    }
                }
                if (result.SnapshotChanged)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, language.TSReadLangs("SecurityMessages", "vault_snapshot_changed"));
                    return;
                }
                string message = result.Empty ? language.TSReadLangs("DataTransfer", "hdt_import_no_data")
                    : result.AddedCount == 0 ? language.TSReadLangs("DataTransfer", "hdt_import_duplicate_data")
                    : string.Format(language.TSReadLangs("DataTransfer", "hdt_import_success"), "\n\n", result.AddedCount, "\n", result.SkippedCount);
                TS_MessageBoxEngine.TS_MessageBox(this, result.AddedCount == 0 ? 2 : 1, message);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!_csvCloseRequested && IsSessionActive)
                {
                    var language = new TSGetLangs(lang_path);
                    if (!HandleActiveRevisionError(ex, language))
                        TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(language.TSReadLangs("DataTransfer", "hdt_import_failed"), "\n", "\n\n", LocalizedOperationError(ex, language)));
                }
            }
            finally
            {
                if (sourceKey != null) Array.Clear(sourceKey, 0, sourceKey.Length);
                if (result?.Table != null && !ReferenceEquals(DataMainTable.DataSource, result.Table))
                {
                    result.Table.Clear();
                    result.Table.Dispose();
                }
                if (cancellation != null) EndFileTransfer(cancellation, originalEnabled);
            }
        }
        // IMPORT CSV
        // ==========================================================================================
        private sealed class CsvImportResult
        {
            public int AddedCount, SkippedCount, InvalidRowCount, TotalDataRows;
            public bool Empty, SnapshotChanged;
            public XDocument Document;
            public DataTable Table;
        }

        private static CsvImportResult ImportCsvCore(string filePath, bool mergeData, string displayedTag, CancellationToken token)
        {
            var result = new CsvImportResult();
            int addedCount = 0, skippedCount = 0, invalidRowCount = 0;
            // Row-aware parse
            List<string[]> records = ParseCsvFileBounded(filePath, token);
            if (records.Count == 0)
            {
                result.Empty = true;
                return result;
            }
            // Browser exports use different column orders. Map recognized headers first,
            // while retaining the original positional format for older/headerless files.
            string[] header = records[0];
            int serviceColumn, urlColumn, emailColumn, passwordColumn, noteColumn;
            bool hasRecognizedHeader = !IsPositionalCsvRecord(header);
            // A blank positional URL with only header aliases cannot be distinguished
            // reliably from an incomplete header. Never discard its first row silently.
            if (hasRecognizedHeader && (header.Length == 4 || header.Length == 5) && string.IsNullOrEmpty(header[1]))
                throw CreateDataError("csv_header_invalid", "Ambiguous header or first CSV record with blank URL.");
            if (!hasRecognizedHeader)
            {
                serviceColumn = 0;
                urlColumn = 1;
                emailColumn = 2;
                passwordColumn = 3;
                noteColumn = header.Length == 5 ? 4 : -1;
            }
            else
            {
                serviceColumn = FindCsvColumn(header, CsvServiceHeaders);
                urlColumn = FindCsvColumn(header, CsvUrlHeaders);
                emailColumn = FindCsvColumn(header, CsvEmailHeaders);
                passwordColumn = FindCsvColumn(header, CsvPasswordHeaders);
                noteColumn = FindCsvColumn(header, CsvNoteHeaders);
                if (urlColumn < 0 || passwordColumn < 0)
                {
                    if (serviceColumn >= 0 || urlColumn >= 0 || emailColumn >= 0 || passwordColumn >= 0 || noteColumn >= 0)
                        throw CreateDataError("csv_header_invalid", "CSV header is incomplete or unsupported.");
                    if (header.Length != 4 && header.Length != 5)
                        throw CreateDataError("csv_headerless_columns", "Headerless CSV must have four or five fields per row.");
                    throw CreateDataError("csv_header_or_url_invalid", "Unrecognized CSV header or invalid positional URL.");
                }
            }
            int firstDataRow = hasRecognizedHeader ? 1 : 0;
            if (records.Count == firstDataRow)
            {
                result.Empty = true;
                return result;
            }
            // VALIDATE BEFORE TOUCHING THE VAULT
            var validRows = new List<(string Service, string Url, string Email, string Password, string Note, string PassChangeDate)>();
            foreach (string[] values in records.Skip(firstDataRow))
            {
                token.ThrowIfCancellationRequested();
                if (values.Length != header.Length)
                {
                    invalidRowCount++;
                    continue;
                }
                string __url = values[urlColumn];
                string __service = serviceColumn >= 0 ? values[serviceColumn] : "";
                // Only formats without a service column (such as Firefox) infer the host.
                // An explicit blank service or URL in Astel's own format must round-trip exactly.
                if (serviceColumn < 0 && Uri.TryCreate(__url, UriKind.Absolute, out Uri parsedUrl))
                    __service = parsedUrl.Host;
                string __email = emailColumn >= 0 && emailColumn < values.Length ? values[emailColumn] : "";
                string __password = values[passwordColumn];
                string __note = noteColumn >= 0 && noteColumn < values.Length ? values[noteColumn] : "";
                string __passChangeDate = DateTime.Now.ToString("dd.MM.yyyy - HH:mm");
                if (string.IsNullOrEmpty(__password))
                {
                    invalidRowCount++;
                    continue;
                }
                validRows.Add((__service, __url, __email, __password, __note, __passChangeDate));
            }
            int totalDataRows = records.Count - firstDataRow;
            RequireValidOverwrite(mergeData, invalidRowCount);
            result.TotalDataRows = totalDataRows;
            result.InvalidRowCount = invalidRowCount;
            if (validRows.Count == 0) return result;
            token.ThrowIfCancellationRequested();
            lock (VaultOperationLock)
            {
                var ts_xDoc = LoadVerifiedVault(ts_data_xml_path);
                if (!StringComparer.Ordinal.Equals(displayedTag, ts_xDoc.Root.Attribute("MAC")?.Value))
                {
                    result.SnapshotChanged = true;
                    result.Document = ts_xDoc;
                    result.Table = BuildVaultDataTable(ts_xDoc, token);
                    return result;
                }
                var ts_xml_root = ts_xDoc.Element("Datas");
                string existingSV = ts_xml_root.Attribute("SV")?.Value;
                var existingKeys = mergeData ? ReadCredentialIndexCancellable(ts_xDoc, null, token) : new CredentialIndex();
                var acceptedRows = new List<(string Service, string Url, string Email, string Password, string Note, string PassChangeDate)>();
                foreach (var entry in validRows)
                {
                    token.ThrowIfCancellationRequested();
                    if (existingKeys.TryAddIncoming(entry.Service, entry.Email, entry.Url, entry.Password, entry.Note))
                        acceptedRows.Add(entry);
                    else
                        skippedCount++;
                }
                // All conflicts were checked above. An overwrite cannot proceed if its backup fails.
                if (!mergeData)
                {
                    token.ThrowIfCancellationRequested();
                    CreateDefensiveBackup(ts_xDoc);
                    ts_xml_root.Elements("Data").Remove();
                }
                int nextId = mergeData
                    ? checked(ts_xml_root.Elements("Data").Select(row => (int)row.Element("ID")).DefaultIfEmpty(0).Max() + 1)
                    : 1;
                foreach (var (Service, Url, Email, Password, Note, PassChangeDate) in acceptedRows)
                {
                    token.ThrowIfCancellationRequested();
                    ts_xml_root.Add(
                        new XElement("Data",
                            new XElement("ID", nextId),
                            new XElement("Service", TS_AES_Encryption.TS_AES_Encrypt(Service)),
                            new XElement("Email", TS_AES_Encryption.TS_AES_Encrypt(Email)),
                            new XElement("Password", TS_AES_Encryption.TS_AES_Encrypt(Password)),
                            new XElement("Url", TS_AES_Encryption.TS_AES_Encrypt(Url)),
                            new XElement("Note", TS_AES_Encryption.TS_AES_Encrypt(Note)),
                            new XElement("PassChangeDate", TS_AES_Encryption.TS_AES_Encrypt(PassChangeDate))
                        )
                    );
                    nextId = checked(nextId + 1);
                    addedCount++;
                }
                if (!string.IsNullOrEmpty(existingSV))
                    ts_xml_root.SetAttributeValue("SV", existingSV);
                if (addedCount > 0)
                {
                    DataTable table = BuildVaultDataTable(ts_xDoc, token);
                    try
                    {
                        token.ThrowIfCancellationRequested();
                        TSXmlAtomicSave(ts_xDoc, ts_data_xml_path);
                        result.Document = ts_xDoc;
                        result.Table = table;
                    }
                    catch
                    {
                        table.Clear();
                        table.Dispose();
                        throw;
                    }
                }
                result.AddedCount = addedCount;
                result.SkippedCount = skippedCount;
                return result;
            }
        }

        private async void ImportCSVFromFile(DataGridView dgv, string filePath, bool mergeData)
        {
            if (!(dgv.DataSource is DataTable) || !TryBeginFileTransfer(out CancellationTokenSource cancellation, out bool originalEnabled, out string displayedTag)) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + software_lang.TSReadLangs("AstelHome", "ah_load");
                CsvImportResult result = await Task.Run(() => ImportCsvCore(filePath, mergeData, displayedTag, cancellation.Token), cancellation.Token);
                if (_csvLockRequested || _csvCloseRequested || !IsSessionActive)
                {
                    if (result.Table != null) { result.Table.Clear(); result.Table.Dispose(); }
                    return;
                }
                if (result.Table != null)
                    BindPreparedVault(result.Document, result.Table);
                if (result.SnapshotChanged)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("SecurityMessages", "vault_snapshot_changed"));
                    return;
                }
                if (result.Empty)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_empty_file"), ts_data_backup_extension_csv_name));
                    return;
                }
                int addedCount = result.AddedCount, skippedCount = result.SkippedCount;
                int invalidRowCount = result.InvalidRowCount, totalDataRows = result.TotalDataRows;
                if (invalidRowCount == totalDataRows && totalDataRows > 0)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_all_rows_invalid"), totalDataRows, "\n\n", "\n\n", ts_data_backup_extension_csv_name));
                    return;
                }
                string inf_message;
                int inf_messageType = 1;
                if (addedCount == 0 && totalDataRows > 0)
                {
                    if (skippedCount > 0)
                    {
                        inf_message = software_lang.TSReadLangs("DataTransfer", "hdt_import_duplicate_data");
                        inf_messageType = 2;
                    }
                    else
                    {
                        inf_message = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_no_data_added"), ts_data_backup_extension_csv_name);
                        inf_messageType = 2;
                    }
                }
                else if (addedCount > 0)
                {
                    if (!mergeData)
                    {
                        inf_message = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_overwrite_success"), addedCount, "\n\n", ts_data_backup_extension_csv_name);
                        if (skippedCount > 0)
                            inf_message += "\n\n" + string.Format(software_lang.TSReadLangs("SecurityMessages", "csv_exact_duplicates_skipped"), skippedCount);
                    }
                    else
                    {
                        if (invalidRowCount > 0)
                        {
                            inf_message = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_success_with_invalid"), addedCount, "\n\n", skippedCount, "\n\n", invalidRowCount, ts_data_backup_extension_csv_name);
                        }
                        else
                        {
                            inf_message = string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_success"), "\n\n", addedCount, "\n", skippedCount);
                        }
                    }
                }
                else
                {
                    inf_message = software_lang.TSReadLangs("DataTransfer", "hdt_import_no_changes");
                    inf_messageType = 1;
                }
                TS_MessageBoxEngine.TS_MessageBox(this, inf_messageType, inf_message);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!_csvLockRequested && !_csvCloseRequested && IsSessionActive &&
                    !HandleActiveRevisionError(ex, software_lang))
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_failed"), "\n", "\n\n", LocalizedOperationError(ex, software_lang)));
            }
            finally
            {
                EndFileTransfer(cancellation, originalEnabled);
            }
        }
        // DRAG & DROP IMPORT DATA FEATURE
        // ======================================================================================================
        private void Astel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] astel_file = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (astel_file.Length == 1 && !Directory.Exists(astel_file[0]))
                {
                    string ext = Path.GetExtension(astel_file[0]).ToLower();
                    if (ext == ts_data_backup_extension_astel || ext == ts_data_backup_extension_csv)
                    {
                        e.Effect = DragDropEffects.Copy;
                        return;
                    }
                }
            }
            e.Effect = DragDropEffects.None;
        }
        private void Astel_DragDrop(object sender, DragEventArgs e)
        {
            if (!IsSessionActive || _csvImportCts != null || !e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            var astel_file = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (astel_file.Length != 1) return;
            string ext = Path.GetExtension(astel_file[0]).ToLower();
            bool mergeData = false;
            if (DataMainTable.Rows.Count > 0)
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                DialogResult result = TS_MessageBoxEngine.TS_MessageBox(this, 11, string.Format(software_lang.TSReadLangs("DataTransfer", "hdt_import_merge_question"), "\n\n", "\n\n"));
                if (!IsSessionActive || (result != DialogResult.Yes && result != DialogResult.No))
                {
                    return;
                }
                mergeData = (result == DialogResult.Yes);
                if (!mergeData && !ConfirmImportOverwrite())
                {
                    return;
                }
            }
            if (ext == ts_data_backup_extension_astel)
            {
                ImportAstelFromFile(astel_file[0], mergeData);
            }
            else if (ext == ts_data_backup_extension_csv)
            {
                ImportCSVFromFile(DataMainTable, astel_file[0], mergeData);
            }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey) where T : Form, new()
        {
            if (!IsSessionActive) return;
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (Application.OpenForms[formName] == null)
                {
                    var tool = new T { Name = formName };
                    tool.Show(this);
                }
                else
                {
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized)
                    {
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }
            catch (Exception) { }
        }
        // CHANGE PASSWORD
        // ======================================================================================================
        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!IsSessionActive) return;
            using (var dialog = new AstelChangePassword())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || !IsSessionActive) return;
                try { AstelLoadXMLData(); }
                catch (Exception ex)
                {
                    var language = new TSGetLangs(lang_path);
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, LocalizedOperationError(ex, language));
                    AutoLock();
                }
            }
        }
        // PASSWORD GENERATOR
        // ======================================================================================================
        private void PasswordGeneratorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<AstelPasswordGenerator>("astel_password_generator", "header_menu_pass_gen");
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception) { }
        }
        // ABOUT PAGE
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<AstelAbout>("astel_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void StopAutoBackup()
        {
            var cancellation = cts;
            var pending = auto_backup;
            cts = null;
            auto_backup = null;
            if (cancellation == null) return;
            cancellation.Cancel();
            if (pending == null || pending.IsCompleted)
                cancellation.Dispose();
            else
                _ = pending.ContinueWith(_ => cancellation.Dispose(), TaskScheduler.Default);
        }
        private void Astel_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsLockPending && !_autoLocking)
            {
                if (DeferSessionLockIfBusy()) { e.Cancel = true; return; }
                _autoLocking = true;
                _idleTimer.Stop();
            }
            if (_csvImportCts != null)
            {
                e.Cancel = true;
                _csvCloseRequested = true;
                _csvImportCts.Cancel();
                return;
            }
            if (Application.OpenForms.OfType<AstelChangePassword>().Any(f => f.IsBusy) ||
                Application.OpenForms.OfType<AstelPasswordPrompt>().Any(f => f.IsBusy))
            {
                e.Cancel = true;
                return;
            }
            _sessionClosing = true;
            StopAutoBackup();
            Application.RemoveMessageFilter(_activityFilter);
            if (TxtPassword != null)
                TxtPassword.Text = "";
            _originalService = "";
            _originalEmail = "";
            _originalPassword = "";
            _originalUrl = "";
            _originalNote = "";
            NodeClearInput();
            if (DataMainTable.DataSource is DataTable dt)
            {
                dt.Clear();
            }
            DataMainTable.DataSource = null;
            _displayedVaultTag = null;
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
            try { SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch; } catch { }
            try { SystemEvents.PowerModeChanged -= SystemEvents_PowerModeChanged; } catch { }
            // SECURITY: never leave the master key in memory
            TS_AES_Encryption.ClearKey();
            // SECURITY: wipe clipboard content we copied
            TSClipboardSecurity.ClearOwnClipboardIfPresent();
            if (_autoLocking)
            {
                // AUTO-LOCK: close this form but keep the app alive -> show login
                CloseOpenToolDialogs();
                ShowLoginAfterLock();
                return;
            }
            Application.Exit();
        }
    }
}
