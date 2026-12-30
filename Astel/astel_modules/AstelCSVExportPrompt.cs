using Astel.Properties;
using System;
using System.Drawing;
using System.Windows.Forms;
// TS Modules
using static Astel.TSModules;

namespace Astel.astel_modules
{
    public partial class AstelCSVExportPrompt : Form
    {
        public AstelCsvExportFormat SelectedFormat { get; private set; }

        public AstelCSVExportPrompt()
        {
            InitializeComponent();
            SelectedFormat = AstelCsvExportFormat.Standard;
        }

        private void AstelCSVExportPrompt_Load(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs softwareLang = new TSGetLangs(AstelMain.lang_path);
                int themeMode = AstelMain.theme == 0 ? 0 : 1;
                TSThemeModeHelper.SetThemeMode(themeMode == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);

                Color background = TS_ThemeEngine.ColorMode(themeMode, "TSBT_BGColor2");
                Color panelColor = TS_ThemeEngine.ColorMode(themeMode, "TSBT_BGColor");
                Color textColor = TS_ThemeEngine.ColorMode(themeMode, "TSBT_LabelColor1");
                Color accent = TS_ThemeEngine.ColorMode(themeMode, "TSBT_AccentColor");
                Color buttonText = TS_ThemeEngine.ColorMode(themeMode, "DynamicThemeActiveBtnBGColor");

                BackColor = background;
                Panel_BG.BackColor = panelColor;
                LabelHeader.BackColor = background;
                LabelHeader.ForeColor = textColor;
                LabelPrompt.ForeColor = textColor;
                LabelFirefoxNote.ForeColor = textColor;

                RadioStandard.ForeColor = textColor;
                RadioStandard.CheckedColor = accent;
                RadioStandard.UnCheckedColor = TS_ThemeEngine.ColorMode(themeMode, "CheckBoxUnCheckBorderColor");
                RadioFirefox.ForeColor = textColor;
                RadioFirefox.CheckedColor = accent;
                RadioFirefox.UnCheckedColor = TS_ThemeEngine.ColorMode(themeMode, "CheckBoxUnCheckBorderColor");
                RadioApplePasswords.ForeColor = textColor;
                RadioApplePasswords.CheckedColor = accent;
                RadioApplePasswords.UnCheckedColor = TS_ThemeEngine.ColorMode(themeMode, "CheckBoxUnCheckBorderColor");

                BtnContinue.BackColor = accent;
                BtnContinue.BackgroundColor = accent;
                BtnContinue.BorderColor = accent;
                BtnContinue.ForeColor = buttonText;
                BtnContinue.TextColor = buttonText;
                BtnContinue.FlatAppearance.BorderColor = accent;
                BtnContinue.FlatAppearance.MouseDownBackColor = accent;
                BtnContinue.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(themeMode, "AccentColorHover");

                Text = Application.ProductName + " - " + softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_title");
                LabelHeader.Text = softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_title");
                LabelPrompt.Text = softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_prompt");
                RadioStandard.Text = softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_standard");
                RadioFirefox.Text = softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_firefox");
                RadioApplePasswords.Text = softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_apple");
                LabelFirefoxNote.Text = softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_firefox_note");
                BtnContinue.Text = " " + softwareLang.TSReadLangs("DataTransfer", "hdt_csv_format_continue");
                LabelFirefoxNote.Visible = RadioFirefox.Checked;

                TSImageRenderer(BtnContinue, AstelMain.theme == 1 ? Resources.ct_confirm_light : Resources.ct_confirm_dark, 18, ContentAlignment.MiddleRight);
            }
            catch (Exception)
            {

            }
        }
        private void BtnContinue_Click(object sender, EventArgs e)
        {
            if (RadioFirefox.Checked)
                SelectedFormat = AstelCsvExportFormat.Firefox;
            else if (RadioApplePasswords.Checked)
                SelectedFormat = AstelCsvExportFormat.ApplePasswords;
            else
                SelectedFormat = AstelCsvExportFormat.Standard;
        }
        private void RadioFirefox_CheckedChanged(object sender, EventArgs e)
        {
            LabelFirefoxNote.Visible = RadioFirefox.Checked;
        }
    }
}