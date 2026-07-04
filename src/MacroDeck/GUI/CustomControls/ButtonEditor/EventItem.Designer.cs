
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SuchByte.MacroDeck.Interfaces;
using SuchByte.MacroDeck.Properties;

namespace SuchByte.MacroDeck.GUI.CustomControls.ButtonEditor
{
    partial class EventItem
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
            foreach (IActionConditionItem actionItem in this.actionsList.Controls)
            {
                actionItem.OnRemoveClick -= this.RemoveClicked;
                actionItem.OnEditClick -= this.EditClicked;
                actionItem.OnMoveUpClick -= this.MoveUpClicked;
                actionItem.OnMoveDownClick -= this.MoveDownClicked;

            }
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
            components = new Container();
            eventBox = new RoundedComboBox();
            lblTrigger = new Label();
            btnRemove = new ButtonPrimary();
            addItemContextMenu = new ContextMenuStrip(components);
            menuItemAction = new ToolStripMenuItem();
            menuItemCondition = new ToolStripMenuItem();
            menuItemDelay = new ToolStripMenuItem();
            btnAdd = new PictureButton();
            actionsList = new FlowLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            eventParameter = new RoundedComboBox();
            addItemContextMenu.SuspendLayout();
            ((ISupportInitialize)btnAdd).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // eventBox
            // 
            eventBox.BackColor = Color.FromArgb(65, 65, 65);
            eventBox.Cursor = Cursors.Hand;
            eventBox.DropDownStyle = ComboBoxStyle.DropDownList;
            eventBox.Font = new Font("Tahoma", 9.75F);
            eventBox.Icon = null;
            eventBox.Location = new Point(108, 15);
            eventBox.Margin = new Padding(4, 5, 4, 5);
            eventBox.Name = "eventBox";
            eventBox.SelectedIndex = -1;
            eventBox.SelectedItem = null;
            eventBox.Size = new Size(350, 42);
            eventBox.TabIndex = 7;
            eventBox.SelectedIndexChanged += EventBox_SelectedIndexChanged;
            // 
            // lblTrigger
            // 
            lblTrigger.Font = new Font("Tahoma", 9.75F);
            lblTrigger.Location = new Point(9, 22);
            lblTrigger.Name = "lblTrigger";
            lblTrigger.Size = new Size(91, 28);
            lblTrigger.TabIndex = 6;
            lblTrigger.Text = "Trigger";
            lblTrigger.TextAlign = ContentAlignment.MiddleLeft;
            lblTrigger.UseMnemonic = false;
            // 
            // btnRemove
            // 
            btnRemove.BorderRadius = 8;
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Tahoma", 9.75F);
            btnRemove.ForeColor = Color.White;
            btnRemove.HoverColor = Color.FromArgb(0, 89, 184);
            btnRemove.Icon = Resources.Delete_Normal;
            btnRemove.Location = new Point(812, 18);
            btnRemove.Name = "btnRemove";
            btnRemove.Progress = 0;
            btnRemove.ProgressColor = Color.FromArgb(0, 46, 94);
            btnRemove.Size = new Size(35, 37);
            btnRemove.TabIndex = 2;
            btnRemove.TabStop = false;
            btnRemove.UseMnemonic = false;
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.UseWindowsAccentColor = true;
            btnRemove.WriteProgress = true;
            btnRemove.Click += BtnRemove_Click;
            // 
            // addItemContextMenu
            // 
            addItemContextMenu.BackColor = Color.FromArgb(45, 45, 45);
            addItemContextMenu.Font = new Font("Tahoma", 14.25F);
            addItemContextMenu.ImageScalingSize = new Size(24, 24);
            addItemContextMenu.Items.AddRange(new ToolStripItem[] { menuItemAction, menuItemCondition, menuItemDelay });
            addItemContextMenu.LayoutStyle = ToolStripLayoutStyle.Table;
            addItemContextMenu.Name = "addItemContextMenu";
            addItemContextMenu.ShowImageMargin = false;
            addItemContextMenu.Size = new Size(187, 130);
            // 
            // menuItemAction
            // 
            menuItemAction.ForeColor = Color.White;
            menuItemAction.Name = "menuItemAction";
            menuItemAction.Size = new Size(186, 42);
            menuItemAction.Text = "Action";
            menuItemAction.Click += MenuItemAction_Click;
            // 
            // menuItemCondition
            // 
            menuItemCondition.ForeColor = Color.White;
            menuItemCondition.Name = "menuItemCondition";
            menuItemCondition.Size = new Size(186, 42);
            menuItemCondition.Text = "Condition";
            menuItemCondition.Click += MenuItemCondition_Click;
            // 
            // menuItemDelay
            // 
            menuItemDelay.ForeColor = Color.White;
            menuItemDelay.Name = "menuItemDelay";
            menuItemDelay.Size = new Size(186, 42);
            menuItemDelay.Text = "Delay";
            menuItemDelay.Click += MenuItemDelay_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Left;
            btnAdd.BackColor = Color.Transparent;
            btnAdd.BackgroundImage = Resources.Create_Normal;
            btnAdd.BackgroundImageLayout = ImageLayout.Stretch;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Tahoma", 12F);
            btnAdd.ForeColor = Color.White;
            btnAdd.HoverImage = Resources.Create_Hover;
            btnAdd.Location = new Point(5, 15);
            btnAdd.Margin = new Padding(5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(45, 48);
            btnAdd.TabIndex = 9;
            btnAdd.TabStop = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // actionsList
            // 
            actionsList.AutoSize = true;
            actionsList.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            actionsList.Location = new Point(0, 0);
            actionsList.Margin = new Padding(0);
            actionsList.MaximumSize = new Size(840, 0);
            actionsList.MinimumSize = new Size(840, 1);
            actionsList.Name = "actionsList";
            actionsList.Padding = new Padding(0, 0, 0, 10);
            actionsList.Size = new Size(840, 10);
            actionsList.TabIndex = 8;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Controls.Add(actionsList);
            flowLayoutPanel1.Controls.Add(btnAdd);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(10, 71);
            flowLayoutPanel1.Margin = new Padding(0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(840, 68);
            flowLayoutPanel1.TabIndex = 13;
            // 
            // eventParameter
            // 
            eventParameter.BackColor = Color.FromArgb(65, 65, 65);
            eventParameter.Cursor = Cursors.Hand;
            eventParameter.DropDownStyle = ComboBoxStyle.DropDownList;
            eventParameter.Font = new Font("Tahoma", 9.75F);
            eventParameter.Icon = null;
            eventParameter.Location = new Point(466, 15);
            eventParameter.Margin = new Padding(4, 5, 4, 5);
            eventParameter.Name = "eventParameter";
            eventParameter.SelectedIndex = -1;
            eventParameter.SelectedItem = null;
            eventParameter.Size = new Size(348, 42);
            eventParameter.TabIndex = 14;
            // 
            // EventItem
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(eventParameter);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btnRemove);
            Controls.Add(eventBox);
            Controls.Add(lblTrigger);
            Font = new Font("Tahoma", 9F);
            ForeColor = Color.White;
            Margin = new Padding(0, 3, 0, 3);
            MinimumSize = new Size(0, 84);
            Name = "EventItem";
            Size = new Size(850, 149);
            Load += EventItem_Load;
            addItemContextMenu.ResumeLayout(false);
            ((ISupportInitialize)btnAdd).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private RoundedComboBox eventBox;
        private Label lblTrigger;
        private ButtonPrimary btnRemove;
        private ContextMenuStrip addItemContextMenu;
        private ToolStripMenuItem menuItemAction;
        private ToolStripMenuItem menuItemCondition;
        private ToolStripMenuItem menuItemDelay;
        private PictureButton btnAdd;
        private FlowLayoutPanel actionsList;
        private FlowLayoutPanel flowLayoutPanel1;
        private RoundedComboBox eventParameter;
    }
}
