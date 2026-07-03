using System.ComponentModel;
using SuchByte.MacroDeck.GUI.CustomControls;
using SuchByte.MacroDeck.Properties;

namespace SuchByte.MacroDeck.InternalPlugins.Variables.Views
{
    partial class ChangeVariableValueActionConfigView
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
            this.radioToggle = new RadioButton();
            this.radioSet = new RadioButton();
            this.radioCountDown = new RadioButton();
            this.radioCountUp = new RadioButton();
            this.variables = new RoundedComboBox();
            this.value = new RoundedTextBox();
            this.lblVariable = new Label();
            this.lblOnlyUserCreatedVariablesVisible = new Label();
            this.btnTemplateEditor = new PictureButton();
            ((ISupportInitialize)(this.btnTemplateEditor)).BeginInit();
            this.SuspendLayout();
            //
            // lblVariable
            //
            this.lblVariable.AutoSize = false;
            this.lblVariable.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblVariable.Location = new Point(20, 22);
            this.lblVariable.Name = "lblVariable";
            this.lblVariable.Size = new Size(100, 30);
            this.lblVariable.TabIndex = 4;
            this.lblVariable.Text = "Variable";
            this.lblVariable.TextAlign = ContentAlignment.MiddleLeft;
            this.lblVariable.UseMnemonic = false;
            //
            // variables
            //
            this.variables.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.variables.BackColor = Color.FromArgb(65, 65, 65);
            this.variables.Cursor = Cursors.Hand;
            this.variables.DropDownStyle = ComboBoxStyle.DropDownList;
            this.variables.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.variables.Icon = null;
            this.variables.Location = new Point(140, 20);
            this.variables.Name = "variables";
            this.variables.Padding = new Padding(8, 2, 8, 2);
            this.variables.SelectedIndex = -1;
            this.variables.SelectedItem = null;
            this.variables.Size = new Size(697, 34);
            this.variables.TabIndex = 1;
            //
            // lblOnlyUserCreatedVariablesVisible
            //
            this.lblOnlyUserCreatedVariablesVisible.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblOnlyUserCreatedVariablesVisible.AutoSize = false;
            this.lblOnlyUserCreatedVariablesVisible.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblOnlyUserCreatedVariablesVisible.Location = new Point(140, 60);
            this.lblOnlyUserCreatedVariablesVisible.Name = "lblOnlyUserCreatedVariablesVisible";
            this.lblOnlyUserCreatedVariablesVisible.Size = new Size(697, 24);
            this.lblOnlyUserCreatedVariablesVisible.TabIndex = 5;
            this.lblOnlyUserCreatedVariablesVisible.Text = "Only user-created variables are visible";
            this.lblOnlyUserCreatedVariablesVisible.TextAlign = ContentAlignment.MiddleLeft;
            this.lblOnlyUserCreatedVariablesVisible.UseMnemonic = false;
            //
            // radioCountUp
            //
            // 关闭 AutoSize 并固定 Height=30，避免不同文本长度下 radio 圆点垂直中心线错位
            this.radioCountUp.AutoSize = false;
            this.radioCountUp.Cursor = Cursors.Hand;
            this.radioCountUp.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioCountUp.Location = new Point(140, 100);
            this.radioCountUp.Name = "radioCountUp";
            this.radioCountUp.Size = new Size(150, 30);
            this.radioCountUp.TabIndex = 0;
            this.radioCountUp.TabStop = true;
            this.radioCountUp.Text = "Count up";
            this.radioCountUp.TextAlign = ContentAlignment.MiddleLeft;
            this.radioCountUp.UseMnemonic = false;
            this.radioCountUp.UseVisualStyleBackColor = true;
            this.radioCountUp.CheckedChanged += new EventHandler(this.MethodChanged);
            //
            // radioCountDown
            //
            this.radioCountDown.AutoSize = false;
            this.radioCountDown.Cursor = Cursors.Hand;
            this.radioCountDown.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioCountDown.Location = new Point(300, 100);
            this.radioCountDown.Name = "radioCountDown";
            this.radioCountDown.Size = new Size(150, 30);
            this.radioCountDown.TabIndex = 1;
            this.radioCountDown.TabStop = true;
            this.radioCountDown.Text = "Count down";
            this.radioCountDown.TextAlign = ContentAlignment.MiddleLeft;
            this.radioCountDown.UseMnemonic = false;
            this.radioCountDown.UseVisualStyleBackColor = true;
            this.radioCountDown.CheckedChanged += new EventHandler(this.MethodChanged);
            //
            // radioSet
            //
            this.radioSet.AutoSize = false;
            this.radioSet.Cursor = Cursors.Hand;
            this.radioSet.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioSet.Location = new Point(460, 100);
            this.radioSet.Name = "radioSet";
            this.radioSet.Size = new Size(120, 30);
            this.radioSet.TabIndex = 2;
            this.radioSet.TabStop = true;
            this.radioSet.Text = "Set";
            this.radioSet.TextAlign = ContentAlignment.MiddleLeft;
            this.radioSet.UseMnemonic = false;
            this.radioSet.UseVisualStyleBackColor = true;
            this.radioSet.CheckedChanged += new EventHandler(this.MethodChanged);
            //
            // radioToggle
            //
            this.radioToggle.AutoSize = false;
            this.radioToggle.Cursor = Cursors.Hand;
            this.radioToggle.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            this.radioToggle.Location = new Point(590, 100);
            this.radioToggle.Name = "radioToggle";
            this.radioToggle.Size = new Size(140, 30);
            this.radioToggle.TabIndex = 3;
            this.radioToggle.TabStop = true;
            this.radioToggle.Text = "Toggle";
            this.radioToggle.TextAlign = ContentAlignment.MiddleLeft;
            this.radioToggle.UseMnemonic = false;
            this.radioToggle.UseVisualStyleBackColor = true;
            this.radioToggle.CheckedChanged += new EventHandler(this.MethodChanged);
            //
            // value
            //
            this.value.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.value.BackColor = Color.FromArgb(65, 65, 65);
            this.value.Cursor = Cursors.Hand;
            this.value.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.value.Icon = null;
            this.value.Location = new Point(140, 145);
            this.value.MaxCharacters = 32767;
            this.value.Multiline = false;
            this.value.Name = "value";
            this.value.Padding = new Padding(8, 5, 8, 5);
            this.value.PasswordChar = false;
            this.value.PlaceHolderColor = Color.Gray;
            this.value.PlaceHolderText = "";
            this.value.ReadOnly = false;
            this.value.ScrollBars = ScrollBars.None;
            this.value.SelectionStart = 0;
            this.value.Size = new Size(660, 34);
            this.value.TabIndex = 6;
            this.value.TextAlignment = HorizontalAlignment.Left;
            //
            // btnTemplateEditor
            //
            this.btnTemplateEditor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnTemplateEditor.BackColor = Color.Transparent;
            this.btnTemplateEditor.BackgroundImage = Resources.Arrow_Top_Right_Normal;
            this.btnTemplateEditor.BackgroundImageLayout = ImageLayout.Stretch;
            this.btnTemplateEditor.Cursor = Cursors.Hand;
            this.btnTemplateEditor.HoverImage = Resources.Arrow_Top_Right_Hover;
            this.btnTemplateEditor.Location = new Point(812, 150);
            this.btnTemplateEditor.Name = "btnTemplateEditor";
            this.btnTemplateEditor.Size = new Size(25, 25);
            this.btnTemplateEditor.TabIndex = 7;
            this.btnTemplateEditor.TabStop = false;
            this.btnTemplateEditor.Click += new EventHandler(this.BtnTemplateEditor_Click);
            //
            // ChangeVariableValueConfigurator
            //
            this.AutoScaleMode = AutoScaleMode.None;
            this.Controls.Add(this.btnTemplateEditor);
            this.Controls.Add(this.lblOnlyUserCreatedVariablesVisible);
            this.Controls.Add(this.radioToggle);
            this.Controls.Add(this.radioSet);
            this.Controls.Add(this.lblVariable);
            this.Controls.Add(this.radioCountDown);
            this.Controls.Add(this.value);
            this.Controls.Add(this.radioCountUp);
            this.Controls.Add(this.variables);
            this.Name = "ChangeVariableValueConfigurator";
            this.Load += new EventHandler(this.ChangeVariableValueConfigurator_Load);
            ((ISupportInitialize)(this.btnTemplateEditor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private RadioButton radioToggle;
        private RadioButton radioSet;
        private RadioButton radioCountDown;
        private RadioButton radioCountUp;
        private RoundedComboBox variables;
        private RoundedTextBox value;
        private Label lblVariable;
        private Label lblOnlyUserCreatedVariablesVisible;
        private PictureButton btnTemplateEditor;
    }
}
