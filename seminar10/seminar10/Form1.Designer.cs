namespace seminar10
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
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.fisierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salveazaBinarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salveazaXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschideBinarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschideXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.intrariListView = new System.Windows.Forms.ListView();
            this.jurnalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaIntrareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fisierToolStripMenuItem,
            this.jurnalToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(800, 24);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // fisierToolStripMenuItem
            // 
            this.fisierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salveazaBinarToolStripMenuItem,
            this.salveazaXMLToolStripMenuItem,
            this.deschideBinarToolStripMenuItem,
            this.deschideXMLToolStripMenuItem});
            this.fisierToolStripMenuItem.Name = "fisierToolStripMenuItem";
            this.fisierToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.fisierToolStripMenuItem.Text = "Fisier";
            // 
            // salveazaBinarToolStripMenuItem
            // 
            this.salveazaBinarToolStripMenuItem.Name = "salveazaBinarToolStripMenuItem";
            this.salveazaBinarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.salveazaBinarToolStripMenuItem.Text = "Salveaza binar";
            this.salveazaBinarToolStripMenuItem.Click += new System.EventHandler(this.salveazaBinarToolStripMenuItem_Click);
            // 
            // salveazaXMLToolStripMenuItem
            // 
            this.salveazaXMLToolStripMenuItem.Name = "salveazaXMLToolStripMenuItem";
            this.salveazaXMLToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.salveazaXMLToolStripMenuItem.Text = "Salveaza XML";
            this.salveazaXMLToolStripMenuItem.Click += new System.EventHandler(this.salveazaXMLToolStripMenuItem_Click);
            // 
            // deschideBinarToolStripMenuItem
            // 
            this.deschideBinarToolStripMenuItem.Name = "deschideBinarToolStripMenuItem";
            this.deschideBinarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deschideBinarToolStripMenuItem.Text = "Deschide binar";
            this.deschideBinarToolStripMenuItem.Click += new System.EventHandler(this.deschideBinarToolStripMenuItem_Click);
            // 
            // deschideXMLToolStripMenuItem
            // 
            this.deschideXMLToolStripMenuItem.Name = "deschideXMLToolStripMenuItem";
            this.deschideXMLToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deschideXMLToolStripMenuItem.Text = "Deschide XML";
            // 
            // intrariListView
            // 
            this.intrariListView.HideSelection = false;
            this.intrariListView.Location = new System.Drawing.Point(12, 48);
            this.intrariListView.Name = "intrariListView";
            this.intrariListView.Size = new System.Drawing.Size(492, 371);
            this.intrariListView.TabIndex = 2;
            this.intrariListView.UseCompatibleStateImageBehavior = false;
            // 
            // jurnalToolStripMenuItem
            // 
            this.jurnalToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaIntrareToolStripMenuItem});
            this.jurnalToolStripMenuItem.Name = "jurnalToolStripMenuItem";
            this.jurnalToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.jurnalToolStripMenuItem.Text = "Jurnal";
            // 
            // adaugaIntrareToolStripMenuItem
            // 
            this.adaugaIntrareToolStripMenuItem.Name = "adaugaIntrareToolStripMenuItem";
            this.adaugaIntrareToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.adaugaIntrareToolStripMenuItem.Text = "Adauga Intrare";
            this.adaugaIntrareToolStripMenuItem.Click += new System.EventHandler(this.adaugaIntrareToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.intrariListView);
            this.Controls.Add(this.menuStrip2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem fisierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salveazaBinarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salveazaXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschideBinarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschideXMLToolStripMenuItem;
        private System.Windows.Forms.ListView intrariListView;
        private System.Windows.Forms.ToolStripMenuItem jurnalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaIntrareToolStripMenuItem;
    }
}

