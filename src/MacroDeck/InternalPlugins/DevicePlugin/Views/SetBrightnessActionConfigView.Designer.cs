
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SuchByte.MacroDeck.GUI.CustomControls;

namespace SuchByte.MacroDeck.InternalPlugins.DevicePlugin.Views
{
    partial class SetBrightnessActionConfigView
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
            this.radioFixedDevice = new RadioButton();
            this.radioCurrentDevice = new RadioButton();
            this.lblBrightness = new Label();
            this.lblDevice = new Label();
            this.devicesList = new RoundedComboBox();
            this.brightness = new TrackBar();
            ((ISupportInitialize)(this.brightness)).BeginInit();
            this.SuspendLayout();
            //
            // lblDevice
            //
            this.lblDevice.AutoSize = false;
            this.lblDevice.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblDevice.Location = new Point(20, 22);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new Size(100, 30);
            this.lblDevice.TabIndex = 8;
            this.lblDevice.Text = "Device";
            this.lblDevice.TextAlign = ContentAlignment.MiddleLeft;
            //
            // radioCurrentDevice
            //
            // 关闭 AutoSize：文本 radio 和纯圆点 radio 若都 AutoSize，高度不同(约 25 vs 13)
            // 会让两个 radio 圆点的垂直中心线错位。固定 Height=30 后 WinForms 会把圆点/文本
            // 垂直居中在同一行高里，视觉上齐平
            this.radioCurrentDevice.AutoSize = false;
            this.radioCurrentDevice.Checked = true;
            this.radioCurrentDevice.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioCurrentDevice.Location = new Point(140, 22);
            this.radioCurrentDevice.Name = "radioCurrentDevice";
            this.radioCurrentDevice.Size = new Size(210, 30);
            this.radioCurrentDevice.TabIndex = 10;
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
            this.radioFixedDevice.TabIndex = 11;
            this.radioFixedDevice.TextAlign = ContentAlignment.MiddleLeft;
            this.radioFixedDevice.UseVisualStyleBackColor = true;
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
            this.devicesList.TabIndex = 6;
            this.devicesList.SelectedIndexChanged += new EventHandler(this.DevicesList_SelectedIndexChanged);
            //
            // lblBrightness
            //
            this.lblBrightness.AutoSize = false;
            this.lblBrightness.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            // Y=77 与 brightness TrackBar (Y=70, Height=45, 中心 y≈92) 中心对齐
            this.lblBrightness.Location = new Point(20, 77);
            this.lblBrightness.Name = "lblBrightness";
            this.lblBrightness.Size = new Size(100, 30);
            this.lblBrightness.TabIndex = 9;
            this.lblBrightness.Text = "Brightness";
            this.lblBrightness.TextAlign = ContentAlignment.MiddleLeft;
            //
            // brightness
            //
            this.brightness.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.brightness.Location = new Point(140, 70);
            this.brightness.Minimum = 1;
            this.brightness.Name = "brightness";
            this.brightness.Size = new Size(697, 45);
            this.brightness.TabIndex = 12;
            this.brightness.TickStyle = TickStyle.None;
            this.brightness.Value = 10;
            this.brightness.Scroll += new EventHandler(this.Brightness_Scroll);
            //
            // SetBrightnessActionConfigView
            //
            // 关掉 AutoScaleMode.Font：字体族/字号变化时 WinForms 按字体基线(10, 23)比例
            // 缩放所有绝对坐标，会把控件位置整体挤压漂移。改成 None 后坐标固定
            this.AutoScaleMode = AutoScaleMode.None;
            this.Controls.Add(this.brightness);
            this.Controls.Add(this.radioFixedDevice);
            this.Controls.Add(this.radioCurrentDevice);
            this.Controls.Add(this.lblBrightness);
            this.Controls.Add(this.lblDevice);
            this.Controls.Add(this.devicesList);
            this.Name = "SetBrightnessActionConfigView";
            this.Load += new EventHandler(this.SetBrightnessActionConfigView_Load);
            ((ISupportInitialize)(this.brightness)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private RadioButton radioFixedDevice;
        private RadioButton radioCurrentDevice;
        private Label lblBrightness;
        private Label lblDevice;
        private RoundedComboBox devicesList;
        private TrackBar brightness;
    }
}
