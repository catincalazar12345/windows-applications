using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace seminar08
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeCompaniiComboBox();
        }
        private void InitializeCompaniiComboBox() {
            companiiComboBox.DataSource = FakeDatabase.Companii;
            companiiComboBox.DisplayMember = "Nume";

        }

        private void companiiComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var companie=companiiComboBox.SelectedItem as Companie;
            if (companie != null)
            {
                IncarcaChartPret(companie);
                IncarcaChartVolum(companie);
                IncarcaChartEvolutie(companie);
            }
        }

        private void IncarcaChartPret(Companie companie)
        {
            var closeValues = FakeDatabase.Zile
                .Where(c => c.Simbol == companie.Simbol)
                .OrderBy(c => c.Data)
                .ToList();

           
            pretInchidereChart.Titles.Clear();
            var title = new Title();
            title.Text = companie.Nume;
            title.TextStyle = TextStyle.Emboss;
            pretInchidereChart.Titles.Add(title);

            pretInchidereChart.ChartAreas.Clear();
            var area = new ChartArea();
            area.Name = "PretInchidere";
            area.AxisX.Name = "Data";
            area.AxisX.LineColor = Color.LightCoral;
            area.AxisY.Name = "Pret";

            var minValue = closeValues.Min(x => x.Close);
            var maxValue = closeValues.Max(x => x.Close);

            
            var buffer = (maxValue - minValue) * 0.05m;
            area.AxisY.Minimum = (double)(minValue-buffer);
            area.AxisY.Maximum = (double)(maxValue+buffer);

            pretInchidereChart.ChartAreas.Add(area);

            pretInchidereChart.Series.Clear();
            var series = new Series();
            series.ChartType = SeriesChartType.Line; //.Bar daca vreau barchart, e sg dif
            series.ChartArea = "PretInchidere";

            series.MarkerColor = Color.Orange;

            pretInchidereChart.Series.Add(series);

            foreach(var c in closeValues)
            {
                series.Points.AddXY(c.Data.ToString("dd.MM"), c.Close);
            }
        }

        private void IncarcaChartVolum(Companie companie)
        {
            var closeValues = FakeDatabase.Zile
                .Where(c => c.Simbol == companie.Simbol)
                .OrderBy(c => c.Data)
                .ToList();


            volumChart.Titles.Clear();
            var title = new Title();
            title.Text = companie.Nume;
            title.TextStyle = TextStyle.Emboss;
            volumChart.Titles.Add(title);

            volumChart.ChartAreas.Clear();
            var area = new ChartArea();
            area.Name = "Volum";
            area.AxisX.Name = "Data";
            area.AxisX.LineColor = Color.LightCoral;
            area.AxisY.Name = "Pret";

            //var minValue = closeValues.Min(x => x.Close);
            //var maxValue = closeValues.Max(x => x.Close);


            //var buffer = (maxValue - minValue) * 0.05m;
            //area.AxisY.Minimum = (double)(minValue - buffer);
            //area.AxisY.Maximum = (double)(maxValue + buffer);

            volumChart.ChartAreas.Add(area);

            volumChart.Series.Clear();
            var series = new Series();
            series.ChartType = SeriesChartType.Bar; 
            series.ChartArea = "Volum";

            series.MarkerColor = Color.Orange;

            volumChart.Series.Add(series);

            foreach (var c in closeValues)
            {
                series.Points.AddXY(c.Data.ToString("dd.MM"), c.Close);
            }
        }
        private void IncarcaChartEvolutie(Companie companie)
        {
            var closeValues = FakeDatabase.Zile
                .Where(c => c.Simbol == companie.Simbol)
                .OrderBy(c => c.Data)
                .ToList();


            evolutieChart.Titles.Clear();
            var title = new Title();
            title.Text = companie.Nume;
            title.TextStyle = TextStyle.Emboss;
            evolutieChart.Titles.Add(title);

            evolutieChart.ChartAreas.Clear();

            var area = new ChartArea();
            area.Name = "Evolutie";
            area.AxisX.Name = "Data";
            area.AxisX.LineColor = Color.LightCoral;
            area.AxisY.Name = "Pret";

            //var minValue = closeValues.Min(x => x.Close);
            //var maxValue = closeValues.Max(x => x.Close);


            //var buffer = (maxValue - minValue) * 0.05m;
            //area.AxisY.Minimum = (double)(minValue - buffer);
            //area.AxisY.Maximum = (double)(maxValue + buffer);

            evolutieChart.ChartAreas.Add(area);

            evolutieChart.Series.Clear();
            var series = new Series();
            series.ChartType = SeriesChartType.Candlestick;
            series.ChartArea = "Evolutie";
            series["PriceUpColor"] = "SeaGreen"; //dictionar
            series["PriceDownColor"] = "Tomato";

            //series.MarkerColor = Color.Orange;

            evolutieChart.Series.Add(series);

            foreach (var c in closeValues)
            {
                series.Points.AddXY(c.Data.ToString("dd.MM"), 
                    c.High, c.Low, c.Open, c.Close);
            }
        }   
    }
}
