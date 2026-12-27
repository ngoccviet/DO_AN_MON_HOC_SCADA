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

namespace _434343
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
           
            chartCamBien.Series.Clear();
            chartCamBien.ChartAreas.Clear();

           
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Thời gian";
            chartArea.AxisY.Title = "Giá trị cảm biến";

           
            chartArea.AxisX.ScaleView.Size = 50;
            chartArea.AxisX.ScrollBar.IsPositionedInside = false; 
            chartCamBien.ChartAreas.Add(chartArea);

            
            Series seriesNhietDo = new Series("Nhiệt độ");
            seriesNhietDo.ChartType = SeriesChartType.Line;
            seriesNhietDo.BorderWidth = 2;
            chartCamBien.Series.Add(seriesNhietDo);

           
            Series seriesCO2 = new Series("CO2");
            seriesCO2.ChartType = SeriesChartType.Line;
            seriesCO2.BorderWidth = 2;
            chartCamBien.Series.Add(seriesCO2);

           
            Series seriesBuiMin = new Series("Bụi Mịn");
            seriesBuiMin.ChartType = SeriesChartType.Line;
            seriesBuiMin.BorderWidth = 2;
            chartCamBien.Series.Add(seriesBuiMin);

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            float nd = Class1.NhietDo;
            float co2 = Class1.CO2;
            float buimin = Class1.BuiMin;

            string timeNow = DateTime.Now.ToString("HH:mm:ss");

           
            chartCamBien.Series["Nhiệt độ"].Points.AddXY(timeNow, nd);
            chartCamBien.Series["CO2"].Points.AddXY(timeNow, co2);
            chartCamBien.Series["Bụi Mịn"].Points.AddXY(timeNow, buimin);

        
            if (chartCamBien.Series["Nhiệt độ"].Points.Count > 50)
            {
                chartCamBien.Series["Nhiệt độ"].Points.RemoveAt(0);
                chartCamBien.Series["CO2"].Points.RemoveAt(0);
                chartCamBien.Series["Bụi Mịn"].Points.RemoveAt(0);
            }

           
            chartCamBien.ChartAreas["MainArea"].AxisX.ScaleView.Scroll(ScrollType.Last);
        }
    }
}