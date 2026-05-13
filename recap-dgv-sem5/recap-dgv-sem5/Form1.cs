using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace recap_dgv_sem5
{
    public partial class Form1 : Form
    {
        private BindingList<Angajat> angajati = new BindingList<Angajat>()
        {
            new Angajat()
            {
                Nume = "Popescu",
                Prenume = "Ion",
                Departament = "Vanzari",
                Salariu = 5700m,
                DataAngajarii = new DateTime(2021, 11, 20),
                EstePermanent = true
            }
        };
        
        public Form1()
        {
            InitializeComponent();
            cmbFiltruDepartament.SelectedIndex = 0;
            dgvAngajati.DataSource = angajati;
        }

        private void cmbFiltruDepartament_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltruDepartament.SelectedIndex.ToString() == "Toate")
            {
                dgvAngajati.DataSource = angajati;
            }
            else
            {
                var dept = cmbFiltruDepartament.SelectedIndex.ToString();
                var angajatiSelectati = angajati.Where(angajat => angajat.Departament == dept).ToList();
                var bindingListFiltrat = new BindingList<Angajat>(angajatiSelectati);
                dgvAngajati.DataSource = bindingListFiltrat;
            }
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            using (var formAngajat = new FormAngajat())
            {
                if(formAngajat.ShowDialog()== DialogResult.OK)
                {
                    angajati.Add(formAngajat.AngajatRezultat); 
                }
            }
        }

        private void btnEditeaza_Click(object sender, EventArgs e)
        {
            var index = dgvAngajati.SelectedRows[0].Index;
            var angajat = angajati[index];

            using (var formAngajat = new FormAngajat(angajat))
            {
                if (formAngajat.ShowDialog() == DialogResult.OK)
                {
                    angajati[index] = formAngajat.AngajatRezultat;
                }
            }
        }
    }
}
