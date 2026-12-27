using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using S7.Net; 
using Microsoft.Data.SqlClient;
namespace _434343
{
    
    public partial class Form1 : Form
    {
        // khai bao biến
        private Form currentFormchild;
        int tickCount = 0;
        // khởi tạo kết nối với plc 
        public Plc myPLC = new Plc(CpuType.S71500, "192.168.0.1", 0, 1);
        // khởi tạo kết nối với sqlserver
        string connectionString = @"Data Source=DESKTOP-3DRK9GS\SQLEXPRESS;Initial Catalog=BAI_THI_SCADA;Integrated Security=True;TrustServerCertificate=True;";
        private void Form1_Load(object sender, EventArgs e)
        {
            
            try
            {
                // Thực hiện mở kết nối tới PLCSIM Advanced
                myPLC.Open();

                if (myPLC.IsConnected)
                {
                    MessageBox.Show("Kết nối thành công tới PLCSIM Advanced (S7-1500)!");
                   
                    timer1.Start();
                    
                }
                else
                {
                    MessageBox.Show("Không thể kết nối. Vui lòng kiểm tra lại cấu hình PLCSIM Advanced!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình kết nối: " + ex.Message);
            }

        }
        public void LuudulieuvaoSQL(float nd, float co2, float bm, float t1, float t2, float t3, float t4)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                            // 1. Ghi vào Bảng 1
                string queryBang1 = "INSERT INTO Bang1_CamBien (NhietDo, CO2, BuiMin) VALUES (@NhietDo, @CO2, @BuiMin)";
                using (SqlCommand cmd1 = new SqlCommand(queryBang1, conn))
                {
                    cmd1.Parameters.AddWithValue("@NhietDo", nd);
                    cmd1.Parameters.AddWithValue("@CO2", co2);
                    cmd1.Parameters.AddWithValue("@BuiMin", bm);
                    cmd1.ExecuteNonQuery();
                }

                // 2. Ghi vào Bảng Hệ thống AHU
                string queryAHU = "INSERT INTO HeThong_AHU (T1, T2, T3, T4) VALUES (@T1, @T2, @T3, @T4)";
                using (SqlCommand cmd2 = new SqlCommand(queryAHU, conn))
                {
                    cmd2.Parameters.AddWithValue("@T1", t1);
                    cmd2.Parameters.AddWithValue("@T2", t2);
                    cmd2.Parameters.AddWithValue("@T3", t3);
                    cmd2.Parameters.AddWithValue("@T4", t4);
                    cmd2.ExecuteNonQuery();
                }
            }
            
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (myPLC.IsConnected)
            {
                // đọc trạng thái từ plc
                bool isLampAuto = (bool)myPLC.Read("Q0.0");
                bool isLampManu = (bool)myPLC.Read("Q0.1");
                bool isThapGN = (bool)myPLC.Read("Q0.2");
                bool isBomGN1 = (bool)myPLC.Read("Q0.3");
                bool isBomGN2 = (bool)myPLC.Read("Q0.4");
                bool isVan1 = (bool)myPLC.Read("Q0.5");
                bool isVan2 = (bool)myPLC.Read("Q0.6");
                bool isVan3 = (bool)myPLC.Read("Q0.7");
                bool isVan4 = (bool)myPLC.Read("Q1.0");
                bool isVan5 = (bool)myPLC.Read("Q1.1");
                bool isVan6 = (bool)myPLC.Read("Q1.2");
                bool isQuatAHU = (bool)myPLC.Read("Q1.3");
                bool isQuatLocBui = (bool)myPLC.Read("Q1.4");
                bool isQuatThaiKhi = (bool)myPLC.Read("Q1.5");
                bool isBomRuaKhi = (bool)myPLC.Read("Q1.6");
                bool isXetai1 = (bool)myPLC.Read("Q1.7");
                bool isRuabon = (bool)myPLC.Read("Q2.0");
                bool isLampSimu = (bool)myPLC.Read("Q2.1");
                bool isLampStart = (bool)myPLC.Read("M15.2");
                bool isvanxetai1 = (bool)myPLC.Read("Q2.3");
                bool isvanxetai2 = (bool)myPLC.Read("Q2.4");
                bool isxetai2 = (bool)myPLC.Read("Q2.5");
                bool isluoilocbui = (bool)myPLC.Read("Q2.6");
                bool ischiller= (bool)myPLC.Read("Q2.7");

                // đọc giá trị thực tế từ plc lên winform
                var doc_T1 = ((uint)myPLC.Read("MD300")).ConvertToFloat();
                var doc_T2 = ((uint)myPLC.Read("MD304")).ConvertToFloat();
                var doc_T3 = ((uint)myPLC.Read("MD308")).ConvertToFloat();
                var doc_T4 = ((uint)myPLC.Read("MD312")).ConvertToFloat();
                var doc_thapGN = ((uint)myPLC.Read("MD316")).ConvertToFloat();
                var doc_van5 = ((uint)myPLC.Read("MD320")).ConvertToFloat();
                var doc_van6 = ((uint)myPLC.Read("MD324")).ConvertToFloat();
                var doc_nhietdo = ((uint)myPLC.Read("MD328")).ConvertToFloat();
                var doc_buimin = ((uint)myPLC.Read("MD332")).ConvertToFloat();
                var doc_co2 = ((uint)myPLC.Read("MD340")).ConvertToFloat();
                var doc_luoiloc = ((uint)myPLC.Read("MD344")).ConvertToFloat();
                var doc_ruakhi = ((uint)myPLC.Read("MD352")).ConvertToFloat();

                // đưa tín hiệu lên cho các đầu ra 
                // nút nhấn 
                button_Auto.BackColor = isLampAuto ? Color.LimeGreen : Color.Gray;
                button_Manu.BackColor = isLampManu ? Color.LimeGreen : Color.Gray;
                M_ON_SIMULATION.BackColor= isLampSimu? Color.LimeGreen : Color.Gray;
                M_OFF_SIMULATION.BackColor = isLampSimu ? Color.Gray : Color.Red;
                button_batdau.BackColor = isLampStart ? Color.LimeGreen : Color.Gray;
                button_dung.BackColor = isLampStart ? Color.Gray : Color.Red;

                Q_THAPGN.DiscreteValue1 = isThapGN;
                Q_BOMGN.DiscreteValue1 = isBomGN1;
                Q_BOMGN2.DiscreteValue1 = isBomGN2;
                Q_VAN1.DiscreteValue1 = isVan1;
                Q_VAN2.DiscreteValue1 = isVan2;
                Q_VAN3.DiscreteValue1 = isVan3;
                Q_VAN4.DiscreteValue1 = isVan4;
                Q_VAN5.DiscreteValue1 = isVan5;
                Q_VAN5.DiscreteValue1 = isVan6;
                Q_QUATAHU.DiscreteValue1 = isQuatAHU;
                Q_QUATLOCBUI.DiscreteValue1 = isQuatLocBui;
                Q_QUATTHAIKHI.DiscreteValue1 = isQuatThaiKhi;
                Q_BOMRUAKHI.DiscreteValue1 = isBomRuaKhi;
                Q_LUOILOCBUI.DiscreteValue1 = isluoilocbui;
                Q_RUABON.DiscreteValue1 = isRuabon;
                Q_VAN_XETAI1.DiscreteValue1 = isvanxetai1;
                Q_VAN_XETAI2.DiscreteValue1 = isvanxetai2;
                Q_XETAI1.DiscreteValue1 = isXetai1;
                Q_XETAI2.DiscreteValue1 = isxetai2;
                Q_CHILLER.DiscreteValue1 = ischiller;


                //hiển thị lên các textbox
                hienthi_t1.Text = doc_T1.ToString("0.00");
                hienthi_t2.Text = doc_T2.ToString("0.00");
                hienthi_t3.Text = doc_T3.ToString("0.00");
                hienthi_t4.Text = doc_T4.ToString("0.00");
                hienthi_thapgn.Text = doc_thapGN.ToString("0.00");
                hienthi_domovan5.Text = doc_van5.ToString("0.00");
                hienthi_domovan6.Text = doc_van6.ToString("0.00");
                hienthi_nhietdo.Text = doc_nhietdo.ToString("0.00");
                hienthi_buimin.Text = doc_buimin.ToString("0.00");  
                hienthi_co2.Text = doc_co2.ToString("0.00");
                hienthi_luoilocbui.Text = doc_luoiloc.ToString("0.00");
                hienthi_ruabon.Text = doc_ruakhi.ToString("0.00");

                if (!tthaydoi_t1.Focused) tthaydoi_t1.Text = doc_T1.ToString("0.00");
                if (!thaydoi_t2.Focused) thaydoi_t2.Text = doc_T2.ToString("0.00");
                if (!thaydoi_t3.Focused) thaydoi_t3.Text = doc_T3.ToString("0.00");
                if (!thaydoi_t4.Focused) thaydoi_t4.Text = doc_T4.ToString("0.00");

                
                if (!thaydoi_nhietdo.Focused) thaydoi_nhietdo.Text = doc_nhietdo.ToString("0.00");
                if (!THAYDOI_BUIMIN.Focused) THAYDOI_BUIMIN.Text = doc_buimin.ToString("0.00");
                if (!thaydoi_co2.Focused) thaydoi_co2.Text = doc_co2.ToString("0.00");
                tickCount++;
                if (tickCount >= 20)
                {
                    tickCount = 0;
                    LuudulieuvaoSQL(doc_nhietdo,  doc_co2, doc_buimin, doc_T1, doc_T2, doc_T3, doc_T4);
                }
                Class1.NhietDo = doc_nhietdo;
                Class1.CO2 = doc_co2;
                Class1.BuiMin = doc_buimin;


            }

        }

        public Form1()
        {
            InitializeComponent();
        }
        
        private void OpenChildForm(Form childform)
        {
            if (currentFormchild != null)
            {
                currentFormchild.Close();
            }
            currentFormchild = childform;
            childform.TopLevel = false;
            childform.FormBorderStyle = FormBorderStyle.None;
            childform.Dock = DockStyle.Fill;
            panel_Body.Controls.Add(childform);
            panel_Body.Tag = childform;
            childform.BringToFront();
            childform.Show();

        }
 //thay đổi các trang trên thanh menu
        private void button_trang_chu_Click(object sender, EventArgs e)
        {
            if (currentFormchild != null)
            {
                currentFormchild.Close();
            }
        }

        private void button_cai_dat_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Form2(this.myPLC));

        }

        private void button_do_thi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Form3());

        }

        private void button_lich_su_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Form4());

        }
// thay đổi các giá trị hiển thị 
        private void THAYDOI_BUIMIN_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(THAYDOI_BUIMIN.Text, out value)) myPLC.Write("MD332", value);
        }

        private void thaydoi_nhietdo_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_nhietdo.Text, out value)) myPLC.Write("MD328", value);
        }

        private void thaydoi_co2_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_co2.Text, out value)) myPLC.Write("MD340", value);
        }


        private void tthaydoi_t1_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(tthaydoi_t1.Text, out value)) myPLC.Write("MD300", value);
        }

        private void thaydoi_t2_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_t2.Text, out value)) myPLC.Write("MD304", value);
        }

        private void thaydoi_t3_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_t3.Text, out value)) myPLC.Write("MD308", value);
        }

        private void thaydoi_t4_Leave(object sender, EventArgs e)
        {
            float value;
            if (float.TryParse(thaydoi_t4.Text, out value)) myPLC.Write("MD312", value);
        }
// cìa đặt các nút nhấn
        private void button_Auto_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.0", true);

        }
        private void button_Manu_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.0", false);

        }
        
        private void button_bat_Thapgiainhit_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.7", true);

        }

        private void button_tat_thapgiainhiet_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.7", false);

        }

        private void button_bat_van1_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.5", true);

        }

        private void button_tat_van1_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.5", false);

        }
        private void button_batdau_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.1", true);
            myPLC.Write("M10.2", false);

        }

        private void button_dung_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.1", false);
            myPLC.Write("M10.2", true);
        }
          
        private void M_ON_SIMULATION_Click(object sender, EventArgs e)
        {
            myPLC.Write("M15.0", true);
        }

        private void M_OFF_SIMULATION_Click(object sender, EventArgs e)
        {
            myPLC.Write("M15.0", false);
        }
       
       

        private void button_bat_bomGN1_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.3", true);
        }

        private void button_tat_bomGN1_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.3", false);
        }

        private void button_bat_bomthaikhi_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.5", true);
        }

        private void button_tat_bomthaikhi_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.5", false);
        }

        private void button_bat_bomGN2_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.4", true);

        }

        private void button_tat_bomGN2_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.4", false);

        }

        private void button_bat_van2_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.6", true);
        }

        private void button_tat_van2_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.6", false);

        }

        private void button_bat_van3_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.7", true);

        }

        private void button_tat_van3_Click(object sender, EventArgs e)
        {
            myPLC.Write("M10.7", false);

        }

        private void button_bat_van4_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.0", true);

        }

        private void button_tat_van4_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.0", false);

        }

        private void button_bat_quatAHU_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.3", true);

        }

        private void button_tat_quatAHU_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.3", false);

        }

        private void M_SW_ON_QUATLOCBUI_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.4", true);
        }

        private void button_tat_QUATLOCBUI_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.4", false);
        }

        private void button_bat_bomruakhi_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.6", true);
        }

        private void button_tat_bomruakhi_Click(object sender, EventArgs e)
        {
            myPLC.Write("M11.6", false);
        }

        private void panel_Body_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
