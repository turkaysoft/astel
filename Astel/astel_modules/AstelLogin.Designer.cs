using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel.astel_modules
{
    partial class AstelLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Panel_BG = new Panel();
            this.CheckPassword = new TSCustomCheckBox();
            this.LabelPassword = new Label();
            this.TxtPassword = new TextBox();
            this.BtnLogin = new TSCustomButton();
            this.LabelHeader = new TSCustomLabel();
            this.Panel_BG.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.BackColor = Color.Transparent;
            this.Panel_BG.Controls.Add(this.CheckPassword);
            this.Panel_BG.Controls.Add(this.LabelPassword);
            this.Panel_BG.Controls.Add(this.TxtPassword);
            this.Panel_BG.Controls.Add(this.BtnLogin);
            this.Panel_BG.Controls.Add(this.LabelHeader);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(434, 241);
            this.Panel_BG.TabIndex = 0;
            // 
            // CheckPassword
            // 
            this.CheckPassword.AutoSize = true;
            this.CheckPassword.BorderRadius = 2F;
            this.CheckPassword.BorderThickness = 1F;
            this.CheckPassword.CheckedColor = Color.DodgerBlue;
            this.CheckPassword.CheckMarkColor = Color.White;
            this.CheckPassword.Cursor = Cursors.Hand;
            this.CheckPassword.DrawUncheckedFill = false;
            this.CheckPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CheckPassword.Location = new Point(10, 132);
            this.CheckPassword.Margin = new Padding(0, 3, 3, 3);
            this.CheckPassword.MaxBorderRadius = 8F;
            this.CheckPassword.MaxBorderThickness = 4F;
            this.CheckPassword.Name = "CheckPassword";
            this.CheckPassword.Size = new Size(114, 21);
            this.CheckPassword.TabIndex = 3;
            this.CheckPassword.Text = "Þifreyi Göster";
            this.CheckPassword.UncheckedBackColor = Color.Transparent;
            this.CheckPassword.UncheckedBorderColor = Color.Gray;
            this.CheckPassword.UseVisualStyleBackColor = true;
            this.CheckPassword.CheckedChanged += new EventHandler(this.CheckPassword_CheckedChanged);
            // 
            // LabelPassword
            // 
            this.LabelPassword.AutoSize = true;
            this.LabelPassword.BackColor = Color.Transparent;
            this.LabelPassword.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelPassword.ImeMode = ImeMode.NoControl;
            this.LabelPassword.Location = new Point(7, 75);
            this.LabelPassword.Margin = new Padding(0, 0, 3, 0);
            this.LabelPassword.Name = "LabelPassword";
            this.LabelPassword.Size = new Size(41, 19);
            this.LabelPassword.TabIndex = 1;
            this.LabelPassword.Text = "Þifre:";
            // 
            // TxtPassword
            // 
            this.TxtPassword.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left)
            | AnchorStyles.Right)));
            this.TxtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.TxtPassword.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtPassword.Location = new Point(10, 97);
            this.TxtPassword.Margin = new Padding(3, 3, 3, 7);
            this.TxtPassword.MaxLength = 128;
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new Size(414, 25);
            this.TxtPassword.TabIndex = 2;
            // 
            // BtnLogin
            // 
            this.BtnLogin.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnLogin.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnLogin.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnLogin.BorderRadius = 10;
            this.BtnLogin.BorderSize = 0;
            this.BtnLogin.Cursor = Cursors.Hand;
            this.BtnLogin.Dock = DockStyle.Bottom;
            this.BtnLogin.FlatAppearance.BorderSize = 0;
            this.BtnLogin.FlatStyle = FlatStyle.Flat;
            this.BtnLogin.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnLogin.ForeColor = Color.White;
            this.BtnLogin.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnLogin.Location = new Point(10, 196);
            this.BtnLogin.Name = "BtnLogin";
            this.BtnLogin.Size = new Size(414, 35);
            this.BtnLogin.TabIndex = 4;
            this.BtnLogin.Text = "KAYDET";
            this.BtnLogin.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnLogin.TextColor = Color.White;
            this.BtnLogin.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnLogin.UseVisualStyleBackColor = false;
            this.BtnLogin.Click += new EventHandler(this.BtnLogin_Click);
            // 
            // LabelHeader
            // 
            this.LabelHeader.BackColor = Color.White;
            this.LabelHeader.BorderRadius = 5;
            this.LabelHeader.Dock = DockStyle.Top;
            this.LabelHeader.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelHeader.ImeMode = ImeMode.NoControl;
            this.LabelHeader.Location = new Point(10, 10);
            this.LabelHeader.Margin = new Padding(0, 0, 0, 30);
            this.LabelHeader.Name = "LabelHeader";
            this.LabelHeader.Size = new Size(414, 35);
            this.LabelHeader.TabIndex = 0;
            this.LabelHeader.Text = "GÝRÝÞ YAP";
            this.LabelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AstelLogin
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(434, 241);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.AstelLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AstelLogin";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AstelLogin";
            this.FormClosing += new FormClosingEventHandler(this.AstelLogin_FormClosing);
            this.Load += new EventHandler(this.AstelLogin_Load);
            this.Panel_BG.ResumeLayout(false);
            this.Panel_BG.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        private TSCustomCheckBox CheckPassword;
        internal Label LabelPassword;
        private TextBox TxtPassword;
        private TSCustomButton BtnLogin;
        internal TSCustomLabel LabelHeader;
    }
}