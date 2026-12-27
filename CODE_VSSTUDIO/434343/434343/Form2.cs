using System;
using S7.Net;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _434343
{
    public partial class Form2 : Form
    {
        private Plc plcForm2;
        public Form2(Plc myPLC)
        {
            InitializeComponent();
            this.plcForm2 = myPLC;
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (plcForm2.IsConnected)
            {
                // Nhóm cài đặt Nhiệt độ cuộn (T1 -> T4)
                var doc_SET_T1 = ((uint)plcForm2.Read("MD200")).ConvertToFloat();
                var doc_SET_T2 = ((uint)plcForm2.Read("MD204")).ConvertToFloat();
                var doc_SET_T3 = ((uint)plcForm2.Read("MD208")).ConvertToFloat();
                var doc_SET_T4 = ((uint)plcForm2.Read("MD212")).ConvertToFloat();

                // Nhóm cài đặt cảnh báo Môi trường (LOW - HIGH)
                var doc_SET_nhietdo_low = ((uint)plcForm2.Read("MD216")).ConvertToFloat();
                var doc_SET_nhietdo_high = ((uint)plcForm2.Read("MD220")).ConvertToFloat();

                var doc_SET_buimin_low = ((uint)plcForm2.Read("MD224")).ConvertToFloat();
                var doc_SET_buimin_high = ((uint)plcForm2.Read("MD228")).ConvertToFloat();
                var doc_SET_co2_low = ((uint)plcForm2.Read("MD232")).ConvertToFloat();
                var doc_SET_co2_high = ((uint)plcForm2.Read("MD236")).ConvertToFloat();
                var doc_SET_apsuat_low = ((uint)plcForm2.Read("MD240")).ConvertToFloat();
                var doc_SET_apsuat_high = ((uint)plcForm2.Read("MD244")).ConvertToFloat();

                // Nhóm cài đặt hệ thống Lọc bụi & Rửa khí
                var doc_SET_locbui = ((uint)plcForm2.Read("MD248")).ConvertToFloat();
                var doc_SET_ruakhi = ((uint)plcForm2.Read("MD252")).ConvertToFloat();
               
                if (!thaydoi_set_t1.Focused) thaydoi_set_t1.Text = doc_SET_T1.ToString("0.00");
                if (!thaydoi_set_t2.Focused) thaydoi_set_t2.Text = doc_SET_T2.ToString("0.00");
                if (!thaydoi_set_t3.Focused) thaydoi_set_t3.Text = doc_SET_T3.ToString("0.00");
                if (!thaydoi_set_t4.Focused) thaydoi_set_t4.Text = doc_SET_T4.ToString("0.00");
               
                if (!thaydoi_set_nhietdo_low.Focused) thaydoi_set_nhietdo_low.Text = doc_SET_nhietdo_low.ToString("0.00");
                if (!thaydoi_set_nhietdo_high.Focused) thaydoi_set_nhietdo_high.Text = doc_SET_nhietdo_high.ToString("0.00");

       
                if (!thaydoi_set_buimin_low.Focused) thaydoi_set_buimin_low.Text = doc_SET_buimin_low.ToString("0.00");
                if (!thaydoi_set_buimin_high.Focused) thaydoi_set_buimin_high.Text = doc_SET_buimin_high.ToString("0.00");
                if (!thaydoi_set_luoilocbui.Focused) thaydoi_set_luoilocbui.Text = doc_SET_locbui.ToString("0.00");

                if (!thaydoi_set_co2_low.Focused) thaydoi_set_co2_low.Text = doc_SET_co2_low.ToString("0.00"); 
                if (!thaydoi_set_co2_high.Focused) thaydoi_set_co2_high.Text = doc_SET_co2_high.ToString("0.00");
                if (!thaydoi_set_ruabon.Focused) thaydoi_set_ruabon.Text = doc_SET_ruakhi.ToString("0.00");
            }
        }

        private void thaydoi_set_t1_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_t1.Text, out value)) plcForm2.Write("MD200", value);
        }

        private void thaydoi_set_t2_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_t2.Text, out value)) plcForm2.Write("MD204", value);
        }

        private void thaydoi_set_t3_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_t3.Text, out value)) plcForm2.Write("MD208", value);
        }

        private void thaydoi_set_t4_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_t4.Text, out value)) plcForm2.Write("MD212", value);
        }

        private void thaydoi_set_nhietdo_low_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_nhietdo_low.Text, out value)) plcForm2.Write("MD216", value);
        }

        private void thaydoi_set_nhietdo_high_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_nhietdo_high.Text, out value)) plcForm2.Write("MD220", value);
        }

        private void thaydoi_set_buimin_low_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_buimin_low.Text, out value)) plcForm2.Write("MD224", value);
        }

        private void thaydoi_set_buimin_high_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_buimin_high.Text, out value)) plcForm2.Write("MD228", value);

        }

        private void thaydoi_set_luoilocbui_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_luoilocbui.Text, out value)) plcForm2.Write("MD248", value);
        }

        private void thaydoi_set_co2_low_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_co2_low.Text, out value)) plcForm2.Write("MD232", value);
        }

        private void thaydoi_set_co2_high_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_co2_high.Text, out value)) plcForm2.Write("MD236", value);
        }

        private void thaydoi_set_ruabon_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_set_ruabon.Text, out value)) plcForm2.Write("MD252", value);
        }
    }
    
}
