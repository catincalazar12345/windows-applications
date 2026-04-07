namespace recap_winform_again
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.groupBoxContact = new System.Windows.Forms.GroupBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.chkNotificari = new System.Windows.Forms.CheckBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.lblPrenume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.lblNume = new System.Windows.Forms.Label();
            this.lstContacte = new System.Windows.Forms.ListBox();
            this.lblContacte = new System.Windows.Forms.Label();
            this.txtCautare = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSterge = new System.Windows.Forms.Button();
            this.groupBoxContact.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxContact
            // 
            this.groupBoxContact.Controls.Add(this.btnAdauga);
            this.groupBoxContact.Controls.Add(this.chkNotificari);
            this.groupBoxContact.Controls.Add(this.txtEmail);
            this.groupBoxContact.Controls.Add(this.lblEmail);
            this.groupBoxContact.Controls.Add(this.txtTelefon);
            this.groupBoxContact.Controls.Add(this.lblTelefon);
            this.groupBoxContact.Controls.Add(this.txtPrenume);
            this.groupBoxContact.Controls.Add(this.lblPrenume);
            this.groupBoxContact.Controls.Add(this.txtNume);
            this.groupBoxContact.Controls.Add(this.lblNume);
            this.groupBoxContact.Location = new System.Drawing.Point(12, 24);
            this.groupBoxContact.Name = "groupBoxContact";
            this.groupBoxContact.Size = new System.Drawing.Size(277, 164);
            this.groupBoxContact.TabIndex = 0;
            this.groupBoxContact.TabStop = false;
            this.groupBoxContact.Text = "Date Contact";
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(134, 87);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(75, 23);
            this.btnAdauga.TabIndex = 9;
            this.btnAdauga.Text = "Adauga contact";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // chkNotificari
            // 
            this.chkNotificari.AutoSize = true;
            this.chkNotificari.Location = new System.Drawing.Point(134, 63);
            this.chkNotificari.Name = "chkNotificari";
            this.chkNotificari.Size = new System.Drawing.Size(99, 17);
            this.chkNotificari.TabIndex = 8;
            this.chkNotificari.Text = "Notificari active";
            this.chkNotificari.UseVisualStyleBackColor = true;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(134, 35);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(100, 20);
            this.txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(131, 19);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(32, 13);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email";
            this.lblEmail.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(10, 123);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(100, 20);
            this.txtTelefon.TabIndex = 5;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(10, 107);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(43, 13);
            this.lblTelefon.TabIndex = 4;
            this.lblTelefon.Text = "Telefon";
            // 
            // txtPrenume
            // 
            this.txtPrenume.Location = new System.Drawing.Point(10, 80);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(100, 20);
            this.txtPrenume.TabIndex = 3;
            // 
            // lblPrenume
            // 
            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(10, 63);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.Size = new System.Drawing.Size(49, 13);
            this.lblPrenume.TabIndex = 2;
            this.lblPrenume.Text = "Prenume";
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(10, 36);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(100, 20);
            this.txtNume.TabIndex = 1;
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(7, 20);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(35, 13);
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Nume";
            // 
            // lstContacte
            // 
            this.lstContacte.FormattingEnabled = true;
            this.lstContacte.Location = new System.Drawing.Point(309, 87);
            this.lstContacte.Name = "lstContacte";
            this.lstContacte.Size = new System.Drawing.Size(263, 134);
            this.lstContacte.TabIndex = 1;
            // 
            // lblContacte
            // 
            this.lblContacte.AutoSize = true;
            this.lblContacte.Location = new System.Drawing.Point(306, 71);
            this.lblContacte.Name = "lblContacte";
            this.lblContacte.Size = new System.Drawing.Size(75, 13);
            this.lblContacte.TabIndex = 2;
            this.lblContacte.Text = "Lista Contacte";
            // 
            // txtCautare
            // 
            this.txtCautare.Location = new System.Drawing.Point(309, 36);
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.Size = new System.Drawing.Size(263, 20);
            this.txtCautare.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(22, 422);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 13);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status";
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(13, 195);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(75, 23);
            this.btnSterge.TabIndex = 5;
            this.btnSterge.Text = "Sterge contact";
            this.btnSterge.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtCautare);
            this.Controls.Add(this.lblContacte);
            this.Controls.Add(this.lstContacte);
            this.Controls.Add(this.groupBoxContact);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registru Contacte";
            this.groupBoxContact.ResumeLayout(false);
            this.groupBoxContact.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxContact;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.CheckBox chkNotificari;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ListBox lstContacte;
        private System.Windows.Forms.Label lblContacte;
        private System.Windows.Forms.TextBox txtCautare;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSterge;
    }
}

