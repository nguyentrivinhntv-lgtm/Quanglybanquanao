using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static quanlybanhang.Form1;

namespace quanlybanhang
{
    public partial class fromnhacc : Form
    {
       
        public fromnhacc()
        {
            InitializeComponent();
            TaoMaNhaCungCapTuDong();
            this.Text = "GALAXYSHOP - Nhà cung cấp";
        
        }
        private void TaoMaNhaCungCapTuDong()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(MaNCC), 0) + 1 FROM NhaCungCap", conn);
                int maMoi = (int)cmd.ExecuteScalar();
                lbmancc.Text = maMoi.ToString();
            }
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            string ten = txttenncc.Text.Trim();
            string sdt = txtsdt.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();
            int maNCC = int.Parse(lbmancc.Text);

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO NhaCungCap(MaNCC, TenNCC, SoDienThoai, DiaChi)
                             VALUES (@MaNCC, @Ten, @SDT, @DiaChi)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Thêm nhà cung cấp thành công!");
                    this.Close(); // hoặc Reset form để thêm tiếp
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
