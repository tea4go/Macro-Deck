using System.ComponentModel;

namespace SuchByte.MacroDeck.GUI.CustomControls.Settings
{
    partial class LicenseItem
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
            lblName = new Label();
            lblAuthor = new Label();
            lblLicense = new LinkLabel();
            lblProjectPage = new LinkLabel();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Font = new Font("Tahoma", 11.25F, FontStyle.Bold);
            lblName.Location = new Point(6, 4);
            lblName.Name = "lblName";
            lblName.Size = new Size(338, 22);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            lblName.UseMnemonic = false;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(6, 38);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(63, 22);
            lblAuthor.TabIndex = 1;
            lblAuthor.Text = "Author";
            lblAuthor.UseMnemonic = false;
            // 
            // lblLicense
            // 
            lblLicense.ActiveLinkColor = Color.FromArgb(155, 155, 155);
            lblLicense.AutoSize = true;
            lblLicense.Font = new Font("Tahoma", 9.75F);
            lblLicense.LinkColor = Color.FromArgb(155, 155, 155);
            lblLicense.Location = new Point(347, 8);
            lblLicense.Name = "lblLicense";
            lblLicense.Size = new Size(120, 24);
            lblLicense.TabIndex = 2;
            lblLicense.TabStop = true;
            lblLicense.Text = "View license";
            lblLicense.TextAlign = ContentAlignment.MiddleRight;
            lblLicense.UseMnemonic = false;
            lblLicense.VisitedLinkColor = Color.FromArgb(155, 155, 155);
            lblLicense.LinkClicked += LblLicense_LinkClicked;
            // 
            // lblProjectPage
            // 
            lblProjectPage.ActiveLinkColor = Color.FromArgb(155, 155, 155);
            lblProjectPage.AutoSize = true;
            lblProjectPage.Font = new Font("Tahoma", 9.75F);
            lblProjectPage.LinkColor = Color.FromArgb(155, 155, 155);
            lblProjectPage.Location = new Point(345, 38);
            lblProjectPage.Name = "lblProjectPage";
            lblProjectPage.Size = new Size(122, 24);
            lblProjectPage.TabIndex = 3;
            lblProjectPage.TabStop = true;
            lblProjectPage.Text = "Project page";
            lblProjectPage.TextAlign = ContentAlignment.MiddleRight;
            lblProjectPage.UseMnemonic = false;
            lblProjectPage.VisitedLinkColor = Color.FromArgb(155, 155, 155);
            lblProjectPage.LinkClicked += lblProjectPage_LinkClicked;
            // 
            // LicenseItem
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(45, 45, 45);
            Controls.Add(lblProjectPage);
            Controls.Add(lblLicense);
            Controls.Add(lblAuthor);
            Controls.Add(lblName);
            Font = new Font("Tahoma", 9F);
            ForeColor = Color.White;
            Name = "LicenseItem";
            Size = new Size(499, 70);
            Load += LicenseItem_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label lblName;
        private Label lblAuthor;
        private LinkLabel lblLicense;
        private LinkLabel lblProjectPage;
    }
}
