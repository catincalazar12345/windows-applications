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
        
    }
}
