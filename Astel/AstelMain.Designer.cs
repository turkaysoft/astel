using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel
{
    partial class AstelMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing)
            {
                _secureRng?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            this.Panel_Main = new Panel();
            this.DataMainTable = new DataGridView();
            this.Panel_Footer = new Panel();
            this.BtnOpenUrl = new TSCustomButton();
            this.BtnRndPssGen = new TSCustomButton();
            this.BtnCopyUrl = new TSCustomButton();
            this.LabelUrl = new Label();
            this.TxtUrl = new TextBox();
            this.CmbService = new TSCustomComboBox();
            this.FLP_Btns = new FlowLayoutPanel();
            this.DeleteBtn = new TSCustomButton();
            this.UpdateBtn = new TSCustomButton();
            this.AddBtn = new TSCustomButton();
            this.LabelService = new Label();
            this.TxtService = new TextBox();
            this.BtnCopyPassword = new TSCustomButton();
            this.BtnCopyEmail = new TSCustomButton();
            this.LabelNote = new Label();
            this.TxtNote = new TextBox();
            this.LabelPassword = new Label();
            this.TxtPassword = new TextBox();
            this.LabelMail = new Label();
            this.TxtEmail = new TextBox();
            this.MainToolTip = new ToolTip(this.components);
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.slovenianToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.dataTransferToolStripMenuItem = new ToolStripMenuItem();
            this.exportDataToolStripMenuItem = new ToolStripMenuItem();
            this.astelExportFileToolStripMenuItem = new ToolStripMenuItem();
            this.cSVExportFileToolStripMenuItem = new ToolStripMenuItem();
            this.importDataToolStripMenuItem = new ToolStripMenuItem();
            this.astelImportDataToolStripMenuItem = new ToolStripMenuItem();
            this.cSVImportDataToolStripMenuItem = new ToolStripMenuItem();
            this.autoDataBackupToolStripMenuItem = new ToolStripMenuItem();
            this.autoDataBackupOnToolStripMenuItem = new ToolStripMenuItem();
            this.autoDataBackupOffToolStripMenuItem = new ToolStripMenuItem();
            this.autoDataBackupFolderToolStripMenuItem = new ToolStripMenuItem();
            this.safetyWarningsToolStripMenuItem = new ToolStripMenuItem();
            this.safetyWarningsOnToolStripMenuItem = new ToolStripMenuItem();
            this.safetyWarningsOffToolStripMenuItem = new ToolStripMenuItem();
            this.PassMaskStatusToolStripMenuItem = new ToolStripMenuItem();
            this.PMaskActiveToolStripMenuItem = new ToolStripMenuItem();
            this.PMaskDisabledToolStripMenuItem = new ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.passwordGeneratorToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.Panel_Main.SuspendLayout();
            ((ISupportInitialize)(this.DataMainTable)).BeginInit();
            this.Panel_Footer.SuspendLayout();
            this.FLP_Btns.SuspendLayout();
            this.HeaderMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_Main
            // 
            this.Panel_Main.Controls.Add(this.DataMainTable);
            this.Panel_Main.Controls.Add(this.Panel_Footer);
            this.Panel_Main.Dock = DockStyle.Fill;
            this.Panel_Main.Location = new Point(0, 24);
            this.Panel_Main.Name = "Panel_Main";
            this.Panel_Main.Padding = new Padding(10);
            this.Panel_Main.Size = new Size(1008, 577);
            this.Panel_Main.TabIndex = 1;
            // 
            // DataMainTable
            // 
            this.DataMainTable.AllowUserToAddRows = false;
            this.DataMainTable.AllowUserToDeleteRows = false;
            this.DataMainTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.DataMainTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DataMainTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DataMainTable.BackgroundColor = Color.White;
            this.DataMainTable.BorderStyle = BorderStyle.None;
            this.DataMainTable.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DataMainTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.DataMainTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DataMainTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataMainTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.DataMainTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataMainTable.Dock = DockStyle.Fill;
            this.DataMainTable.EnableHeadersVisualStyles = false;
            this.DataMainTable.GridColor = Color.Gray;
            this.DataMainTable.Location = new Point(10, 10);
            this.DataMainTable.MultiSelect = false;
            this.DataMainTable.Name = "DataMainTable";
            this.DataMainTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.DataMainTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DataMainTable.RowHeadersVisible = false;
            this.DataMainTable.ScrollBars = ScrollBars.Vertical;
            this.DataMainTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.DataMainTable.Size = new Size(988, 377);
            this.DataMainTable.TabIndex = 0;
            this.DataMainTable.CellClick += new DataGridViewCellEventHandler(this.DataMainTable_CellClick);
            // 
            // Panel_Footer
            // 
            this.Panel_Footer.Controls.Add(this.BtnOpenUrl);
            this.Panel_Footer.Controls.Add(this.BtnRndPssGen);
            this.Panel_Footer.Controls.Add(this.BtnCopyUrl);
            this.Panel_Footer.Controls.Add(this.LabelUrl);
            this.Panel_Footer.Controls.Add(this.TxtUrl);
            this.Panel_Footer.Controls.Add(this.CmbService);
            this.Panel_Footer.Controls.Add(this.FLP_Btns);
            this.Panel_Footer.Controls.Add(this.LabelService);
            this.Panel_Footer.Controls.Add(this.TxtService);
            this.Panel_Footer.Controls.Add(this.BtnCopyPassword);
            this.Panel_Footer.Controls.Add(this.BtnCopyEmail);
            this.Panel_Footer.Controls.Add(this.LabelNote);
            this.Panel_Footer.Controls.Add(this.TxtNote);
            this.Panel_Footer.Controls.Add(this.LabelPassword);
            this.Panel_Footer.Controls.Add(this.TxtPassword);
            this.Panel_Footer.Controls.Add(this.LabelMail);
            this.Panel_Footer.Controls.Add(this.TxtEmail);
            this.Panel_Footer.Dock = DockStyle.Bottom;
            this.Panel_Footer.Location = new Point(10, 387);
            this.Panel_Footer.Name = "Panel_Footer";
            this.Panel_Footer.Padding = new Padding(10, 10, 0, 5);
            this.Panel_Footer.Size = new Size(988, 180);
            this.Panel_Footer.TabIndex = 1;
            // 
            // BtnOpenUrl
            // 
            this.BtnOpenUrl.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnOpenUrl.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnOpenUrl.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnOpenUrl.BorderRadius = 3;
            this.BtnOpenUrl.BorderSize = 0;
            this.BtnOpenUrl.Cursor = Cursors.Hand;
            this.BtnOpenUrl.FlatAppearance.BorderSize = 0;
            this.BtnOpenUrl.FlatStyle = FlatStyle.Flat;
            this.BtnOpenUrl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnOpenUrl.ForeColor = Color.White;
            this.BtnOpenUrl.Location = new Point(678, 31);
            this.BtnOpenUrl.Margin = new Padding(3, 3, 12, 3);
            this.BtnOpenUrl.Name = "BtnOpenUrl";
            this.BtnOpenUrl.Size = new Size(27, 27);
            this.BtnOpenUrl.TabIndex = 13;
            this.BtnOpenUrl.TextColor = Color.White;
            this.BtnOpenUrl.UseVisualStyleBackColor = false;
            this.BtnOpenUrl.Click += new EventHandler(this.BtnOpenUrl_Click);
            // 
            // BtnRndPssGen
            // 
            this.BtnRndPssGen.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnRndPssGen.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnRndPssGen.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnRndPssGen.BorderRadius = 3;
            this.BtnRndPssGen.BorderSize = 0;
            this.BtnRndPssGen.Cursor = Cursors.Hand;
            this.BtnRndPssGen.FlatAppearance.BorderSize = 0;
            this.BtnRndPssGen.FlatStyle = FlatStyle.Flat;
            this.BtnRndPssGen.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnRndPssGen.ForeColor = Color.White;
            this.BtnRndPssGen.Location = new Point(285, 149);
            this.BtnRndPssGen.Name = "BtnRndPssGen";
            this.BtnRndPssGen.Size = new Size(27, 27);
            this.BtnRndPssGen.TabIndex = 8;
            this.BtnRndPssGen.TextColor = Color.White;
            this.BtnRndPssGen.UseVisualStyleBackColor = false;
            this.BtnRndPssGen.Click += new EventHandler(this.BtnRndPssGen_Click);
            // 
            // BtnCopyUrl
            // 
            this.BtnCopyUrl.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyUrl.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyUrl.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyUrl.BorderRadius = 3;
            this.BtnCopyUrl.BorderSize = 0;
            this.BtnCopyUrl.Cursor = Cursors.Hand;
            this.BtnCopyUrl.FlatAppearance.BorderSize = 0;
            this.BtnCopyUrl.FlatStyle = FlatStyle.Flat;
            this.BtnCopyUrl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnCopyUrl.ForeColor = Color.White;
            this.BtnCopyUrl.Location = new Point(645, 31);
            this.BtnCopyUrl.Name = "BtnCopyUrl";
            this.BtnCopyUrl.Size = new Size(27, 27);
            this.BtnCopyUrl.TabIndex = 12;
            this.BtnCopyUrl.TextColor = Color.White;
            this.BtnCopyUrl.UseVisualStyleBackColor = false;
            this.BtnCopyUrl.Click += new EventHandler(this.BtnCopyUrl_Click);
            // 
            // LabelUrl
            // 
            this.LabelUrl.AutoSize = true;
            this.LabelUrl.BackColor = Color.Transparent;
            this.LabelUrl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelUrl.ImeMode = ImeMode.NoControl;
            this.LabelUrl.Location = new Point(356, 10);
            this.LabelUrl.Margin = new Padding(0, 0, 3, 0);
            this.LabelUrl.Name = "LabelUrl";
            this.LabelUrl.Size = new Size(56, 19);
            this.LabelUrl.TabIndex = 10;
            this.LabelUrl.Text = "E-Posta";
            // 
            // TxtUrl
            // 
            this.TxtUrl.BorderStyle = BorderStyle.FixedSingle;
            this.TxtUrl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtUrl.Location = new Point(360, 32);
            this.TxtUrl.Margin = new Padding(3, 3, 3, 12);
            this.TxtUrl.MaxLength = 128;
            this.TxtUrl.Name = "TxtUrl";
            this.TxtUrl.Size = new Size(279, 25);
            this.TxtUrl.TabIndex = 11;
            // 
            // CmbService
            // 
            this.CmbService.Cursor = Cursors.Hand;
            this.CmbService.DrawMode = DrawMode.OwnerDrawFixed;
            this.CmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            this.CmbService.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CmbService.FormattingEnabled = true;
            this.CmbService.ItemHeight = 22;
            this.CmbService.Location = new Point(206, 30);
            this.CmbService.Margin = new Padding(3, 3, 12, 3);
            this.CmbService.Name = "CmbService";
            this.CmbService.Size = new Size(139, 28);
            this.CmbService.TabIndex = 2;
            this.CmbService.SelectedIndexChanged += new EventHandler(this.CmbService_SelectedIndexChanged);
            // 
            // FLP_Btns
            // 
            this.FLP_Btns.AutoSize = true;
            this.FLP_Btns.Controls.Add(this.DeleteBtn);
            this.FLP_Btns.Controls.Add(this.UpdateBtn);
            this.FLP_Btns.Controls.Add(this.AddBtn);
            this.FLP_Btns.Dock = DockStyle.Right;
            this.FLP_Btns.FlowDirection = FlowDirection.BottomUp;
            this.FLP_Btns.Location = new Point(763, 10);
            this.FLP_Btns.Name = "FLP_Btns";
            this.FLP_Btns.Size = new Size(225, 165);
            this.FLP_Btns.TabIndex = 16;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.DeleteBtn.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.DeleteBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.DeleteBtn.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.DeleteBtn.BorderRadius = 10;
            this.DeleteBtn.BorderSize = 0;
            this.DeleteBtn.Cursor = Cursors.Hand;
            this.DeleteBtn.FlatAppearance.BorderSize = 0;
            this.DeleteBtn.FlatStyle = FlatStyle.Flat;
            this.DeleteBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.DeleteBtn.ForeColor = Color.White;
            this.DeleteBtn.Location = new Point(0, 125);
            this.DeleteBtn.Margin = new Padding(0, 5, 0, 0);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Padding = new Padding(7, 0, 7, 0);
            this.DeleteBtn.Size = new Size(225, 40);
            this.DeleteBtn.TabIndex = 2;
            this.DeleteBtn.Text = "SİL";
            this.DeleteBtn.TextColor = Color.White;
            this.DeleteBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.DeleteBtn.UseVisualStyleBackColor = false;
            this.DeleteBtn.Click += new EventHandler(this.DeleteBtn_Click);
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.UpdateBtn.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.UpdateBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.UpdateBtn.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.UpdateBtn.BorderRadius = 10;
            this.UpdateBtn.BorderSize = 0;
            this.UpdateBtn.Cursor = Cursors.Hand;
            this.UpdateBtn.FlatAppearance.BorderSize = 0;
            this.UpdateBtn.FlatStyle = FlatStyle.Flat;
            this.UpdateBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.UpdateBtn.ForeColor = Color.White;
            this.UpdateBtn.Location = new Point(0, 73);
            this.UpdateBtn.Margin = new Padding(0, 7, 0, 7);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Padding = new Padding(7, 0, 7, 0);
            this.UpdateBtn.Size = new Size(225, 40);
            this.UpdateBtn.TabIndex = 1;
            this.UpdateBtn.Text = "GÜNCELLE";
            this.UpdateBtn.TextColor = Color.White;
            this.UpdateBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.UpdateBtn.UseVisualStyleBackColor = false;
            this.UpdateBtn.Click += new EventHandler(this.UpdateBtn_Click);
            // 
            // AddBtn
            // 
            this.AddBtn.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.AddBtn.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.AddBtn.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.AddBtn.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.AddBtn.BorderRadius = 10;
            this.AddBtn.BorderSize = 0;
            this.AddBtn.Cursor = Cursors.Hand;
            this.AddBtn.FlatAppearance.BorderSize = 0;
            this.AddBtn.FlatStyle = FlatStyle.Flat;
            this.AddBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.AddBtn.ForeColor = Color.White;
            this.AddBtn.Location = new Point(0, 21);
            this.AddBtn.Margin = new Padding(0, 5, 0, 5);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Padding = new Padding(7, 0, 7, 0);
            this.AddBtn.Size = new Size(225, 40);
            this.AddBtn.TabIndex = 0;
            this.AddBtn.Text = "EKLE";
            this.AddBtn.TextColor = Color.White;
            this.AddBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.AddBtn.UseVisualStyleBackColor = false;
            this.AddBtn.Click += new EventHandler(this.AddBtn_Click);
            // 
            // LabelService
            // 
            this.LabelService.AutoSize = true;
            this.LabelService.BackColor = Color.Transparent;
            this.LabelService.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelService.ImeMode = ImeMode.NoControl;
            this.LabelService.Location = new Point(-4, 10);
            this.LabelService.Margin = new Padding(0, 0, 3, 0);
            this.LabelService.Name = "LabelService";
            this.LabelService.Size = new Size(54, 19);
            this.LabelService.TabIndex = 0;
            this.LabelService.Text = "Hizmet";
            // 
            // TxtService
            // 
            this.TxtService.BorderStyle = BorderStyle.FixedSingle;
            this.TxtService.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtService.Location = new Point(0, 32);
            this.TxtService.Margin = new Padding(3, 3, 3, 12);
            this.TxtService.MaxLength = 128;
            this.TxtService.Name = "TxtService";
            this.TxtService.Size = new Size(200, 25);
            this.TxtService.TabIndex = 1;
            this.TxtService.TextChanged += new EventHandler(this.TxtService_TextChanged);
            // 
            // BtnCopyPassword
            // 
            this.BtnCopyPassword.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyPassword.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyPassword.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyPassword.BorderRadius = 3;
            this.BtnCopyPassword.BorderSize = 0;
            this.BtnCopyPassword.Cursor = Cursors.Hand;
            this.BtnCopyPassword.FlatAppearance.BorderSize = 0;
            this.BtnCopyPassword.FlatStyle = FlatStyle.Flat;
            this.BtnCopyPassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnCopyPassword.ForeColor = Color.White;
            this.BtnCopyPassword.Location = new Point(318, 149);
            this.BtnCopyPassword.Margin = new Padding(3, 3, 12, 3);
            this.BtnCopyPassword.Name = "BtnCopyPassword";
            this.BtnCopyPassword.Size = new Size(27, 27);
            this.BtnCopyPassword.TabIndex = 9;
            this.BtnCopyPassword.TextColor = Color.White;
            this.BtnCopyPassword.UseVisualStyleBackColor = false;
            this.BtnCopyPassword.Click += new EventHandler(this.BtnCopyPassword_Click);
            // 
            // BtnCopyEmail
            // 
            this.BtnCopyEmail.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyEmail.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyEmail.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnCopyEmail.BorderRadius = 3;
            this.BtnCopyEmail.BorderSize = 0;
            this.BtnCopyEmail.Cursor = Cursors.Hand;
            this.BtnCopyEmail.FlatAppearance.BorderSize = 0;
            this.BtnCopyEmail.FlatStyle = FlatStyle.Flat;
            this.BtnCopyEmail.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnCopyEmail.ForeColor = Color.White;
            this.BtnCopyEmail.Location = new Point(318, 90);
            this.BtnCopyEmail.Margin = new Padding(3, 3, 12, 3);
            this.BtnCopyEmail.Name = "BtnCopyEmail";
            this.BtnCopyEmail.Size = new Size(27, 27);
            this.BtnCopyEmail.TabIndex = 5;
            this.BtnCopyEmail.TextColor = Color.White;
            this.BtnCopyEmail.UseVisualStyleBackColor = false;
            this.BtnCopyEmail.Click += new EventHandler(this.BtnCopyEmail_Click);
            // 
            // LabelNote
            // 
            this.LabelNote.AutoSize = true;
            this.LabelNote.BackColor = Color.Transparent;
            this.LabelNote.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelNote.ImeMode = ImeMode.NoControl;
            this.LabelNote.Location = new Point(356, 69);
            this.LabelNote.Margin = new Padding(0, 0, 3, 0);
            this.LabelNote.Name = "LabelNote";
            this.LabelNote.Size = new Size(33, 19);
            this.LabelNote.TabIndex = 14;
            this.LabelNote.Text = "Not";
            // 
            // TxtNote
            // 
            this.TxtNote.BorderStyle = BorderStyle.FixedSingle;
            this.TxtNote.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtNote.Location = new Point(360, 91);
            this.TxtNote.Margin = new Padding(3, 3, 3, 12);
            this.TxtNote.MaxLength = 128;
            this.TxtNote.Multiline = true;
            this.TxtNote.Name = "TxtNote";
            this.TxtNote.Size = new Size(345, 84);
            this.TxtNote.TabIndex = 15;
            // 
            // LabelPassword
            // 
            this.LabelPassword.AutoSize = true;
            this.LabelPassword.BackColor = Color.Transparent;
            this.LabelPassword.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelPassword.ImeMode = ImeMode.NoControl;
            this.LabelPassword.Location = new Point(-4, 128);
            this.LabelPassword.Margin = new Padding(0, 0, 3, 0);
            this.LabelPassword.Name = "LabelPassword";
            this.LabelPassword.Size = new Size(38, 19);
            this.LabelPassword.TabIndex = 6;
            this.LabelPassword.Text = "Şifre";
            // 
            // TxtPassword
            // 
            this.TxtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.TxtPassword.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtPassword.Location = new Point(0, 150);
            this.TxtPassword.Margin = new Padding(3, 3, 3, 12);
            this.TxtPassword.MaxLength = 128;
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new Size(279, 25);
            this.TxtPassword.TabIndex = 7;
            // 
            // LabelMail
            // 
            this.LabelMail.AutoSize = true;
            this.LabelMail.BackColor = Color.Transparent;
            this.LabelMail.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelMail.ImeMode = ImeMode.NoControl;
            this.LabelMail.Location = new Point(-4, 69);
            this.LabelMail.Margin = new Padding(0, 0, 3, 0);
            this.LabelMail.Name = "LabelMail";
            this.LabelMail.Size = new Size(56, 19);
            this.LabelMail.TabIndex = 3;
            this.LabelMail.Text = "E-Posta";
            // 
            // TxtEmail
            // 
            this.TxtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.TxtEmail.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtEmail.Location = new Point(0, 91);
            this.TxtEmail.Margin = new Padding(3, 3, 3, 12);
            this.TxtEmail.MaxLength = 128;
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.Size = new Size(312, 25);
            this.TxtEmail.TabIndex = 4;
            // 
            // MainToolTip
            // 
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.passwordGeneratorToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(0, 0);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(1008, 24);
            this.HeaderMenu.TabIndex = 0;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.dataTransferToolStripMenuItem,
            this.autoDataBackupToolStripMenuItem,
            this.safetyWarningsToolStripMenuItem,
            this.PassMaskStatusToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(193, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.slovenianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(193, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(180, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(180, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(180, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(180, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(180, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(180, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(180, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(180, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(180, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(180, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(180, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(180, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(180, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(180, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(180, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // slovenianToolStripMenuItem
            // 
            this.slovenianToolStripMenuItem.Name = "slovenianToolStripMenuItem";
            this.slovenianToolStripMenuItem.Size = new Size(180, 22);
            this.slovenianToolStripMenuItem.Text = "Slovenian";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(193, 22);
            this.startupToolStripMenuItem.Text = "Startup";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // dataTransferToolStripMenuItem
            // 
            this.dataTransferToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.exportDataToolStripMenuItem,
            this.importDataToolStripMenuItem});
            this.dataTransferToolStripMenuItem.Name = "dataTransferToolStripMenuItem";
            this.dataTransferToolStripMenuItem.Size = new Size(193, 22);
            this.dataTransferToolStripMenuItem.Text = "Data Transfer";
            // 
            // exportDataToolStripMenuItem
            // 
            this.exportDataToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.astelExportFileToolStripMenuItem,
            this.cSVExportFileToolStripMenuItem});
            this.exportDataToolStripMenuItem.Name = "exportDataToolStripMenuItem";
            this.exportDataToolStripMenuItem.Size = new Size(137, 22);
            this.exportDataToolStripMenuItem.Text = "Export Data";
            // 
            // astelExportFileToolStripMenuItem
            // 
            this.astelExportFileToolStripMenuItem.Name = "astelExportFileToolStripMenuItem";
            this.astelExportFileToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D1)));
            this.astelExportFileToolStripMenuItem.Size = new Size(229, 22);
            this.astelExportFileToolStripMenuItem.Text = "Astel Export File";
            this.astelExportFileToolStripMenuItem.Click += new EventHandler(this.AstelExportFileToolStripMenuItem_Click);
            // 
            // cSVExportFileToolStripMenuItem
            // 
            this.cSVExportFileToolStripMenuItem.Name = "cSVExportFileToolStripMenuItem";
            this.cSVExportFileToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D2)));
            this.cSVExportFileToolStripMenuItem.Size = new Size(229, 22);
            this.cSVExportFileToolStripMenuItem.Text = "CSV Export File";
            this.cSVExportFileToolStripMenuItem.Click += new EventHandler(this.CSVExportFileToolStripMenuItem_Click);
            // 
            // importDataToolStripMenuItem
            // 
            this.importDataToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.astelImportDataToolStripMenuItem,
            this.cSVImportDataToolStripMenuItem});
            this.importDataToolStripMenuItem.Name = "importDataToolStripMenuItem";
            this.importDataToolStripMenuItem.Size = new Size(137, 22);
            this.importDataToolStripMenuItem.Text = "Import Data";
            // 
            // astelImportDataToolStripMenuItem
            // 
            this.astelImportDataToolStripMenuItem.Name = "astelImportDataToolStripMenuItem";
            this.astelImportDataToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D3)));
            this.astelImportDataToolStripMenuItem.Size = new Size(238, 22);
            this.astelImportDataToolStripMenuItem.Text = "Astel Import Data";
            this.astelImportDataToolStripMenuItem.Click += new EventHandler(this.AstelImportDataToolStripMenuItem_Click);
            // 
            // cSVImportDataToolStripMenuItem
            // 
            this.cSVImportDataToolStripMenuItem.Name = "cSVImportDataToolStripMenuItem";
            this.cSVImportDataToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D4)));
            this.cSVImportDataToolStripMenuItem.Size = new Size(238, 22);
            this.cSVImportDataToolStripMenuItem.Text = "CSV Import Data";
            this.cSVImportDataToolStripMenuItem.Click += new EventHandler(this.CSVImportDataToolStripMenuItem_Click);
            // 
            // autoDataBackupToolStripMenuItem
            // 
            this.autoDataBackupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.autoDataBackupOnToolStripMenuItem,
            this.autoDataBackupOffToolStripMenuItem,
            this.autoDataBackupFolderToolStripMenuItem});
            this.autoDataBackupToolStripMenuItem.Name = "autoDataBackupToolStripMenuItem";
            this.autoDataBackupToolStripMenuItem.Size = new Size(193, 22);
            this.autoDataBackupToolStripMenuItem.Text = "Data Backup";
            // 
            // autoDataBackupOnToolStripMenuItem
            // 
            this.autoDataBackupOnToolStripMenuItem.Name = "autoDataBackupOnToolStripMenuItem";
            this.autoDataBackupOnToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D5)));
            this.autoDataBackupOnToolStripMenuItem.Size = new Size(248, 22);
            this.autoDataBackupOnToolStripMenuItem.Text = "Data Backup On";
            this.autoDataBackupOnToolStripMenuItem.Click += new EventHandler(this.AutoDataBackupOnToolStripMenuItem_Click);
            // 
            // autoDataBackupOffToolStripMenuItem
            // 
            this.autoDataBackupOffToolStripMenuItem.Name = "autoDataBackupOffToolStripMenuItem";
            this.autoDataBackupOffToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D6)));
            this.autoDataBackupOffToolStripMenuItem.Size = new Size(248, 22);
            this.autoDataBackupOffToolStripMenuItem.Text = "Data Backup Off";
            this.autoDataBackupOffToolStripMenuItem.Click += new EventHandler(this.AutoDataBackupOffToolStripMenuItem_Click);
            // 
            // autoDataBackupFolderToolStripMenuItem
            // 
            this.autoDataBackupFolderToolStripMenuItem.Name = "autoDataBackupFolderToolStripMenuItem";
            this.autoDataBackupFolderToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D7)));
            this.autoDataBackupFolderToolStripMenuItem.Size = new Size(248, 22);
            this.autoDataBackupFolderToolStripMenuItem.Text = "Data Backup Folder";
            this.autoDataBackupFolderToolStripMenuItem.Click += new EventHandler(this.AutoDataBackupFolderToolStripMenuItem_Click);
            // 
            // safetyWarningsToolStripMenuItem
            // 
            this.safetyWarningsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.safetyWarningsOnToolStripMenuItem,
            this.safetyWarningsOffToolStripMenuItem});
            this.safetyWarningsToolStripMenuItem.Name = "safetyWarningsToolStripMenuItem";
            this.safetyWarningsToolStripMenuItem.Size = new Size(193, 22);
            this.safetyWarningsToolStripMenuItem.Text = "Safety Warnings";
            // 
            // safetyWarningsOnToolStripMenuItem
            // 
            this.safetyWarningsOnToolStripMenuItem.Name = "safetyWarningsOnToolStripMenuItem";
            this.safetyWarningsOnToolStripMenuItem.ShortcutKeys = Keys.F6;
            this.safetyWarningsOnToolStripMenuItem.Size = new Size(198, 22);
            this.safetyWarningsOnToolStripMenuItem.Text = "Safety Warnings On";
            this.safetyWarningsOnToolStripMenuItem.Click += new EventHandler(this.SafetyWarningsOnToolStripMenuItem_Click);
            // 
            // safetyWarningsOffToolStripMenuItem
            // 
            this.safetyWarningsOffToolStripMenuItem.Name = "safetyWarningsOffToolStripMenuItem";
            this.safetyWarningsOffToolStripMenuItem.ShortcutKeys = Keys.F7;
            this.safetyWarningsOffToolStripMenuItem.Size = new Size(198, 22);
            this.safetyWarningsOffToolStripMenuItem.Text = "Safety Warnings Off";
            this.safetyWarningsOffToolStripMenuItem.Click += new EventHandler(this.SafetyWarningsOffToolStripMenuItem_Click);
            // 
            // PassMaskStatusToolStripMenuItem
            // 
            this.PassMaskStatusToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.PMaskActiveToolStripMenuItem,
            this.PMaskDisabledToolStripMenuItem});
            this.PassMaskStatusToolStripMenuItem.Name = "PassMaskStatusToolStripMenuItem";
            this.PassMaskStatusToolStripMenuItem.Size = new Size(193, 22);
            this.PassMaskStatusToolStripMenuItem.Text = "Pass Mask Status";
            // 
            // PMaskActiveToolStripMenuItem
            // 
            this.PMaskActiveToolStripMenuItem.Name = "PMaskActiveToolStripMenuItem";
            this.PMaskActiveToolStripMenuItem.ShortcutKeys = Keys.F8;
            this.PMaskActiveToolStripMenuItem.Size = new Size(179, 22);
            this.PMaskActiveToolStripMenuItem.Text = "P Mask Active";
            this.PMaskActiveToolStripMenuItem.Click += new EventHandler(this.PCVMActiveToolStripMenuItem_Click);
            // 
            // PMaskDisabledToolStripMenuItem
            // 
            this.PMaskDisabledToolStripMenuItem.Name = "PMaskDisabledToolStripMenuItem";
            this.PMaskDisabledToolStripMenuItem.ShortcutKeys = Keys.F9;
            this.PMaskDisabledToolStripMenuItem.Size = new Size(179, 22);
            this.PMaskDisabledToolStripMenuItem.Text = "P Mask Disabled";
            this.PMaskDisabledToolStripMenuItem.Click += new EventHandler(this.PCVMDisabledToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.ShortcutKeys = Keys.F10;
            this.changePasswordToolStripMenuItem.Size = new Size(193, 22);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new EventHandler(this.ChangePasswordToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(193, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check Update";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // passwordGeneratorToolStripMenuItem
            // 
            this.passwordGeneratorToolStripMenuItem.Name = "passwordGeneratorToolStripMenuItem";
            this.passwordGeneratorToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.P)));
            this.passwordGeneratorToolStripMenuItem.Size = new Size(124, 20);
            this.passwordGeneratorToolStripMenuItem.Text = "Password Generator";
            this.passwordGeneratorToolStripMenuItem.Click += new EventHandler(this.PasswordGeneratorToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // AstelMain
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.Panel_Main);
            this.Controls.Add(this.HeaderMenu);
            this.DoubleBuffered = true;
            this.Icon = Resources.AstelLogo;
            this.MainMenuStrip = this.HeaderMenu;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "AstelMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Astel";
            this.FormClosing += new FormClosingEventHandler(this.Astel_FormClosing);
            this.Load += new EventHandler(this.Astel_Load);
            this.DragDrop += new DragEventHandler(this.Astel_DragDrop);
            this.DragEnter += new DragEventHandler(this.Astel_DragEnter);
            this.Panel_Main.ResumeLayout(false);
            ((ISupportInitialize)(this.DataMainTable)).EndInit();
            this.Panel_Footer.ResumeLayout(false);
            this.Panel_Footer.PerformLayout();
            this.FLP_Btns.ResumeLayout(false);
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Panel Panel_Main;
        private Panel Panel_Footer;
        private TSCustomButton BtnCopyPassword;
        private TSCustomButton BtnCopyEmail;
        internal Label LabelNote;
        private TextBox TxtNote;
        internal Label LabelPassword;
        private TextBox TxtPassword;
        internal Label LabelMail;
        private TextBox TxtEmail;
        private TSCustomButton AddBtn;
        private TSCustomButton UpdateBtn;
        private TSCustomButton DeleteBtn;
        private DataGridView DataMainTable;
        private ToolTip MainToolTip;
        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private ToolStripMenuItem passwordGeneratorToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        internal Label LabelService;
        private TextBox TxtService;
        private FlowLayoutPanel FLP_Btns;
        private ToolStripMenuItem dataTransferToolStripMenuItem;
        private ToolStripMenuItem exportDataToolStripMenuItem;
        private ToolStripMenuItem importDataToolStripMenuItem;
        private ToolStripMenuItem autoDataBackupToolStripMenuItem;
        private ToolStripMenuItem autoDataBackupOnToolStripMenuItem;
        private ToolStripMenuItem autoDataBackupOffToolStripMenuItem;
        private ToolStripMenuItem autoDataBackupFolderToolStripMenuItem;
        private ToolStripMenuItem donateToolStripMenuItem;
        private TSCustomComboBox CmbService;
        private ToolStripMenuItem cSVExportFileToolStripMenuItem;
        private ToolStripMenuItem astelExportFileToolStripMenuItem;
        private TSCustomButton BtnCopyUrl;
        internal Label LabelUrl;
        private TextBox TxtUrl;
        private ToolStripMenuItem astelImportDataToolStripMenuItem;
        private ToolStripMenuItem cSVImportDataToolStripMenuItem;
        private ToolStripMenuItem safetyWarningsToolStripMenuItem;
        private ToolStripMenuItem safetyWarningsOnToolStripMenuItem;
        private ToolStripMenuItem safetyWarningsOffToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private TSCustomButton BtnRndPssGen;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private TSCustomButton BtnOpenUrl;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem dutchToolStripMenuItem;
        private ToolStripMenuItem PassMaskStatusToolStripMenuItem;
        private ToolStripMenuItem PMaskActiveToolStripMenuItem;
        private ToolStripMenuItem PMaskDisabledToolStripMenuItem;
        private ToolStripMenuItem slovenianToolStripMenuItem;
    }
}


