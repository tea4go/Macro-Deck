
using System.ComponentModel;
using System.Windows.Forms;
using SuchByte.MacroDeck.GUI.CustomControls;

namespace SuchByte.MacroDeck.GUI.Dialogs
{
    partial class VariableDialog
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
            variableType = new RoundedComboBox();
            lblType = new Label();
            btnOk = new ButtonPrimary();
            lblName = new Label();
            variableName = new RoundedTextBox();
            lblValue = new Label();
            variableValue = new RoundedTextBox();
            lblDescription = new Label();
            variableDescription = new RoundedTextBox();
            btnDelete = new LinkLabel();
            SuspendLayout();
            // 
            // variableType
            // 
            variableType.BackColor = Color.FromArgb(65, 65, 65);
            variableType.Cursor = Cursors.Hand;
            variableType.DropDownStyle = ComboBoxStyle.DropDownList;
            variableType.Font = new Font("Tahoma", 12F);
            variableType.Icon = null;
            variableType.Location = new Point(108, 15);
            variableType.Margin = new Padding(0);
            variableType.Name = "variableType";
            variableType.SelectedIndex = -1;
            variableType.SelectedItem = null;
            variableType.Size = new Size(418, 38);
            variableType.TabIndex = 3;
            variableType.SelectedIndexChanged += variableType_SelectedIndexChanged;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Tahoma", 12F);
            lblType.Location = new Point(15, 21);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(73, 29);
            lblType.TabIndex = 4;
            lblType.Text = "Type:";
            lblType.UseMnemonic = false;
            //
            // btnOk
            //
            btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOk.AutoSize = true;
            btnOk.BorderRadius = 8;
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Tahoma", 9.75F);
            btnOk.ForeColor = Color.White;
            btnOk.HoverColor = Color.FromArgb(0, 89, 184);
            btnOk.Icon = null;
            btnOk.Location = new Point(387, 409);
            btnOk.Margin = new Padding(4, 4, 4, 4);
            btnOk.Name = "btnOk";
            btnOk.Progress = 0;
            btnOk.ProgressColor = Color.FromArgb(0, 46, 94);
            btnOk.Size = new Size(140, 56);
            btnOk.TabIndex = 5;
            btnOk.Text = "Ok";
            btnOk.UseMnemonic = false;
            btnOk.UseVisualStyleBackColor = false;
            btnOk.UseWindowsAccentColor = true;
            btnOk.WriteProgress = true;
            btnOk.Click += BtnOk_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Tahoma", 12F);
            lblName.Location = new Point(15, 75);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(83, 29);
            lblName.TabIndex = 6;
            lblName.Text = "Name:";
            lblName.UseMnemonic = false;
            // 
            // variableName
            // 
            variableName.BackColor = Color.FromArgb(65, 65, 65);
            variableName.Cursor = Cursors.Hand;
            variableName.Font = new Font("Tahoma", 12F);
            variableName.ForeColor = Color.White;
            variableName.Icon = null;
            variableName.Location = new Point(108, 66);
            variableName.Margin = new Padding(4, 4, 4, 4);
            variableName.MaxCharacters = 32767;
            variableName.Multiline = false;
            variableName.Name = "variableName";
            variableName.Padding = new Padding(12, 8, 12, 8);
            variableName.PasswordChar = false;
            variableName.PlaceHolderColor = Color.Gray;
            variableName.PlaceHolderText = "";
            variableName.ReadOnly = false;
            variableName.ScrollBars = ScrollBars.None;
            variableName.SelectionStart = 0;
            variableName.Size = new Size(418, 45);
            variableName.TabIndex = 7;
            variableName.TextAlignment = HorizontalAlignment.Left;
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.Font = new Font("Tahoma", 12F);
            lblValue.Location = new Point(15, 136);
            lblValue.Margin = new Padding(4, 0, 4, 0);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(79, 29);
            lblValue.TabIndex = 8;
            lblValue.Text = "Value:";
            lblValue.UseMnemonic = false;
            // 
            // variableValue
            // 
            variableValue.BackColor = Color.FromArgb(65, 65, 65);
            variableValue.Cursor = Cursors.Hand;
            variableValue.Font = new Font("Tahoma", 12F);
            variableValue.ForeColor = Color.White;
            variableValue.Icon = null;
            variableValue.Location = new Point(108, 128);
            variableValue.Margin = new Padding(4, 4, 4, 4);
            variableValue.MaxCharacters = 32767;
            variableValue.Multiline = false;
            variableValue.Name = "variableValue";
            variableValue.Padding = new Padding(12, 8, 12, 8);
            variableValue.PasswordChar = false;
            variableValue.PlaceHolderColor = Color.Gray;
            variableValue.PlaceHolderText = "";
            variableValue.ReadOnly = false;
            variableValue.ScrollBars = ScrollBars.None;
            variableValue.SelectionStart = 0;
            variableValue.Size = new Size(418, 45);
            variableValue.TabIndex = 9;
            variableValue.TextAlignment = HorizontalAlignment.Left;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Tahoma", 12F);
            lblDescription.Location = new Point(15, 192);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(138, 29);
            lblDescription.TabIndex = 11;
            lblDescription.Text = "Description:";
            lblDescription.UseMnemonic = false;
            //
            // variableDescription
            //
            variableDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            variableDescription.BackColor = Color.FromArgb(65, 65, 65);
            variableDescription.Font = new Font("Tahoma", 12F);
            variableDescription.ForeColor = Color.White;
            variableDescription.Icon = null;
            variableDescription.Location = new Point(15, 230);
            variableDescription.Margin = new Padding(4, 4, 4, 4);
            variableDescription.MaxCharacters = 32767;
            variableDescription.Multiline = true;
            variableDescription.Name = "variableDescription";
            variableDescription.Padding = new Padding(12, 8, 12, 8);
            variableDescription.PasswordChar = false;
            variableDescription.PlaceHolderColor = Color.Gray;
            variableDescription.PlaceHolderText = "";
            variableDescription.ReadOnly = false;
            variableDescription.ScrollBars = ScrollBars.None;
            variableDescription.SelectionStart = 0;
            variableDescription.Size = new Size(512, 171);
            variableDescription.TabIndex = 12;
            variableDescription.TextAlignment = HorizontalAlignment.Left;
            //
            // btnDelete
            //
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDelete.AutoSize = true;
            btnDelete.LinkColor = Color.Silver;
            btnDelete.Location = new Point(15, 425);
            btnDelete.Margin = new Padding(4, 0, 4, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(146, 24);
            btnDelete.TabIndex = 10;
            btnDelete.TabStop = true;
            btnDelete.Text = "Delete variable";
            btnDelete.UseMnemonic = false;
            btnDelete.LinkClicked += BtnDelete_LinkClicked;
            // 
            // VariableDialog
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(544, 472);
            Controls.Add(btnDelete);
            Controls.Add(variableDescription);
            Controls.Add(lblDescription);
            Controls.Add(variableValue);
            Controls.Add(lblValue);
            Controls.Add(variableName);
            Controls.Add(lblName);
            Controls.Add(btnOk);
            Controls.Add(lblType);
            Controls.Add(variableType);
            Margin = new Padding(6, 9, 6, 9);
            MinimumSize = new Size(530, 283);
            Name = "VariableDialog";
            Padding = new Padding(3, 3, 3, 3);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Variable";
            Load += VariableDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private RoundedComboBox variableType;
        private Label lblType;
        private ButtonPrimary btnOk;
        private Label lblName;
        private RoundedTextBox variableName;
        private Label lblValue;
        private RoundedTextBox variableValue;
        private Label lblDescription;
        private RoundedTextBox variableDescription;
        private LinkLabel btnDelete;
    }
}