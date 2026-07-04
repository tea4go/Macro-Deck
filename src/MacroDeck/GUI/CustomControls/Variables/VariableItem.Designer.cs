using System.ComponentModel;
using System.Windows.Forms;
using SuchByte.MacroDeck.GUI.CustomControls;
using SuchByte.MacroDeck.Properties;

namespace SuchByte.MacroDeck.GUI.CustomControls.Variables
{
    partial class VariableItem
    {
        // 注意：删除按钮从 PictureButton 改为 ButtonPrimary，风格与编辑按钮 (...) 一致，
        // 蓝色圆角背景 + Icon 铺满显示白色垃圾桶（Delete_Normal.png 是透明背景）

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
            components = new Container();
            lblName = new TextBox();
            lblType = new Label();
            lblValue = new Label();
            lblDescription = new Label();
            lblCreator = new Label();
            btnEdit = new ButtonPrimary();
            btnDelete = new ButtonPrimary();
            tooltipDesc = new ToolTip(components);
            SuspendLayout();
            //
            // lblName
            //
            lblName.BackColor = Color.FromArgb(35, 35, 35);
            lblName.BorderStyle = BorderStyle.None;
            lblName.Font = new Font("Tahoma", 11.25F);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(11, 15);
            lblName.Margin = new Padding(0);
            lblName.Name = "lblName";
            lblName.ReadOnly = true;
            lblName.Size = new Size(290, 28);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            //
            // lblType
            //
            lblType.Font = new Font("Tahoma", 11.25F);
            lblType.Location = new Point(304, 3);
            lblType.Name = "lblType";
            lblType.Size = new Size(114, 40);
            lblType.TabIndex = 1;
            lblType.Text = "Type";
            lblType.TextAlign = ContentAlignment.MiddleLeft;
            lblType.UseMnemonic = false;
            //
            // lblValue
            //
            lblValue.Font = new Font("Tahoma", 11.25F);
            lblValue.Location = new Point(424, 5);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(180, 40);
            lblValue.TabIndex = 2;
            lblValue.Text = "Value";
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.UseMnemonic = false;
            //
            // lblDescription
            //
            lblDescription.AutoEllipsis = true;
            lblDescription.Font = new Font("Tahoma", 11.25F);
            lblDescription.ForeColor = Color.Silver;
            lblDescription.Location = new Point(610, 5);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(180, 40);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Desc";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            lblDescription.UseMnemonic = false;
            //
            // lblCreator
            //
            lblCreator.AutoEllipsis = true;
            lblCreator.Font = new Font("Tahoma", 11.25F);
            lblCreator.ForeColor = Color.Silver;
            lblCreator.Location = new Point(796, 4);
            lblCreator.Name = "lblCreator";
            lblCreator.Size = new Size(120, 40);
            lblCreator.TabIndex = 4;
            lblCreator.Text = "Creator";
            lblCreator.TextAlign = ContentAlignment.MiddleLeft;
            lblCreator.UseMnemonic = false;
            //
            // btnEdit
            //
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BorderRadius = 8;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Tahoma", 9.75F);
            btnEdit.ForeColor = Color.White;
            btnEdit.HoverColor = Color.FromArgb(0, 89, 184);
            btnEdit.Icon = null;
            btnEdit.Location = new Point(923, 7);
            btnEdit.Name = "btnEdit";
            btnEdit.Progress = 0;
            btnEdit.ProgressColor = Color.FromArgb(0, 46, 94);
            btnEdit.Size = new Size(35, 35);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "...";
            btnEdit.UseMnemonic = false;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.UseWindowsAccentColor = true;
            btnEdit.WriteProgress = true;
            btnEdit.Click += BtnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BorderRadius = 8;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Tahoma", 9.75F);
            btnDelete.ForeColor = Color.White;
            btnDelete.HoverColor = Color.FromArgb(0, 89, 184);
            btnDelete.Icon = Resources.Delete_Normal;
            btnDelete.Location = new Point(881, 7);
            btnDelete.Name = "btnDelete";
            btnDelete.Progress = 0;
            btnDelete.ProgressColor = Color.FromArgb(0, 46, 94);
            btnDelete.Size = new Size(35, 35);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "";
            btnDelete.UseMnemonic = false;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.UseWindowsAccentColor = true;
            btnDelete.Click += BtnDelete_Click;
            //
            // VariableItem
            //
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(35, 35, 35);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblCreator);
            Controls.Add(lblDescription);
            Controls.Add(lblValue);
            Controls.Add(lblType);
            Controls.Add(lblName);
            Font = new Font("Tahoma", 9F);
            ForeColor = Color.White;
            Name = "VariableItem";
            Size = new Size(970, 50);
            Load += VariableItem_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private TextBox lblName;
        private Label lblType;
        private Label lblValue;
        private Label lblDescription;
        private Label lblCreator;
        private ButtonPrimary btnEdit;
        private ButtonPrimary btnDelete;
        private ToolTip tooltipDesc;
    }
}
