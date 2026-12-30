using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel.astel_modules
{
    partial class AstelChangePassword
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
            this.LabelNewPasswordRepeat = new Label();
            this.TxtNewPasswordRepeat = new TextBox();
            this.LabelNewPassword = new Label();
            this.TxtNewPassword = new TextBox();
            this.LabelCurrentPassword = new Label();
            this.TxtCurrentPassword = new TextBox();
            this.BtnChangePassword = new TSCustomButton();
            this.LabelHeader = new TSCustomLabel();
            this.Panel_BG.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.BackColor = Color.Transparent;
            this.Panel_BG.Controls.Add(this.CheckPassword);
            this.Panel_BG.Controls.Add(this.LabelNewPasswordRepeat);
            this.Panel_BG.Controls.Add(this.TxtNewPasswordRepeat);
            this.Panel_BG.Controls.Add(this.LabelNewPassword);
            this.Panel_BG.Controls.Add(this.TxtNewPassword);
            this.Panel_BG.Controls.Add(this.LabelCurrentPassword);
            this.Panel_BG.Controls.Add(this.TxtCurrentPassword);
            this.Panel_BG.Controls.Add(this.BtnChangePassword);
            this.Panel_BG.Controls.Add(this.LabelHeader);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(434, 356);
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
            this.CheckPassword.Location = new Point(10, 250);
            this.CheckPassword.Margin = new Padding(0, 3, 3, 3);
            this.CheckPassword.MaxBorderRadius = 8F;
            this.CheckPassword.MaxBorderThickness = 4F;
            this.CheckPassword.Name = "CheckPassword";
            this.CheckPassword.Size = new Size(114, 21);
            this.CheckPassword.TabIndex = 7;
            this.CheckPassword.Text = "Şifreyi Göster";
            this.CheckPassword.UncheckedBackColor = Color.Transparent;
            this.CheckPassword.UncheckedBorderColor = Color.Gray;
            this.CheckPassword.UseVisualStyleBackColor = true;
            this.CheckPassword.CheckedChanged += new EventHandler(this.CheckPassword_CheckedChanged);
            // 
            // LabelNewPasswordRepeat
            // 
            this.LabelNewPasswordRepeat.AutoSize = true;
            this.LabelNewPasswordRepeat.BackColor = Color.Transparent;
            this.LabelNewPasswordRepeat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelNewPasswordRepeat.ImeMode = ImeMode.NoControl;
            this.LabelNewPasswordRepeat.Location = new Point(7, 193);
            this.LabelNewPasswordRepeat.Margin = new Padding(0, 0, 3, 0);
            this.LabelNewPasswordRepeat.Name = "LabelNewPasswordRepeat";
            this.LabelNewPasswordRepeat.Size = new Size(114, 19);
            this.LabelNewPasswordRepeat.TabIndex = 5;
            this.LabelNewPasswordRepeat.Text = "Yeni Şifre Tekrar:";
            // 
            // TxtNewPasswordRepeat
            // 
            this.TxtNewPasswordRepeat.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TxtNewPasswordRepeat.BorderStyle = BorderStyle.FixedSingle;
            this.TxtNewPasswordRepeat.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtNewPasswordRepeat.Location = new Point(10, 215);
            this.TxtNewPasswordRepeat.Margin = new Padding(3, 3, 3, 7);
            this.TxtNewPasswordRepeat.MaxLength = 128;
            this.TxtNewPasswordRepeat.Name = "TxtNewPasswordRepeat";
            this.TxtNewPasswordRepeat.Size = new Size(414, 25);
            this.TxtNewPasswordRepeat.TabIndex = 6;
            // 
            // LabelNewPassword
            // 
            this.LabelNewPassword.AutoSize = true;
            this.LabelNewPassword.BackColor = Color.Transparent;
            this.LabelNewPassword.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelNewPassword.ImeMode = ImeMode.NoControl;
            this.LabelNewPassword.Location = new Point(7, 134);
            this.LabelNewPassword.Margin = new Padding(0, 0, 3, 0);
            this.LabelNewPassword.Name = "LabelNewPassword";
            this.LabelNewPassword.Size = new Size(71, 19);
            this.LabelNewPassword.TabIndex = 3;
            this.LabelNewPassword.Text = "Yeni Şifre:";
            // 
            // TxtNewPassword
            // 
            this.TxtNewPassword.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TxtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            this.TxtNewPassword.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtNewPassword.Location = new Point(10, 156);
            this.TxtNewPassword.Margin = new Padding(3, 3, 3, 12);
            this.TxtNewPassword.MaxLength = 128;
            this.TxtNewPassword.Name = "TxtNewPassword";
            this.TxtNewPassword.Size = new Size(414, 25);
            this.TxtNewPassword.TabIndex = 4;
            // 
            // LabelCurrentPassword
            // 
            this.LabelCurrentPassword.AutoSize = true;
            this.LabelCurrentPassword.BackColor = Color.Transparent;
            this.LabelCurrentPassword.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelCurrentPassword.ImeMode = ImeMode.NoControl;
            this.LabelCurrentPassword.Location = new Point(7, 75);
            this.LabelCurrentPassword.Margin = new Padding(0, 0, 3, 0);
            this.LabelCurrentPassword.Name = "LabelCurrentPassword";
            this.LabelCurrentPassword.Size = new Size(92, 19);
            this.LabelCurrentPassword.TabIndex = 1;
            this.LabelCurrentPassword.Text = "Mevcut Şifre:";
            // 
            // TxtCurrentPassword
            // 
            this.TxtCurrentPassword.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TxtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            this.TxtCurrentPassword.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtCurrentPassword.Location = new Point(10, 97);
            this.TxtCurrentPassword.Margin = new Padding(3, 3, 3, 12);
            this.TxtCurrentPassword.MaxLength = 128;
            this.TxtCurrentPassword.Name = "TxtCurrentPassword";
            this.TxtCurrentPassword.Size = new Size(414, 25);
            this.TxtCurrentPassword.TabIndex = 2;
            // 
            // BtnChangePassword
            // 
            this.BtnChangePassword.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnChangePassword.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnChangePassword.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnChangePassword.BorderRadius = 10;
            this.BtnChangePassword.BorderSize = 0;
            this.BtnChangePassword.Cursor = Cursors.Hand;
            this.BtnChangePassword.Dock = DockStyle.Bottom;
            this.BtnChangePassword.FlatAppearance.BorderSize = 0;
            this.BtnChangePassword.FlatStyle = FlatStyle.Flat;
            this.BtnChangePassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnChangePassword.ForeColor = Color.White;
            this.BtnChangePassword.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnChangePassword.Location = new Point(10, 311);
            this.BtnChangePassword.Name = "BtnChangePassword";
            this.BtnChangePassword.Size = new Size(414, 35);
            this.BtnChangePassword.TabIndex = 8;
            this.BtnChangePassword.Text = "KAYDET";
            this.BtnChangePassword.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnChangePassword.TextColor = Color.White;
            this.BtnChangePassword.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnChangePassword.UseVisualStyleBackColor = false;
            this.BtnChangePassword.Click += new EventHandler(this.BtnChangePassword_Click);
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
            this.LabelHeader.Text = "PAROLA DEĞİŞTİR";
            this.LabelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AstelChangePassword
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(434, 356);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.AstelLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AstelChangePassword";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AstelChangePassword";
            this.FormClosing += new FormClosingEventHandler(this.AspChangePassword_FormClosing);
            this.Load += new EventHandler(this.AstelChangePassword_Load);
            this.Panel_BG.ResumeLayout(false);
            this.Panel_BG.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        private TSCustomCheckBox CheckPassword;
        internal Label LabelNewPasswordRepeat;
        private TextBox TxtNewPasswordRepeat;
        internal Label LabelNewPassword;
        private TextBox TxtNewPassword;
        internal Label LabelCurrentPassword;
        private TextBox TxtCurrentPassword;
        private TSCustomButton BtnChangePassword;
        internal TSCustomLabel LabelHeader;
    }
}