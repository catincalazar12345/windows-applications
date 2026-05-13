namespace recap_dgv_sem5
{
    partial class FormAngajat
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
            this.components = new System.ComponentModel.Container();
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.lblPrenume = new System.Windows.Forms.Label();
            this.lblDepartament = new System.Windows.Forms.Label();
            this.lblSalariu = new System.Windows.Forms.Label();
            this.lblDataAngajarii = new System.Windows.Forms.Label();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.txtSalariu = new System.Windows.Forms.TextBox();
            this.dtpDataAngajarii = new System.Windows.Forms.DateTimePicker();
            this.chkEstePermanent = new System.Windows.Forms.CheckBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            this.cmbDepartament = new System.Windows.Forms.ComboBox();
            this.epAngajati = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.epAngajati)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(22, 34);
            this.lblNume.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(51, 20);
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Nume";
            this.lblNume.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(27, 58);
            this.txtNume.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(148, 26);
            this.txtNume.TabIndex = 1;
            // 
            // lblPrenume
            // 
            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(22, 123);
            this.lblPrenume.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.Size = new System.Drawing.Size(73, 20);
            this.lblPrenume.TabIndex = 2;
            this.lblPrenume.Text = "Prenume";
            // 
            // lblDepartament
            // 
            this.lblDepartament.AutoSize = true;
            this.lblDepartament.Location = new System.Drawing.Point(22, 222);
            this.lblDepartament.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDepartament.Name = "lblDepartament";
            this.lblDepartament.Size = new System.Drawing.Size(103, 20);
            this.lblDepartament.TabIndex = 3;
            this.lblDepartament.Text = "Departament";
            // 
            // lblSalariu
            // 
            this.lblSalariu.AutoSize = true;
            this.lblSalariu.Location = new System.Drawing.Point(22, 314);
            this.lblSalariu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSalariu.Name = "lblSalariu";
            this.lblSalariu.Size = new System.Drawing.Size(58, 20);
            this.lblSalariu.TabIndex = 4;
            this.lblSalariu.Text = "Salariu";
            // 
            // lblDataAngajarii
            // 
            this.lblDataAngajarii.AutoSize = true;
            this.lblDataAngajarii.Location = new System.Drawing.Point(22, 411);
            this.lblDataAngajarii.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDataAngajarii.Name = "lblDataAngajarii";
            this.lblDataAngajarii.Size = new System.Drawing.Size(109, 20);
            this.lblDataAngajarii.TabIndex = 5;
            this.lblDataAngajarii.Text = "Data Angajarii";
            // 
            // txtPrenume
            // 
            this.txtPrenume.Location = new System.Drawing.Point(27, 162);
            this.txtPrenume.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(148, 26);
            this.txtPrenume.TabIndex = 6;
            // 
            // txtSalariu
            // 
            this.txtSalariu.Location = new System.Drawing.Point(27, 338);
            this.txtSalariu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSalariu.Name = "txtSalariu";
            this.txtSalariu.Size = new System.Drawing.Size(148, 26);
            this.txtSalariu.TabIndex = 8;
            // 
            // dtpDataAngajarii
            // 
            this.dtpDataAngajarii.Location = new System.Drawing.Point(27, 437);
            this.dtpDataAngajarii.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpDataAngajarii.Name = "dtpDataAngajarii";
            this.dtpDataAngajarii.Size = new System.Drawing.Size(298, 26);
            this.dtpDataAngajarii.TabIndex = 9;
            // 
            // chkEstePermanent
            // 
            this.chkEstePermanent.AutoSize = true;
            this.chkEstePermanent.Location = new System.Drawing.Point(27, 498);
            this.chkEstePermanent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkEstePermanent.Name = "chkEstePermanent";
            this.chkEstePermanent.Size = new System.Drawing.Size(106, 24);
            this.chkEstePermanent.TabIndex = 10;
            this.chkEstePermanent.Text = "Permanent";
            this.chkEstePermanent.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(27, 574);
            this.btnOk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(112, 35);
            this.btnOk.TabIndex = 11;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnAnuleaza
            // 
            this.btnAnuleaza.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnuleaza.Location = new System.Drawing.Point(27, 640);
            this.btnAnuleaza.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Size = new System.Drawing.Size(112, 35);
            this.btnAnuleaza.TabIndex = 12;
            this.btnAnuleaza.Text = "Anuleaza";
            this.btnAnuleaza.UseVisualStyleBackColor = true;
            // 
            // cmbDepartament
            // 
            this.cmbDepartament.FormattingEnabled = true;
            this.cmbDepartament.Items.AddRange(new object[] {
            "Toate",
            "HR",
            "IT",
            "Financiar",
            "Vanzari"});
            this.cmbDepartament.Location = new System.Drawing.Point(27, 262);
            this.cmbDepartament.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbDepartament.Name = "cmbDepartament";
            this.cmbDepartament.Size = new System.Drawing.Size(180, 28);
            this.cmbDepartament.TabIndex = 13;
            // 
            // epAngajati
            // 
            this.epAngajati.ContainerControl = this;
            // 
            // FormAngajat
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnAnuleaza;
            this.ClientSize = new System.Drawing.Size(1306, 766);
            this.Controls.Add(this.cmbDepartament);
            this.Controls.Add(this.btnAnuleaza);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.chkEstePermanent);
            this.Controls.Add(this.dtpDataAngajarii);
            this.Controls.Add(this.txtSalariu);
            this.Controls.Add(this.txtPrenume);
            this.Controls.Add(this.lblDataAngajarii);
            this.Controls.Add(this.lblSalariu);
            this.Controls.Add(this.lblDepartament);
            this.Controls.Add(this.lblPrenume);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.lblNume);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAngajat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormAngajat";
            ((System.ComponentModel.ISupportInitialize)(this.epAngajati)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.Label lblDepartament;
        private System.Windows.Forms.Label lblSalariu;
        private System.Windows.Forms.Label lblDataAngajarii;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.TextBox txtSalariu;
        private System.Windows.Forms.DateTimePicker dtpDataAngajarii;
        private System.Windows.Forms.CheckBox chkEstePermanent;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnAnuleaza;
        private System.Windows.Forms.ComboBox cmbDepartament;
        private System.Windows.Forms.ErrorProvider epAngajati;
    }
}