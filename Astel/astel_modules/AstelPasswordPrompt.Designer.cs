using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel.astel_modules
{
    partial class AstelPasswordPrompt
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
            this.BtnUnlock = new TSCustomButton();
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
            this.Panel_BG.Controls.Add(this.BtnUnlock);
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
            this.CheckPassword.Text = "Show Password";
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
            this.LabelPassword.Size = new Size(70, 19);
            this.LabelPassword.TabIndex = 1;
            this.LabelPassword.Text = "Password:";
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
            // BtnUnlock
            // 
            this.BtnUnlock.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnUnlock.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnUnlock.BorderColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnUnlock.BorderRadius = 10;
            this.BtnUnlock.BorderSize = 0;
            this.BtnUnlock.Cursor = Cursors.Hand;
            this.BtnUnlock.Dock = DockStyle.Bottom;
            this.BtnUnlock.FlatAppearance.BorderSize = 0;
            this.BtnUnlock.FlatStyle = FlatStyle.Flat;
            this.BtnUnlock.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnUnlock.ForeColor = Color.White;
            this.BtnUnlock.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnUnlock.Location = new Point(10, 196);
            this.BtnUnlock.Name = "BtnUnlock";
            this.BtnUnlock.Size = new Size(414, 35);
            this.BtnUnlock.TabIndex = 4;
            this.BtnUnlock.Text = "UNLOCK";
            this.BtnUnlock.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnUnlock.TextColor = Color.White;
            this.BtnUnlock.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnUnlock.UseVisualStyleBackColor = false;
            this.BtnUnlock.Click += new EventHandler(this.BtnUnlock_Click);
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
            this.LabelHeader.Text = "UNLOCK VAULT";
            this.LabelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AstelPasswordPrompt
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
            this.Name = "AstelPasswordPrompt";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AstelPasswordPrompt";
            this.FormClosing += new FormClosingEventHandler(this.AstelPasswordPrompt_FormClosing);
            this.Load += new EventHandler(this.AstelPasswordPrompt_Load);
            this.Panel_BG.ResumeLayout(false);
            this.Panel_BG.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        private TSCustomCheckBox CheckPassword;
        internal Label LabelPassword;
        private TextBox TxtPassword;
        private TSCustomButton BtnUnlock;
        internal TSCustomLabel LabelHeader;
    }
}