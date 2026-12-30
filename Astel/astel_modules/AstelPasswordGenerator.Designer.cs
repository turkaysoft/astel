using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Astel.Properties;
namespace Astel.astel_modules
{
    partial class AstelPasswordGenerator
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
            this.BtnCopyPassword = new TSCustomButton();
            this.PassGenProLabel = new TSCustomLabel();
            this.PassGenProBG = new TSCustomPanel();
            this.PassGenProFE = new TSCustomPanel();
            this.Panel_Mode = new TSCustomPanel();
            this.LabelMode = new TSCustomLabel();
            this.RadioMixed = new TSCustomRadioButton();
            this.RadioWrite = new TSCustomRadioButton();
            this.RadioRead = new TSCustomRadioButton();
            this.Panel_Feature = new TSCustomPanel();
            this.LabelFeature = new TSCustomLabel();
            this.CheckSpecialChars = new TSCustomCheckBox();
            this.CheckNumeric = new TSCustomCheckBox();
            this.CheckLowercase = new TSCustomCheckBox();
            this.CheckUppercase = new TSCustomCheckBox();
            this.PassGenLenght = new TSCustomTrackBar();
            this.PassResultLabel = new TSCustomLabel();
            this.BtnGenPass = new TSCustomButton();
            this.PassLenghtLabel = new TSCustomLabel();
            this.LabelHeader = new TSCustomLabel();
            this.Panel_BG.SuspendLayout();
            this.PassGenProBG.SuspendLayout();
            this.Panel_Mode.SuspendLayout();
            this.Panel_Feature.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel_BG
            // 
            this.Panel_BG.Controls.Add(this.BtnCopyPassword);
            this.Panel_BG.Controls.Add(this.PassGenProLabel);
            this.Panel_BG.Controls.Add(this.PassGenProBG);
            this.Panel_BG.Controls.Add(this.Panel_Mode);
            this.Panel_BG.Controls.Add(this.Panel_Feature);
            this.Panel_BG.Controls.Add(this.PassGenLenght);
            this.Panel_BG.Controls.Add(this.PassResultLabel);
            this.Panel_BG.Controls.Add(this.BtnGenPass);
            this.Panel_BG.Controls.Add(this.PassLenghtLabel);
            this.Panel_BG.Controls.Add(this.LabelHeader);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 0);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(10);
            this.Panel_BG.Size = new Size(584, 525);
            this.Panel_BG.TabIndex = 0;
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
            this.BtnCopyPassword.Location = new Point(539, 374);
            this.BtnCopyPassword.Name = "BtnCopyPassword";
            this.BtnCopyPassword.Size = new Size(35, 40);
            this.BtnCopyPassword.TabIndex = 10;
            this.BtnCopyPassword.TextColor = Color.White;
            this.BtnCopyPassword.UseVisualStyleBackColor = false;
            this.BtnCopyPassword.Click += new EventHandler(this.BtnCopyPassword_Click);
            // 
            // PassGenProLabel
            // 
            this.PassGenProLabel.AutoSize = true;
            this.PassGenProLabel.BorderRadius = 0;
            this.PassGenProLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.PassGenProLabel.Location = new Point(10, 436);
            this.PassGenProLabel.Margin = new Padding(3, 3, 3, 5);
            this.PassGenProLabel.Name = "PassGenProLabel";
            this.PassGenProLabel.Size = new Size(108, 19);
            this.PassGenProLabel.TabIndex = 7;
            this.PassGenProLabel.Text = "Progress Label...";
            // 
            // PassGenProBG
            // 
            this.PassGenProBG.BackColor = Color.White;
            this.PassGenProBG.BorderColor = Color.DodgerBlue;
            this.PassGenProBG.BorderRadius = 4;
            this.PassGenProBG.BorderSize = 0;
            this.PassGenProBG.Controls.Add(this.PassGenProFE);
            this.PassGenProBG.Location = new Point(10, 422);
            this.PassGenProBG.Margin = new Padding(3, 3, 3, 5);
            this.PassGenProBG.Name = "PassGenProBG";
            this.PassGenProBG.Size = new Size(564, 8);
            this.PassGenProBG.TabIndex = 6;
            // 
            // PassGenProFE
            // 
            this.PassGenProFE.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.PassGenProFE.BorderColor = Color.DodgerBlue;
            this.PassGenProFE.BorderRadius = 4;
            this.PassGenProFE.BorderSize = 0;
            this.PassGenProFE.Dock = DockStyle.Left;
            this.PassGenProFE.Location = new Point(0, 0);
            this.PassGenProFE.Name = "PassGenProFE";
            this.PassGenProFE.Size = new Size(50, 8);
            this.PassGenProFE.TabIndex = 0;
            // 
            // Panel_Mode
            // 
            this.Panel_Mode.BackColor = Color.White;
            this.Panel_Mode.BorderColor = Color.DodgerBlue;
            this.Panel_Mode.BorderRadius = 5;
            this.Panel_Mode.BorderSize = 0;
            this.Panel_Mode.Controls.Add(this.LabelMode);
            this.Panel_Mode.Controls.Add(this.RadioMixed);
            this.Panel_Mode.Controls.Add(this.RadioWrite);
            this.Panel_Mode.Controls.Add(this.RadioRead);
            this.Panel_Mode.Location = new Point(295, 68);
            this.Panel_Mode.Margin = new Padding(3, 0, 0, 0);
            this.Panel_Mode.Name = "Panel_Mode";
            this.Panel_Mode.Padding = new Padding(10);
            this.Panel_Mode.Size = new Size(279, 195);
            this.Panel_Mode.TabIndex = 2;
            // 
            // LabelMode
            // 
            this.LabelMode.BackColor = SystemColors.Control;
            this.LabelMode.BorderRadius = 5;
            this.LabelMode.Dock = DockStyle.Top;
            this.LabelMode.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelMode.ImeMode = ImeMode.NoControl;
            this.LabelMode.Location = new Point(10, 10);
            this.LabelMode.Margin = new Padding(0, 0, 0, 10);
            this.LabelMode.Name = "LabelMode";
            this.LabelMode.Size = new Size(259, 35);
            this.LabelMode.TabIndex = 0;
            this.LabelMode.Text = "Mod Seç";
            this.LabelMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RadioMixed
            // 
            this.RadioMixed.AutoSize = true;
            this.RadioMixed.Checked = true;
            this.RadioMixed.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.RadioMixed.Cursor = Cursors.Hand;
            this.RadioMixed.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.RadioMixed.Location = new Point(10, 122);
            this.RadioMixed.Margin = new Padding(3, 3, 3, 10);
            this.RadioMixed.MinimumSize = new Size(0, 21);
            this.RadioMixed.Name = "RadioMixed";
            this.RadioMixed.Size = new Size(77, 24);
            this.RadioMixed.TabIndex = 3;
            this.RadioMixed.TabStop = true;
            this.RadioMixed.Text = "Karışık";
            this.RadioMixed.UnCheckedColor = Color.Gray;
            this.RadioMixed.UseVisualStyleBackColor = true;
            // 
            // RadioWrite
            // 
            this.RadioWrite.AutoSize = true;
            this.RadioWrite.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.RadioWrite.Cursor = Cursors.Hand;
            this.RadioWrite.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.RadioWrite.Location = new Point(10, 88);
            this.RadioWrite.Margin = new Padding(3, 3, 3, 10);
            this.RadioWrite.MinimumSize = new Size(0, 21);
            this.RadioWrite.Name = "RadioWrite";
            this.RadioWrite.Size = new Size(123, 24);
            this.RadioWrite.TabIndex = 2;
            this.RadioWrite.Text = "Yazması Kolay";
            this.RadioWrite.UnCheckedColor = Color.Gray;
            this.RadioWrite.UseVisualStyleBackColor = true;
            // 
            // RadioRead
            // 
            this.RadioRead.AutoSize = true;
            this.RadioRead.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.RadioRead.Cursor = Cursors.Hand;
            this.RadioRead.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.RadioRead.Location = new Point(10, 54);
            this.RadioRead.Margin = new Padding(3, 3, 3, 10);
            this.RadioRead.MinimumSize = new Size(0, 21);
            this.RadioRead.Name = "RadioRead";
            this.RadioRead.Size = new Size(128, 24);
            this.RadioRead.TabIndex = 1;
            this.RadioRead.Text = "Okuması Kolay";
            this.RadioRead.UnCheckedColor = Color.Gray;
            this.RadioRead.UseVisualStyleBackColor = true;
            // 
            // Panel_Feature
            // 
            this.Panel_Feature.BackColor = Color.White;
            this.Panel_Feature.BorderColor = Color.DodgerBlue;
            this.Panel_Feature.BorderRadius = 5;
            this.Panel_Feature.BorderSize = 0;
            this.Panel_Feature.Controls.Add(this.LabelFeature);
            this.Panel_Feature.Controls.Add(this.CheckSpecialChars);
            this.Panel_Feature.Controls.Add(this.CheckNumeric);
            this.Panel_Feature.Controls.Add(this.CheckLowercase);
            this.Panel_Feature.Controls.Add(this.CheckUppercase);
            this.Panel_Feature.Location = new Point(10, 68);
            this.Panel_Feature.Margin = new Padding(0, 0, 3, 0);
            this.Panel_Feature.Name = "Panel_Feature";
            this.Panel_Feature.Padding = new Padding(10);
            this.Panel_Feature.Size = new Size(279, 195);
            this.Panel_Feature.TabIndex = 1;
            // 
            // LabelFeature
            // 
            this.LabelFeature.BackColor = SystemColors.Control;
            this.LabelFeature.BorderRadius = 5;
            this.LabelFeature.Dock = DockStyle.Top;
            this.LabelFeature.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelFeature.ImeMode = ImeMode.NoControl;
            this.LabelFeature.Location = new Point(10, 10);
            this.LabelFeature.Margin = new Padding(0, 0, 0, 10);
            this.LabelFeature.Name = "LabelFeature";
            this.LabelFeature.Size = new Size(259, 35);
            this.LabelFeature.TabIndex = 0;
            this.LabelFeature.Text = "Özellik Seç";
            this.LabelFeature.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CheckSpecialChars
            // 
            this.CheckSpecialChars.AutoSize = true;
            this.CheckSpecialChars.BorderRadius = 2F;
            this.CheckSpecialChars.BorderThickness = 1F;
            this.CheckSpecialChars.Checked = true;
            this.CheckSpecialChars.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.CheckSpecialChars.CheckMarkColor = Color.White;
            this.CheckSpecialChars.CheckState = CheckState.Checked;
            this.CheckSpecialChars.Cursor = Cursors.Hand;
            this.CheckSpecialChars.DrawUncheckedFill = false;
            this.CheckSpecialChars.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CheckSpecialChars.Location = new Point(10, 160);
            this.CheckSpecialChars.Margin = new Padding(3, 3, 3, 10);
            this.CheckSpecialChars.MaxBorderRadius = 8F;
            this.CheckSpecialChars.MaxBorderThickness = 4F;
            this.CheckSpecialChars.Name = "CheckSpecialChars";
            this.CheckSpecialChars.Size = new Size(115, 21);
            this.CheckSpecialChars.TabIndex = 4;
            this.CheckSpecialChars.Text = "Özel Karakter";
            this.CheckSpecialChars.UncheckedBackColor = Color.Transparent;
            this.CheckSpecialChars.UncheckedBorderColor = Color.Gray;
            this.CheckSpecialChars.UseVisualStyleBackColor = true;
            // 
            // CheckNumeric
            // 
            this.CheckNumeric.AutoSize = true;
            this.CheckNumeric.BorderRadius = 2F;
            this.CheckNumeric.BorderThickness = 1F;
            this.CheckNumeric.Checked = true;
            this.CheckNumeric.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.CheckNumeric.CheckMarkColor = Color.White;
            this.CheckNumeric.CheckState = CheckState.Checked;
            this.CheckNumeric.Cursor = Cursors.Hand;
            this.CheckNumeric.DrawUncheckedFill = false;
            this.CheckNumeric.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CheckNumeric.Location = new Point(10, 126);
            this.CheckNumeric.Margin = new Padding(3, 3, 3, 10);
            this.CheckNumeric.MaxBorderRadius = 8F;
            this.CheckNumeric.MaxBorderThickness = 4F;
            this.CheckNumeric.Name = "CheckNumeric";
            this.CheckNumeric.Size = new Size(75, 21);
            this.CheckNumeric.TabIndex = 3;
            this.CheckNumeric.Text = "Rakam";
            this.CheckNumeric.UncheckedBackColor = Color.Transparent;
            this.CheckNumeric.UncheckedBorderColor = Color.Gray;
            this.CheckNumeric.UseVisualStyleBackColor = true;
            // 
            // CheckLowercase
            // 
            this.CheckLowercase.AutoSize = true;
            this.CheckLowercase.BorderRadius = 2F;
            this.CheckLowercase.BorderThickness = 1F;
            this.CheckLowercase.Checked = true;
            this.CheckLowercase.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.CheckLowercase.CheckMarkColor = Color.White;
            this.CheckLowercase.CheckState = CheckState.Checked;
            this.CheckLowercase.Cursor = Cursors.Hand;
            this.CheckLowercase.DrawUncheckedFill = false;
            this.CheckLowercase.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CheckLowercase.Location = new Point(10, 92);
            this.CheckLowercase.Margin = new Padding(3, 3, 3, 10);
            this.CheckLowercase.MaxBorderRadius = 8F;
            this.CheckLowercase.MaxBorderThickness = 4F;
            this.CheckLowercase.Name = "CheckLowercase";
            this.CheckLowercase.Size = new Size(101, 21);
            this.CheckLowercase.TabIndex = 2;
            this.CheckLowercase.Text = "Küçük Harf";
            this.CheckLowercase.UncheckedBackColor = Color.Transparent;
            this.CheckLowercase.UncheckedBorderColor = Color.Gray;
            this.CheckLowercase.UseVisualStyleBackColor = true;
            // 
            // CheckUppercase
            // 
            this.CheckUppercase.AutoSize = true;
            this.CheckUppercase.BorderRadius = 2F;
            this.CheckUppercase.BorderThickness = 1F;
            this.CheckUppercase.Checked = true;
            this.CheckUppercase.CheckedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.CheckUppercase.CheckMarkColor = Color.White;
            this.CheckUppercase.CheckState = CheckState.Checked;
            this.CheckUppercase.Cursor = Cursors.Hand;
            this.CheckUppercase.DrawUncheckedFill = false;
            this.CheckUppercase.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.CheckUppercase.Location = new Point(10, 58);
            this.CheckUppercase.Margin = new Padding(3, 3, 3, 10);
            this.CheckUppercase.MaxBorderRadius = 8F;
            this.CheckUppercase.MaxBorderThickness = 4F;
            this.CheckUppercase.Name = "CheckUppercase";
            this.CheckUppercase.Size = new Size(102, 21);
            this.CheckUppercase.TabIndex = 1;
            this.CheckUppercase.Text = "Büyük Harf";
            this.CheckUppercase.UncheckedBackColor = Color.Transparent;
            this.CheckUppercase.UncheckedBorderColor = Color.Gray;
            this.CheckUppercase.UseVisualStyleBackColor = true;
            // 
            // PassGenLenght
            // 
            this.PassGenLenght.BackColor = Color.White;
            this.PassGenLenght.BorderRadius = 5;
            this.PassGenLenght.Cursor = Cursors.Hand;
            this.PassGenLenght.Location = new Point(10, 321);
            this.PassGenLenght.Margin = new Padding(3, 3, 3, 5);
            this.PassGenLenght.Maximum = 48;
            this.PassGenLenght.Minimum = 8;
            this.PassGenLenght.Name = "PassGenLenght";
            this.PassGenLenght.Size = new Size(564, 45);
            this.PassGenLenght.TabIndex = 4;
            this.PassGenLenght.Text = "tsCustomTrackBar1";
            this.PassGenLenght.ThumbBorderColor = Color.DimGray;
            this.PassGenLenght.ThumbBorderThickness = 0F;
            this.PassGenLenght.ThumbColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.PassGenLenght.ThumbHoverColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.PassGenLenght.ThumbPressedColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.PassGenLenght.ThumbRadius = 10F;
            this.PassGenLenght.TrackColor = Color.LightGray;
            this.PassGenLenght.TrackFillColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.PassGenLenght.TrackHeight = 8F;
            this.PassGenLenght.TrackRadius = 5F;
            this.PassGenLenght.Value = 15;
            this.PassGenLenght.Vertical = false;
            this.PassGenLenght.ValueChanged += new EventHandler(this.PassGenLenght_ValueChanged);
            // 
            // PassResultLabel
            // 
            this.PassResultLabel.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PassResultLabel.BackColor = Color.White;
            this.PassResultLabel.BorderRadius = 5;
            this.PassResultLabel.Cursor = Cursors.Default;
            this.PassResultLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            this.PassResultLabel.Location = new Point(10, 374);
            this.PassResultLabel.Margin = new Padding(3, 3, 5, 5);
            this.PassResultLabel.Name = "PassResultLabel";
            this.PassResultLabel.Padding = new Padding(10, 0, 10, 0);
            this.PassResultLabel.Size = new Size(521, 40);
            this.PassResultLabel.TabIndex = 5;
            this.PassResultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnGenPass
            // 
            this.BtnGenPass.BackColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnGenPass.BackgroundColor = Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(122)))), ((int)(((byte)(25)))));
            this.BtnGenPass.BorderColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnGenPass.BorderRadius = 10;
            this.BtnGenPass.BorderSize = 0;
            this.BtnGenPass.Cursor = Cursors.Hand;
            this.BtnGenPass.Dock = DockStyle.Bottom;
            this.BtnGenPass.FlatAppearance.BorderSize = 0;
            this.BtnGenPass.FlatStyle = FlatStyle.Flat;
            this.BtnGenPass.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnGenPass.ForeColor = Color.White;
            this.BtnGenPass.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnGenPass.Location = new Point(10, 480);
            this.BtnGenPass.Margin = new Padding(3, 20, 3, 3);
            this.BtnGenPass.Name = "BtnGenPass";
            this.BtnGenPass.Size = new Size(564, 35);
            this.BtnGenPass.TabIndex = 8;
            this.BtnGenPass.Text = "KAYDET";
            this.BtnGenPass.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnGenPass.TextColor = Color.White;
            this.BtnGenPass.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnGenPass.UseVisualStyleBackColor = false;
            this.BtnGenPass.Click += new EventHandler(this.BtnGenPass_Click);
            // 
            // PassLenghtLabel
            // 
            this.PassLenghtLabel.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.PassLenghtLabel.BackColor = Color.White;
            this.PassLenghtLabel.BorderRadius = 5;
            this.PassLenghtLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.PassLenghtLabel.Location = new Point(10, 271);
            this.PassLenghtLabel.Margin = new Padding(3, 8, 3, 5);
            this.PassLenghtLabel.Name = "PassLenghtLabel";
            this.PassLenghtLabel.Padding = new Padding(10, 0, 10, 0);
            this.PassLenghtLabel.Size = new Size(564, 42);
            this.PassLenghtLabel.TabIndex = 3;
            this.PassLenghtLabel.Text = "Parola Uzunluğu:";
            this.PassLenghtLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LabelHeader
            // 
            this.LabelHeader.BackColor = Color.White;
            this.LabelHeader.BorderRadius = 5;
            this.LabelHeader.Dock = DockStyle.Top;
            this.LabelHeader.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.LabelHeader.ImeMode = ImeMode.NoControl;
            this.LabelHeader.Location = new Point(10, 10);
            this.LabelHeader.Margin = new Padding(0, 0, 0, 20);
            this.LabelHeader.Name = "LabelHeader";
            this.LabelHeader.Size = new Size(564, 38);
            this.LabelHeader.TabIndex = 0;
            this.LabelHeader.Text = "Parola Oluştur";
            this.LabelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AstelPasswordGenerator
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(584, 525);
            this.Controls.Add(this.Panel_BG);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.AstelLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AstelPasswordGenerator";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AstelPasswordGenerator";
            this.Load += new EventHandler(this.AstelPasswordGenerator_Load);
            this.Panel_BG.ResumeLayout(false);
            this.Panel_BG.PerformLayout();
            this.PassGenProBG.ResumeLayout(false);
            this.Panel_Mode.ResumeLayout(false);
            this.Panel_Mode.PerformLayout();
            this.Panel_Feature.ResumeLayout(false);
            this.Panel_Feature.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel Panel_BG;
        private TSCustomLabel PassResultLabel;
        private TSCustomPanel Panel_Feature;
        internal TSCustomLabel LabelFeature;
        private TSCustomCheckBox CheckSpecialChars;
        private TSCustomCheckBox CheckNumeric;
        private TSCustomCheckBox CheckLowercase;
        private TSCustomCheckBox CheckUppercase;
        private TSCustomPanel Panel_Mode;
        internal TSCustomLabel LabelMode;
        private TSCustomRadioButton RadioMixed;
        private TSCustomRadioButton RadioWrite;
        private TSCustomRadioButton RadioRead;
        private TSCustomButton BtnGenPass;
        private TSCustomLabel PassLenghtLabel;
        internal TSCustomLabel LabelHeader;
        private TSCustomTrackBar PassGenLenght;
        private TSCustomPanel PassGenProBG;
        private TSCustomLabel PassGenProLabel;
        private TSCustomPanel PassGenProFE;
        private TSCustomButton BtnCopyPassword;
    }
}