using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace seminar05
{
    public partial class Form1 : Form
    {
        private BindingList<Angajat> _angajati = new BindingList<Angajat>() {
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
            dgvAngajati.ReadOnly = true;
            dgvAngajati.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAngajati.MultiSelect = false;
            dgvAngajati.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


    }
}
