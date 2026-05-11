namespace seminar10
{
    partial class FormIntrare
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
            this.lblTitlu = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbDispozitie = new System.Windows.Forms.ComboBox();
            this.txtTitlu = new System.Windows.Forms.TextBox();
            this.rtbContinut = new System.Windows.Forms.RichTextBox();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.chkEstePrivata = new System.Windows.Forms.CheckBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Location = new System.Drawing.Point(9, 9);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(27, 13);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Titlu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Continut";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Data";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 241);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Dispozitie";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // cmbDispozitie
            // 
            this.cmbDispozitie.FormattingEnabled = true;
            this.cmbDispozitie.Location = new System.Drawing.Point(12, 257);
            this.cmbDispozitie.Name = "cmbDispozitie";
            this.cmbDispozitie.Size = new System.Drawing.Size(767, 21);
            this.cmbDispozitie.TabIndex = 4;
            // 
            // txtTitlu
            // 
            this.txtTitlu.Location = new System.Drawing.Point(12, 25);
            this.txtTitlu.Name = "txtTitlu";
            this.txtTitlu.Size = new System.Drawing.Size(767, 20);
            this.txtTitlu.TabIndex = 5;
            // 
            // rtbContinut
            // 
            this.rtbContinut.Location = new System.Drawing.Point(12, 64);
            this.rtbContinut.Name = "rtbContinut";
            this.rtbContinut.Size = new System.Drawing.Size(767, 123);
            this.rtbContinut.TabIndex = 6;
            this.rtbContinut.Text = "";
            // 
            // dtpData
            // 
            this.dtpData.Location = new System.Drawing.Point(12, 218);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(767, 20);
            this.dtpData.TabIndex = 7;
            // 
            // chkEstePrivata
            // 
            this.chkEstePrivata.AutoSize = true;
            this.chkEstePrivata.Location = new System.Drawing.Point(15, 302);
            this.chkEstePrivata.Name = "chkEstePrivata";
            this.chkEstePrivata.Size = new System.Drawing.Size(82, 17);
            this.chkEstePrivata.TabIndex = 8;
            this.chkEstePrivata.Text = "Este privata";
            this.chkEstePrivata.UseVisualStyleBackColor = true;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(13, 341);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(75, 23);
            this.btnSalveaza.TabIndex = 9;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // FormIntrare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.chkEstePrivata);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.rtbContinut);
            this.Controls.Add(this.txtTitlu);
            this.Controls.Add(this.cmbDispozitie);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTitlu);
            this.Name = "FormIntrare";
            this.Text = "FormIntrare";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbDispozitie;
        private System.Windows.Forms.TextBox txtTitlu;
        private System.Windows.Forms.RichTextBox rtbContinut;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.CheckBox chkEstePrivata;
        private System.Windows.Forms.Button btnSalveaza;
    }
}