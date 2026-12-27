using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;
namespace _434343
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            cboChonBang.Items.Add("Dữ liệu cảm biến chính");
            cboChonBang.Items.Add("Hệ thống AHU");
            cboChonBang.SelectedIndex = 0; 

            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy HH:mm:ss";

            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy HH:mm:ss";

            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Now;
        }

        private void btnXemLichSu_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-3DRK9GS\SQLEXPRESS;Initial Catalog=BAI_THI_SCADA;Integrated Security=True;TrustServerCertificate=True;";

            string tenBang = "";
            if (cboChonBang.SelectedIndex == 0)
            {
                tenBang = "Bang1_CamBien";
            }
            else
            {
                tenBang = "HeThong_AHU";
            }

            string query = $"SELECT * FROM {tenBang} WHERE ThoiGian BETWEEN @TuNgay AND @DenNgay ORDER BY ThoiGian DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value);
                        cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvLichSu.DataSource = dt;

                        dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu trong khoảng thời gian này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải lịch sử: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
