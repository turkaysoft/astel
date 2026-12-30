using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel.astel_modules
{
    partial class AstelSignIn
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
            this.BtnSignIn = new TSCustomButton();
            this.LabelPasswordRepeat = new Label();
            this.TxtPasswordRepeat = new TextBox();
            this.LabelPassword = new Label();
            this.TxtPassword = new TextBox();
            this.LabelHeader = new TSCustomLabel();
            this.Panel_BG.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.BackColor = Color.Transparent;
            this.Panel_BG.Controls.Add(this.CheckPassword);
            this.Panel_BG.Controls.Add(this.BtnSignIn);
            this.Panel_BG.Controls.Add(this.LabelPasswordRepeat);
            this.Panel_BG.Controls.Add(this.TxtPasswordRepeat);
            this.Panel_BG.Controls.Add(this.LabelPassword);
            this.Panel_BG.Controls.Add(this.TxtPassword);
            this.Panel_BG.Controls.Add(this.LabelHeader);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(434, 301);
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
            this.CheckPassword.Location = new Point(10, 191);
            this.CheckPassword.Margin = new Padding(0, 3, 3, 3);
            this.CheckPassword.MaxBorderRadius = 8F;
            this.CheckPassword.MaxBorderThickness = 4F;
            this.CheckPassword.Name = "CheckPassword";
            this.CheckPassword.Size = new Size(114, 21);
            this.CheckPassword.TabIndex = 5;
            this.CheckPassword.Text = "Þifreyi Göster";
            this.CheckPassword.UncheckedBackColor = Color.Transparent;
            this.CheckPassword.UncheckedBorderColor = Color.Gray;
            this.CheckPassword.UseVisualStyleBackColor = true;
            this.CheckPassword.CheckedChanged += new EventHandler(this.CheckPassword_CheckedChanged);
            // 
            // BtnSignIn
            // 
            this.BtnSignIn.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnSignIn.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnSignIn.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnSignIn.BorderRadius = 10;
            this.BtnSignIn.BorderSize = 0;
            this.BtnSignIn.Cursor = Cursors.Hand;
            this.BtnSignIn.Dock = DockStyle.Bottom;
            this.BtnSignIn.FlatAppearance.BorderSize = 0;
            this.BtnSignIn.FlatStyle = FlatStyle.Flat;
            this.BtnSignIn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnSignIn.ForeColor = Color.White;
            this.BtnSignIn.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnSignIn.Location = new Point(10, 256);
            this.BtnSignIn.Name = "BtnSignIn";
            this.BtnSignIn.Size = new Size(414, 35);
            this.BtnSignIn.TabIndex = 6;
            this.BtnSignIn.Text = "KAYDET";
            this.BtnSignIn.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnSignIn.TextColor = Color.White;
            this.BtnSignIn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSignIn.UseVisualStyleBackColor = false;
            this.BtnSignIn.Click += new EventHandler(this.BtnSignIn_Click);
            // 
            // LabelPasswordRepeat
            // 
            this.LabelPasswordRepeat.AutoSize = true;
            this.LabelPasswordRepeat.BackColor = Color.Transparent;
            this.LabelPasswordRepeat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelPasswordRepeat.ImeMode = ImeMode.NoControl;
            this.LabelPasswordRepeat.Location = new Point(7, 134);
            this.LabelPasswordRepeat.Margin = new Padding(0, 0, 3, 0);
            this.LabelPasswordRepeat.Name = "LabelPasswordRepeat";
            this.LabelPasswordRepeat.Size = new Size(84, 19);
            this.LabelPasswordRepeat.TabIndex = 3;
            this.LabelPasswordRepeat.Text = "Þifre Tekrar:";
            // 
            // TxtPasswordRepeat
            // 
            this.TxtPasswordRepeat.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TxtPasswordRepeat.BorderStyle = BorderStyle.FixedSingle;
            this.TxtPasswordRepeat.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TxtPasswordRepeat.Location = new Point(10, 156);
            this.TxtPasswordRepeat.Margin = new Padding(3, 3, 3, 7);
            this.TxtPasswordRepeat.MaxLength = 128;
            this.TxtPasswordRepeat.Name = "TxtPasswordRepeat";
            this.TxtPasswordRepeat.Size = new Size(414, 25);
            this.TxtPasswordRepeat.TabIndex = 4;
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
            this.TxtPassword.Margin = new Padding(3, 3, 3, 12);
            this.TxtPassword.MaxLength = 128;
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new Size(414, 25);
            this.TxtPassword.TabIndex = 2;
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
            this.LabelHeader.Text = "ÞÝFRE BELÝRLE";
            this.LabelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AstelSignIn
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(434, 301);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.AstelLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AstelSignIn";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AstelSignIn";
            this.FormClosing += new FormClosingEventHandler(this.AstelSignIn_FormClosing);
            this.Load += new EventHandler(this.AstelSignIn_Load);
            this.Panel_BG.ResumeLayout(false);
            this.Panel_BG.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        private TSCustomCheckBox CheckPassword;
        private TSCustomButton BtnSignIn;
        internal Label LabelPasswordRepeat;
        private TextBox TxtPasswordRepeat;
        internal Label LabelPassword;
        private TextBox TxtPassword;
        internal TSCustomLabel LabelHeader;
    }
}