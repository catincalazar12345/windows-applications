using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace seminar10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            intrariListView.View = View.Details;
            intrariListView.Columns.Add("Titlu", 200);
            intrariListView.Columns.Add("Continut", 200);

            intrariListView.FullRowSelect = true;
            intrariListView.MultiSelect = false;
            IncarcaJurnal();
        }
        private void IncarcaJurnal()
        {
            intrariListView.Items.Clear();
            foreach(var item in FakeDatabase.Intrari)
            {
                var listViewItem = new ListViewItem();
                listViewItem.Tag = item;
                listViewItem.Text = item.Titlu;
                intrariListView.Items.Add(listViewItem);
            }
        }

        private void adaugaIntrareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var formIntrare = new FormIntrare())
            {
               if(formIntrare.ShowDialog() == DialogResult.OK)
                {
                    IncarcaJurnal();
                }
            }
        }

        private void salveazaBinarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())//doar o instanta
            {
                saveFileDialog.Filter = "Binary files (*.bin)|*.bin|All files|*.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)//aici deschid popup
                {
                    var path = saveFileDialog.FileName;
                    var formatter = new BinaryFormatter();
                    using(var stream= new FileStream(path, FileMode.OpenOrCreate))
                    {
                        formatter.Serialize(stream, FakeDatabase.Intrari);
                        MessageBox.Show("Serializarea s-a efectuat cu succes.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            
        }

        private void deschideBinarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Binary files (*bin)|*.bin|All files|*.*";

            }
        }

        private void salveazaXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog()) {
                saveFileDialog.Filter = "XML file (*.xml)|*.xml|All files|*.*";
                if(saveFileDialog.ShowDialog()== DialogResult.OK)
                {
                    var serializer = new XmlSerializer(typeof(Jurnal));
                    using (var stream = new StreamWriter(saveFileDialog.FileName))
                    {
                        serializer.Serialize(stream, new Jurnal()
                        { Intrari = FakeDatabase.Intrari }
                        serializer.Serialize(stream, jurnal));
                    }
                }
            }
        }
    }
}
