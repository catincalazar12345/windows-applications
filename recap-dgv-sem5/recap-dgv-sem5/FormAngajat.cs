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
    public partial class FormAngajat : Form
    {
        public Angajat AngajatRezultat { get; private set; }
        public FormAngajat(Angajat angajat= null)
        {
            InitializeComponent();

            if (angajat != null)
            {
                Text = $"Editeaza angajatul {angajat.Prenume} {angajat.Nume}";
                txtNume.Text = angajat.Nume;
                txtPrenume.Text = angajat.Prenume;
                cmbDepartament.SelectedItem = angajat.Departament;
                txtSalariu.Text = angajat.Salariu.ToString();
                dtpDataAngajarii.Value = angajat.DataAngajarii;
                chkEstePermanent.Checked = angajat.EstePermanent;
            }
            else
            {
                Text = "Adauga angajat nou";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            epAngajati.Clear();
            bool esteValid = true;

            if (string.IsNullOrEmpty(txtNume.Text))
            {
                epAngajati.SetError(txtNume, "Nume obligatoriu.");
                esteValid = false;
            }
            if (string.IsNullOrEmpty(txtPrenume.Text))
            {
                epAngajati.SetError(txtPrenume, "Prenume obligatoriu.");
                esteValid = false;
            }
            if(!decimal.TryParse(txtSalariu.Text, out decimal salariu)){
                epAngajati.SetError(txtSalariu, "Salariul trebuie sa fie un numar valid.");
                esteValid = false;
            }
            else
            {
                if (salariu < 0)
                {
                    epAngajati.SetError(txtSalariu, "Salariul nu poate fi negativ.");
                    esteValid = false;
                }
            }
            if (esteValid == false)
            {
                return;
            }

            AngajatRezultat = new Angajat()
            {
                Nume = txtNume.Text,
                Prenume = txtPrenume.Text,
                Departament = cmbDepartament.SelectedItem.ToString(),
                Salariu = salariu,
                DataAngajarii = dtpDataAngajarii.Value,
                EstePermanent = chkEstePermanent.Checked,
            };
            DialogResult = DialogResult.OK;
                             
        }
    }
}
