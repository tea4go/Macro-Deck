using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SuchByte.MacroDeck.GUI.CustomControls;

namespace SuchByte.MacroDeck.InternalPlugins.DevicePlugin.Views
{
    partial class SetProfileActionConfigView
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
            this.devicesList = new RoundedComboBox();
            this.profilesList = new RoundedComboBox();
            this.lblDevice = new Label();
            this.lblProfile = new Label();
            this.radioCurrentDevice = new RadioButton();
            this.radioFixedDevice = new RadioButton();
            this.SuspendLayout();
            //
            // lblDevice
            //
            this.lblDevice.AutoSize = true;
            this.lblDevice.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblDevice.Location = new Point(20, 25);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.TabIndex = 2;
            this.lblDevice.Text = "Device";
            this.lblDevice.TextAlign = ContentAlignment.MiddleLeft;
            //
            // radioCurrentDevice
            //
            // 关闭 AutoSize：文本 radio 和纯圆点 radio 的 AutoSize 结果高度不一样（文本约 25、
            // 无文本约 13），会让它们与相邻 devicesList(34) 的垂直中心线错位。固定 Height=30
            // 后 WinForms 会把圆点/文本垂直居中在同一行高里，视觉上齐平
            this.radioCurrentDevice.AutoSize = false;
            this.radioCurrentDevice.Checked = true;
            this.radioCurrentDevice.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioCurrentDevice.Location = new Point(140, 22);
            this.radioCurrentDevice.Name = "radioCurrentDevice";
            this.radioCurrentDevice.Size = new Size(210, 30);
            this.radioCurrentDevice.TabIndex = 4;
            this.radioCurrentDevice.TabStop = true;
            this.radioCurrentDevice.Text = "Where executed";
            this.radioCurrentDevice.TextAlign = ContentAlignment.MiddleLeft;
            this.radioCurrentDevice.UseVisualStyleBackColor = true;
            //
            // radioFixedDevice
            //
            this.radioFixedDevice.AutoSize = false;
            this.radioFixedDevice.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioFixedDevice.Location = new Point(360, 22);
            this.radioFixedDevice.Name = "radioFixedDevice";
            this.radioFixedDevice.Size = new Size(20, 30);
            this.radioFixedDevice.TabIndex = 5;
            this.radioFixedDevice.TextAlign = ContentAlignment.MiddleLeft;
            this.radioFixedDevice.UseVisualStyleBackColor = true;
            this.radioFixedDevice.CheckedChanged += new EventHandler(this.radioFixedDevice_CheckedChanged);
            //
            // devicesList
            //
            this.devicesList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.devicesList.BackColor = Color.FromArgb(65, 65, 65);
            this.devicesList.Cursor = Cursors.Hand;
            this.devicesList.DropDownStyle = ComboBoxStyle.DropDownList;
            this.devicesList.Enabled = false;
            this.devicesList.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.devicesList.Icon = null;
            this.devicesList.Location = new Point(400, 20);
            this.devicesList.Name = "devicesList";
            this.devicesList.Padding = new Padding(8, 2, 8, 2);
            this.devicesList.SelectedIndex = -1;
            this.devicesList.SelectedItem = null;
            this.devicesList.Size = new Size(437, 34);
            this.devicesList.TabIndex = 0;
            //
            // lblProfile
            //
            this.lblProfile.AutoSize = true;
            this.lblProfile.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblProfile.Location = new Point(20, 75);
            this.lblProfile.Name = "lblProfile";
            this.lblProfile.TabIndex = 3;
            this.lblProfile.Text = "Profile";
            this.lblProfile.TextAlign = ContentAlignment.MiddleLeft;
            //
            // profilesList
            //
            this.profilesList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.profilesList.BackColor = Color.FromArgb(65, 65, 65);
            this.profilesList.Cursor = Cursors.Hand;
            this.profilesList.DropDownStyle = ComboBoxStyle.DropDownList;
            this.profilesList.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.profilesList.Icon = null;
            this.profilesList.Location = new Point(140, 70);
            this.profilesList.Name = "profilesList";
            this.profilesList.Padding = new Padding(8, 2, 8, 2);
            this.profilesList.SelectedIndex = -1;
            this.profilesList.SelectedItem = null;
            this.profilesList.Size = new Size(697, 34);
            this.profilesList.TabIndex = 1;
            //
            // SetProfileActionConfigView
            //
            // 关掉 AutoScaleMode.Font：字体族/字号变化时 WinForms 按字体基线(10, 23)比例
            // 缩放所有绝对坐标，会把两行控件挤成一团。改成 None 后坐标固定，配合 AutoSize +
            // Anchor 让文本长度不同的语言（Where executed / 执行位置）也能自适应
            this.AutoScaleMode = AutoScaleMode.None;
            this.Controls.Add(this.radioFixedDevice);
            this.Controls.Add(this.radioCurrentDevice);
            this.Controls.Add(this.lblProfile);
            this.Controls.Add(this.lblDevice);
            this.Controls.Add(this.profilesList);
            this.Controls.Add(this.devicesList);
            this.Name = "SetProfileActionConfigView";
            this.Load += new EventHandler(this.SetProfileActionConfigView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private RoundedComboBox devicesList;
        private RoundedComboBox profilesList;
        private Label lblDevice;
        private Label lblProfile;
        private RadioButton radioCurrentDevice;
        private RadioButton radioFixedDevice;
    }
}
