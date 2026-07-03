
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
            // radioFixed
            //
            // 两个 tab radio 水平居中排在顶部：view 宽 857，各 167 宽，间距 6，总宽 340
            // 起点 X = (857 - 340) / 2 = 258。Anchor=Top 让宿主变宽时相对水平居中
            radioFixed.Anchor = AnchorStyles.Top;
            radioFixed.Checked = true;
            radioFixed.Cursor = Cursors.Hand;
            radioFixed.Location = new Point(258, 22);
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
            radioRandom.Anchor = AnchorStyles.Top;
            radioRandom.Cursor = Cursors.Hand;
            radioRandom.Location = new Point(431, 22);
            radioRandom.Name = "radioRandom";
            radioRandom.Size = new Size(167, 44);
            radioRandom.TabIndex = 2;
            radioRandom.Text = "Random";
            radioRandom.UseVisualStyleBackColor = true;
            radioRandom.CheckedChanged += RadioRandom_CheckedChanged;
            //
            // btnChangeColor
            //
            // 100x100 调色板按钮居中在 tab 下方：X = (857 - 100) / 2 = 378
            btnChangeColor.Anchor = AnchorStyles.Top;
            btnChangeColor.BackColor = Color.FromArgb(35, 35, 35);
            btnChangeColor.BackgroundImage = Resources.Palette;
            btnChangeColor.BackgroundImageLayout = ImageLayout.Center;
            btnChangeColor.Column = 0;
            btnChangeColor.Cursor = Cursors.Hand;
            btnChangeColor.ForegroundImage = null;
            btnChangeColor.Location = new Point(378, 96);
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
            // ActionButtonSetBackgroundColorActionConfigView
            //
            // 关掉 AutoScaleMode.Font：字体族/字号变化时 WinForms 按字体基线比例缩放绝对坐标，
            // 会把整个布局挤到右下角。改成 None 后坐标固定
            AutoScaleMode = AutoScaleMode.None;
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
