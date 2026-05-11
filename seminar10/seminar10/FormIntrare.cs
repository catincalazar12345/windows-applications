using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace seminar10
{
    public partial class FormIntrare : Form
    {
        public FormIntrare()
        {
            InitializeComponent();
            IncarcaDispozitii();
        }
        private void IncarcaDispozitii()
        {
            var values = Enum.GetValues(typeof(Dispozitie));
            foreach(var value in values)
            {
                cmbDispozitie.Items.Add(value.ToString());
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            //validari

            var intrare = new IntrareJurnal();
            intrare.Titlu=txtTitlu.Text;
            intrare.Continut=rtbContinut.Text;
            intrare.Data = dtpData.Value;
            var stringDispozitie = cmbDispozitie.SelectedItem.ToString();
            intrare.Dispozitie = (Dispozitie)Enum.Parse(typeof(Dispozitie), stringDispozitie);
            intrare.EstePrivata = chkEstePrivata.Checked;
        }
    }
}
