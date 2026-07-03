
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SuchByte.MacroDeck.GUI.CustomControls;
using SuchByte.MacroDeck.Properties;

namespace SuchByte.MacroDeck.InternalPlugins.ActionButtonPlugin.Views
{
    partial class ActionButtonSetBackgroundColorActionConfigView
    {
        /// <summary> 
        /// Erforderliche Designervariable.
        /// </summary>
        private IContainer components = null;

        /// <summary> 
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Komponenten-Designer generierter Code

        /// <summary> 
        /// Erforderliche Methode für die Designerunterstützung. 
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            btnChangeColor = new RoundedButton();
            radioFixed = new TabRadioButton();
            radioRandom = new TabRadioButton();
            ((ISupportInitialize)btnChangeColor).BeginInit();
            SuspendLayout();
            // 
            // btnChangeColor
            // 
            btnChangeColor.BackColor = Color.FromArgb(35, 35, 35);
            btnChangeColor.BackgroundImage = Resources.Palette;
            btnChangeColor.BackgroundImageLayout = ImageLayout.Center;
            btnChangeColor.Column = 0;
            btnChangeColor.Cursor = Cursors.Hand;
            btnChangeColor.ForegroundImage = null;
            btnChangeColor.Location = new Point(378, 191);
            btnChangeColor.Name = "btnChangeColor";
            btnChangeColor.Radius = 40;
            btnChangeColor.Row = 0;
            btnChangeColor.ShowGIFIndicator = false;
            btnChangeColor.ShowKeyboardHotkeyIndicator = false;
            btnChangeColor.Size = new Size(100, 100);
            btnChangeColor.SizeMode = PictureBoxSizeMode.StretchImage;
            btnChangeColor.TabIndex = 0;
            btnChangeColor.TabStop = false;
            btnChangeColor.Click += BtnChangeColor_Click;
            // 
            // radioFixed
            // 
            radioFixed.Checked = true;
            radioFixed.Cursor = Cursors.Hand;
            radioFixed.Location = new Point(258, 119);
            radioFixed.Name = "radioFixed";
            radioFixed.Size = new Size(167, 44);
            radioFixed.TabIndex = 1;
            radioFixed.TabStop = true;
            radioFixed.Text = "Fixed";
            radioFixed.UseVisualStyleBackColor = true;
            radioFixed.CheckedChanged += RadioFixed_CheckedChanged;
            // 
            // radioRandom
            // 
            radioRandom.Cursor = Cursors.Hand;
            radioRandom.Location = new Point(431, 119);
            radioRandom.Name = "radioRandom";
            radioRandom.Size = new Size(167, 44);
            radioRandom.TabIndex = 2;
            radioRandom.Text = "Random";
            radioRandom.UseVisualStyleBackColor = true;
            radioRandom.CheckedChanged += RadioRandom_CheckedChanged;
            // 
            // ActionButtonSetBackgroundColorActionConfigView
            // 
            AutoScaleDimensions = new SizeF(16F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(radioRandom);
            Controls.Add(radioFixed);
            Controls.Add(btnChangeColor);
            Name = "ActionButtonSetBackgroundColorActionConfigView";
            Load += ActionButtonSetBackgroundColorActionConfigView_Load;
            ((ISupportInitialize)btnChangeColor).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private RoundedButton btnChangeColor;
        private TabRadioButton radioFixed;
        private TabRadioButton radioRandom;
    }
}
