using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel.astel_modules{
    partial class AstelCSVExportPrompt{
        private IContainer components = null;

        protected override void Dispose(bool disposing){
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent(){
            this.Panel_BG = new Panel();
            this.BtnContinue = new TSCustomButton();
            this.LabelFirefoxNote = new Label();
            this.RadioApplePasswords = new TSCustomRadioButton();
            this.RadioFirefox = new TSCustomRadioButton();
            this.RadioStandard = new TSCustomRadioButton();
            this.LabelPrompt = new Label();
            this.LabelHeader = new TSCustomLabel();
            this.Panel_BG.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.BackColor = Color.Transparent;
            this.Panel_BG.Controls.Add(this.BtnContinue);
            this.Panel_BG.Controls.Add(this.LabelFirefoxNote);
            this.Panel_BG.Controls.Add(this.RadioApplePasswords);
            this.Panel_BG.Controls.Add(this.RadioFirefox);
            this.Panel_BG.Controls.Add(this.RadioStandard);
            this.Panel_BG.Controls.Add(this.LabelPrompt);
            this.Panel_BG.Controls.Add(this.LabelHeader);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(664, 320);
            this.Panel_BG.TabIndex = 0;
            // 
            // BtnContinue
            // 
            this.BtnContinue.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnContinue.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnContinue.BorderColor = Color.DodgerBlue;
            this.BtnContinue.BorderRadius = 8;
            this.BtnContinue.BorderSize = 0;
            this.BtnContinue.Cursor = Cursors.Hand;
            this.BtnContinue.DialogResult = DialogResult.OK;
            this.BtnContinue.Dock = DockStyle.Bottom;
            this.BtnContinue.FlatAppearance.BorderSize = 0;
            this.BtnContinue.FlatStyle = FlatStyle.Flat;
            this.BtnContinue.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.BtnContinue.ForeColor = Color.White;
            this.BtnContinue.Location = new Point(10, 274);
            this.BtnContinue.Name = "BtnContinue";
            this.BtnContinue.Size = new Size(644, 36);
            this.BtnContinue.TabIndex = 6;
            this.BtnContinue.Text = "Continue";
            this.BtnContinue.TextColor = Color.White;
            this.BtnContinue.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnContinue.UseVisualStyleBackColor = false;
            this.BtnContinue.Click += new EventHandler(this.BtnContinue_Click);
            // 
            // LabelFirefoxNote
            // 
            this.LabelFirefoxNote.BackColor = Color.Transparent;
            this.LabelFirefoxNote.Font = new Font("Segoe UI", 10F);
            this.LabelFirefoxNote.Location = new Point(14, 222);
            this.LabelFirefoxNote.Name = "LabelFirefoxNote";
            this.LabelFirefoxNote.Size = new Size(640, 34);
            this.LabelFirefoxNote.TabIndex = 5;
            this.LabelFirefoxNote.Text = "Firefox does not support notes; notes will not be exported.";
            this.LabelFirefoxNote.TextAlign = ContentAlignment.MiddleLeft;
            this.LabelFirefoxNote.Visible = false;
            // 
            // RadioApplePasswords
            // 
            this.RadioApplePasswords.AutoSize = true;
            this.RadioApplePasswords.BackColor = Color.Transparent;
            this.RadioApplePasswords.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.RadioApplePasswords.Cursor = Cursors.Hand;
            this.RadioApplePasswords.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.RadioApplePasswords.Location = new Point(14, 183);
            this.RadioApplePasswords.Margin = new Padding(2, 5, 2, 7);
            this.RadioApplePasswords.Name = "RadioApplePasswords";
            this.RadioApplePasswords.Size = new Size(214, 24);
            this.RadioApplePasswords.TabIndex = 4;
            this.RadioApplePasswords.Text = "Apple Passwords / Safari CSV";
            this.RadioApplePasswords.UnCheckedColor = Color.Gray;
            this.RadioApplePasswords.UseVisualStyleBackColor = false;
            // 
            // RadioFirefox
            // 
            this.RadioFirefox.AutoSize = true;
            this.RadioFirefox.BackColor = Color.Transparent;
            this.RadioFirefox.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.RadioFirefox.Cursor = Cursors.Hand;
            this.RadioFirefox.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.RadioFirefox.Location = new Point(14, 148);
            this.RadioFirefox.Margin = new Padding(2, 5, 2, 7);
            this.RadioFirefox.Name = "RadioFirefox";
            this.RadioFirefox.Size = new Size(106, 24);
            this.RadioFirefox.TabIndex = 3;
            this.RadioFirefox.Text = "Firefox CSV";
            this.RadioFirefox.UnCheckedColor = Color.Gray;
            this.RadioFirefox.UseVisualStyleBackColor = false;
            this.RadioFirefox.CheckedChanged += new EventHandler(this.RadioFirefox_CheckedChanged);
            // 
            // RadioStandard
            // 
            this.RadioStandard.AutoSize = true;
            this.RadioStandard.BackColor = Color.Transparent;
            this.RadioStandard.Checked = true;
            this.RadioStandard.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.RadioStandard.Cursor = Cursors.Hand;
            this.RadioStandard.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.RadioStandard.Location = new Point(14, 113);
            this.RadioStandard.Margin = new Padding(2, 5, 2, 7);
            this.RadioStandard.Name = "RadioStandard";
            this.RadioStandard.Size = new Size(254, 24);
            this.RadioStandard.TabIndex = 2;
            this.RadioStandard.TabStop = true;
            this.RadioStandard.Text = "Standard CSV (Astel, Chrome, Edge)";
            this.RadioStandard.UnCheckedColor = Color.Gray;
            this.RadioStandard.UseVisualStyleBackColor = false;
            // 
            // LabelPrompt
            // 
            this.LabelPrompt.BackColor = Color.Transparent;
            this.LabelPrompt.Font = new Font("Segoe UI", 10F);
            this.LabelPrompt.Location = new Point(14, 56);
            this.LabelPrompt.Name = "LabelPrompt";
            this.LabelPrompt.Size = new Size(640, 48);
            this.LabelPrompt.TabIndex = 1;
            this.LabelPrompt.Text = "Choose the CSV format for the app where you want to import your passwords.";
            this.LabelPrompt.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelHeader
            // 
            this.LabelHeader.BackColor = Color.White;
            this.LabelHeader.BorderRadius = 5;
            this.LabelHeader.Dock = DockStyle.Top;
            this.LabelHeader.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.LabelHeader.Location = new Point(10, 10);
            this.LabelHeader.Name = "LabelHeader";
            this.LabelHeader.Size = new Size(644, 36);
            this.LabelHeader.TabIndex = 0;
            this.LabelHeader.Text = "CSV Export Format";
            this.LabelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AstelCSVExportPrompt
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(664, 320);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.AstelLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AstelCSVExportPrompt";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "CSV Export Format";
            this.Load += new EventHandler(this.AstelCSVExportPrompt_Load);
            this.Panel_BG.ResumeLayout(false);
            this.Panel_BG.PerformLayout();
            this.ResumeLayout(false);

        }

        private Panel Panel_BG;
        private TSCustomLabel LabelHeader;
        private Label LabelPrompt;
        private TSCustomRadioButton RadioStandard;
        private TSCustomRadioButton RadioFirefox;
        private TSCustomRadioButton RadioApplePasswords;
        private Label LabelFirefoxNote;
        private TSCustomButton BtnContinue;
    }
}
