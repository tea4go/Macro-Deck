
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SuchByte.MacroDeck.GUI.CustomControls.ButtonEditor
{
    partial class EventSelector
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
            eventsList = new FlowLayoutPanel();
            btnAddEvent = new ButtonPrimary();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            //
            // eventsList
            //
            eventsList.AutoScroll = true;
            eventsList.Dock = DockStyle.Top;
            eventsList.FlowDirection = FlowDirection.TopDown;
            eventsList.WrapContents = false;
            eventsList.Location = new Point(3, 3);
            eventsList.Margin = new Padding(0);
            eventsList.Name = "eventsList";
            eventsList.Size = new Size(869, 490);
            eventsList.TabIndex = 4;
            // 
            // btnAddEvent
            // 
            btnAddEvent.BorderRadius = 8;
            btnAddEvent.Cursor = Cursors.Hand;
            btnAddEvent.FlatAppearance.BorderSize = 0;
            btnAddEvent.FlatStyle = FlatStyle.Flat;
            btnAddEvent.Font = new Font("Tahoma", 12F);
            btnAddEvent.ForeColor = Color.White;
            btnAddEvent.HoverColor = Color.FromArgb(0, 89, 184);
            btnAddEvent.Icon = null;
            btnAddEvent.Location = new Point(6, 7);
            btnAddEvent.Name = "btnAddEvent";
            btnAddEvent.Progress = 0;
            btnAddEvent.ProgressColor = Color.FromArgb(0, 46, 94);
            btnAddEvent.Size = new Size(165, 42);
            btnAddEvent.TabIndex = 6;
            btnAddEvent.Text = "+ Event";
            btnAddEvent.UseMnemonic = false;
            btnAddEvent.UseVisualStyleBackColor = false;
            btnAddEvent.UseWindowsAccentColor = true;
            btnAddEvent.WriteProgress = true;
            btnAddEvent.Click += BtnAddEvent_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(65, 65, 65);
            flowLayoutPanel1.Controls.Add(eventsList);
            flowLayoutPanel1.Controls.Add(btnAddEvent);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(5, 5);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(3);
            flowLayoutPanel1.Size = new Size(869, 531);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // EventSelector
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(65, 65, 65);
            Controls.Add(flowLayoutPanel1);
            Font = new Font("Tahoma", 9F);
            ForeColor = Color.White;
            Name = "EventSelector";
            Padding = new Padding(5);
            Size = new Size(879, 541);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private FlowLayoutPanel eventsList;
        private ButtonPrimary btnAddEvent;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
