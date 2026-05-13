namespace recap_dgv_sem5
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
            this.dgvAngajati = new System.Windows.Forms.DataGridView();
            this.lblFiltruDepartament = new System.Windows.Forms.Label();
            this.cmbFiltruDepartament = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnEditeaza = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAngajati)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAngajati
            // 
            this.dgvAngajati.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAngajati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAngajati.Location = new System.Drawing.Point(18, 80);
            this.dgvAngajati.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvAngajati.MultiSelect = false;
            this.dgvAngajati.Name = "dgvAngajati";
            this.dgvAngajati.ReadOnly = true;
            this.dgvAngajati.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAngajati.Size = new System.Drawing.Size(699, 557);
            this.dgvAngajati.TabIndex = 0;
            // 
            // lblFiltruDepartament
            // 
            this.lblFiltruDepartament.AutoSize = true;
            this.lblFiltruDepartament.Location = new System.Drawing.Point(18, 14);
            this.lblFiltruDepartament.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFiltruDepartament.Name = "lblFiltruDepartament";
            this.lblFiltruDepartament.Size = new System.Drawing.Size(142, 20);
            this.lblFiltruDepartament.TabIndex = 1;
            this.lblFiltruDepartament.Text = "Filtru Departament";
            // 
            // cmbFiltruDepartament
            // 
            this.cmbFiltruDepartament.FormattingEnabled = true;
            this.cmbFiltruDepartament.Items.AddRange(new object[] {
            "Toate",
            "HR",
            "IT",
            "Financiar",
            "Vanzari"});
            this.cmbFiltruDepartament.Location = new System.Drawing.Point(18, 38);
            this.cmbFiltruDepartament.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbFiltruDepartament.Name = "cmbFiltruDepartament";
            this.cmbFiltruDepartament.Size = new System.Drawing.Size(319, 28);
            this.cmbFiltruDepartament.TabIndex = 2;
            this.cmbFiltruDepartament.SelectedIndexChanged += new System.EventHandler(this.cmbFiltruDepartament_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(22, 654);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(56, 20);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status";
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(756, 80);
            this.btnAdauga.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(112, 35);
            this.btnAdauga.TabIndex = 4;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnEditeaza
            // 
            this.btnEditeaza.Location = new System.Drawing.Point(756, 178);
            this.btnEditeaza.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditeaza.Name = "btnEditeaza";
            this.btnEditeaza.Size = new System.Drawing.Size(112, 35);
            this.btnEditeaza.TabIndex = 5;
            this.btnEditeaza.Text = "Editeaza";
            this.btnEditeaza.UseVisualStyleBackColor = true;
            this.btnEditeaza.Click += new System.EventHandler(this.btnEditeaza_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(756, 289);
            this.btnSterge.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(112, 35);
            this.btnSterge.TabIndex = 6;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnEditeaza);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbFiltruDepartament);
            this.Controls.Add(this.lblFiltruDepartament);
            this.Controls.Add(this.dgvAngajati);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAngajati)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAngajati;
        private System.Windows.Forms.Label lblFiltruDepartament;
        private System.Windows.Forms.ComboBox cmbFiltruDepartament;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnEditeaza;
        private System.Windows.Forms.Button btnSterge;
    }
}

