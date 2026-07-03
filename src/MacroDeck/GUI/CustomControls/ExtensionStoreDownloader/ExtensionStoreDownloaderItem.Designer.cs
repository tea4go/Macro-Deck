
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SuchByte.MacroDeck.Properties;

namespace SuchByte.MacroDeck.GUI.CustomControls.ExtensionStoreDownloader
{
    partial class ExtensionStoreDownloaderItem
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
            if (disposing)
            {
                this.extensionIcon.BackgroundImage?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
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
            extensionIcon = new PictureBox();
            lblPackageName = new Label();
            lblStatus = new Label();
            progressBar = new ButtonPrimary();
            btnAbort = new PictureButton();
            ((ISupportInitialize)extensionIcon).BeginInit();
            ((ISupportInitialize)btnAbort).BeginInit();
            SuspendLayout();
            // 
            // extensionIcon
            // 
            extensionIcon.BackgroundImageLayout = ImageLayout.Stretch;
            extensionIcon.Location = new Point(8, 8);
            extensionIcon.Name = "extensionIcon";
            extensionIcon.Size = new Size(59, 59);
            extensionIcon.TabIndex = 0;
            extensionIcon.TabStop = false;
            // 
            // lblPackageName
            // 
            lblPackageName.AutoEllipsis = true;
            lblPackageName.Font = new Font("Tahoma", 11.25F, FontStyle.Bold);
            lblPackageName.ForeColor = Color.White;
            lblPackageName.Location = new Point(73, 10);
            lblPackageName.Name = "lblPackageName";
            lblPackageName.Size = new Size(474, 26);
            lblPackageName.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoEllipsis = true;
            lblStatus.Font = new Font("Tahoma", 9F);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(73, 45);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(262, 26);
            lblStatus.TabIndex = 2;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.BorderRadius = 8;
            progressBar.Cursor = Cursors.Hand;
            progressBar.Enabled = false;
            progressBar.FlatAppearance.BorderSize = 0;
            progressBar.FlatStyle = FlatStyle.Flat;
            progressBar.Font = new Font("Tahoma", 9.75F);
            progressBar.ForeColor = Color.White;
            progressBar.HoverColor = Color.Empty;
            progressBar.Icon = null;
            progressBar.Location = new Point(341, 38);
            progressBar.Name = "progressBar";
            progressBar.Progress = 0;
            progressBar.ProgressColor = Color.FromArgb(0, 103, 205);
            progressBar.Size = new Size(177, 37);
            progressBar.TabIndex = 3;
            progressBar.UseVisualStyleBackColor = true;
            progressBar.UseWindowsAccentColor = true;
            progressBar.Visible = false;
            progressBar.WriteProgress = true;
            // 
            // btnAbort
            // 
            btnAbort.BackColor = Color.Transparent;
            btnAbort.BackgroundImage = Resources.Close_Normal;
            btnAbort.BackgroundImageLayout = ImageLayout.Stretch;
            btnAbort.Cursor = Cursors.Hand;
            btnAbort.HoverImage = Resources.Close_Hover;
            btnAbort.Location = new Point(524, 45);
            btnAbort.Name = "btnAbort";
            btnAbort.Size = new Size(23, 23);
            btnAbort.TabIndex = 4;
            btnAbort.TabStop = false;
            btnAbort.Click += BtnAbort_Click;
            // 
            // ExtensionStoreDownloaderItem
            // 
            // 关掉 AutoScaleMode.Font：Item 尺寸固定 555×83，字体族变化时按 (10F,22F) 基线
            // 缩放坐标会让 btnAbort / progressBar 跑出边界
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(65, 65, 65);
            Controls.Add(btnAbort);
            Controls.Add(progressBar);
            Controls.Add(lblStatus);
            Controls.Add(lblPackageName);
            Controls.Add(extensionIcon);
            Font = new Font("Tahoma", 9F);
            Name = "ExtensionStoreDownloaderItem";
            Size = new Size(555, 83);
            Load += ExtensionStoreDownloaderItem_Load;
            ((ISupportInitialize)extensionIcon).EndInit();
            ((ISupportInitialize)btnAbort).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private PictureBox extensionIcon;
        private Label lblPackageName;
        private Label lblStatus;
        private ButtonPrimary progressBar;
        private PictureButton btnAbort;
    }
}
