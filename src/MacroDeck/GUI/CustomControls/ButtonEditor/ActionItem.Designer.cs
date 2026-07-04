using System.ComponentModel;
using SuchByte.MacroDeck.Properties;

namespace SuchByte.MacroDeck.GUI.CustomControls.ButtonEditor
{
    partial class ActionItem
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
            lblPlugin = new Label();
            btnRemove = new PictureButton();
            btnEdit = new PictureButton();
            btnDown = new PictureButton();
            btnUp = new PictureButton();
            panelEdit = new FlowLayoutPanel();
            lblAction = new Label();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblConfigurationSummary = new Label();
            ((ISupportInitialize)btnRemove).BeginInit();
            ((ISupportInitialize)btnEdit).BeginInit();
            ((ISupportInitialize)btnDown).BeginInit();
            ((ISupportInitialize)btnUp).BeginInit();
            panelEdit.SuspendLayout();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblPlugin
            // 
            lblPlugin.AutoSize = true;
            lblPlugin.Font = new Font("Tahoma", 11.25F, FontStyle.Bold);
            lblPlugin.Location = new Point(0, 0);
            lblPlugin.MinimumSize = new Size(0, 22);
            lblPlugin.Name = "lblPlugin";
            lblPlugin.Size = new Size(348, 28);
            lblPlugin.TabIndex = 1;
            lblPlugin.Text = "Macro-Deck OBS-WebSocket";
            lblPlugin.TextAlign = ContentAlignment.MiddleLeft;
            lblPlugin.UseMnemonic = false;
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemove.BackColor = Color.Transparent;
            btnRemove.BackgroundImage = Resources.Delete_Normal;
            btnRemove.BackgroundImageLayout = ImageLayout.Stretch;
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.Font = new Font("Tahoma", 9.75F);
            btnRemove.ForeColor = Color.White;
            btnRemove.HoverImage = Resources.Delete_Hover;
            btnRemove.Location = new Point(94, 0);
            btnRemove.Margin = new Padding(2, 0, 2, 0);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(25, 25);
            btnRemove.TabIndex = 2;
            btnRemove.TabStop = false;
            btnRemove.Click += BtnRemove_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BackColor = Color.Transparent;
            btnEdit.BackgroundImage = Resources.Edit_Normal;
            btnEdit.BackgroundImageLayout = ImageLayout.Stretch;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Font = new Font("Tahoma", 9.75F);
            btnEdit.ForeColor = Color.White;
            btnEdit.HoverImage = Resources.Edit_Hover;
            btnEdit.Location = new Point(65, 0);
            btnEdit.Margin = new Padding(2, 0, 2, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(25, 25);
            btnEdit.TabIndex = 3;
            btnEdit.TabStop = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDown
            // 
            btnDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDown.BackColor = Color.Transparent;
            btnDown.BackgroundImage = Resources.Arrow_Down_Normal;
            btnDown.BackgroundImageLayout = ImageLayout.Stretch;
            btnDown.Cursor = Cursors.Hand;
            btnDown.Font = new Font("Tahoma", 9.75F);
            btnDown.ForeColor = Color.White;
            btnDown.HoverImage = Resources.Arrow_Down_Hover;
            btnDown.Location = new Point(36, 0);
            btnDown.Margin = new Padding(2, 0, 2, 0);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(25, 25);
            btnDown.TabIndex = 4;
            btnDown.TabStop = false;
            btnDown.Click += btnDown_Click;
            // 
            // btnUp
            // 
            btnUp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUp.BackColor = Color.Transparent;
            btnUp.BackgroundImage = Resources.Arrow_Up_Normal;
            btnUp.BackgroundImageLayout = ImageLayout.Stretch;
            btnUp.Cursor = Cursors.Hand;
            btnUp.Font = new Font("Tahoma", 9.75F);
            btnUp.ForeColor = Color.White;
            btnUp.HoverImage = Resources.Arrow_Up_Hover;
            btnUp.Location = new Point(7, 0);
            btnUp.Margin = new Padding(2, 0, 2, 0);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(25, 25);
            btnUp.TabIndex = 5;
            btnUp.TabStop = false;
            btnUp.Click += btnUp_Click;
            // 
            // panelEdit
            // 
            panelEdit.Controls.Add(btnRemove);
            panelEdit.Controls.Add(btnEdit);
            panelEdit.Controls.Add(btnDown);
            panelEdit.Controls.Add(btnUp);
            panelEdit.Dock = DockStyle.Right;
            panelEdit.FlowDirection = FlowDirection.RightToLeft;
            panelEdit.Location = new Point(1239, 2);
            panelEdit.Name = "panelEdit";
            panelEdit.Size = new Size(121, 46);
            panelEdit.TabIndex = 6;
            // 
            // lblAction
            // 
            lblAction.AutoSize = true;
            lblAction.Font = new Font("Tahoma", 11.25F);
            lblAction.Location = new Point(0, 21);
            lblAction.MinimumSize = new Size(0, 22);
            lblAction.Name = "lblAction";
            lblAction.Size = new Size(75, 28);
            lblAction.TabIndex = 7;
            lblAction.Text = "Action";
            lblAction.TextAlign = ContentAlignment.MiddleLeft;
            lblAction.UseMnemonic = false;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.Controls.Add(lblPlugin);
            panel1.Controls.Add(lblAction);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(351, 49);
            panel1.TabIndex = 8;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(218, 107, 138);
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(lblConfigurationSummary);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(2, 2);
            flowLayoutPanel1.Margin = new Padding(0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1237, 46);
            flowLayoutPanel1.TabIndex = 9;
            // 
            // lblConfigurationSummary
            // 
            lblConfigurationSummary.Anchor = AnchorStyles.None;
            lblConfigurationSummary.Location = new Point(354, 3);
            lblConfigurationSummary.Name = "lblConfigurationSummary";
            lblConfigurationSummary.Size = new Size(481, 43);
            lblConfigurationSummary.TabIndex = 9;
            lblConfigurationSummary.Text = "ConfigurationSummary";
            lblConfigurationSummary.TextAlign = ContentAlignment.MiddleLeft;
            lblConfigurationSummary.UseMnemonic = false;
            // 
            // ActionItem
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(8, 107, 138);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panelEdit);
            Font = new Font("Tahoma", 9F);
            ForeColor = Color.White;
            Margin = new Padding(0, 3, 0, 3);
            Name = "ActionItem";
            Padding = new Padding(2);
            Size = new Size(1362, 50);
            Load += ActionItem_Load;
            ((ISupportInitialize)btnRemove).EndInit();
            ((ISupportInitialize)btnEdit).EndInit();
            ((ISupportInitialize)btnDown).EndInit();
            ((ISupportInitialize)btnUp).EndInit();
            panelEdit.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private Label lblPlugin;
        private PictureButton btnRemove;
        private PictureButton btnEdit;
        private PictureButton btnDown;
        private PictureButton btnUp;
        private FlowLayoutPanel panelEdit;
        private Label lblAction;
        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblConfigurationSummary;
    }
}
