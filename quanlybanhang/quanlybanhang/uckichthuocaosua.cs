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
    public partial class uckichthuocaosua : UserControl
    {
        private List<string> kichThuocAo = new List<string> { "S", "M", "L", "XL", "XXL", "XXXL" };
      
        private int maHang;
        public uckichthuocaosua(int maHang)
        {
            InitializeComponent();
      
            this.maHang = maHang;
            LoadKichThuoc();

        }
        private void LoadKichThuoc()
        {
            Dictionary<string, int> soLuongTheoSize = new Dictionary<string, int>();
           

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = @"SELECT K.TenKichThuoc, MK.SoLuong
                         FROM MatHang_KichThuoc MK
                         JOIN KichThuoc K ON MK.MaKichThuoc = K.MaKichThuoc
                         WHERE MK.MaHang = @MaHang";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHang", maHang);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string tenKichThuoc = reader["TenKichThuoc"].ToString().Trim();
                    int soLuong = reader["SoLuong"] != DBNull.Value ? Convert.ToInt32(reader["SoLuong"]) : 0;

                    // Thêm vào Dictionary
                    if (!soLuongTheoSize.ContainsKey(tenKichThuoc))
                        soLuongTheoSize[tenKichThuoc] = soLuong;

                    // Ghi log nếu cần debug
                    Console.WriteLine($"Tên kích thước: {tenKichThuoc}, Số lượng: {soLuong}");
                }
                reader.Close();
            }

            // Gán số lượng vào các TextBox
            txtS.Text = soLuongTheoSize.ContainsKey("S") ? soLuongTheoSize["S"].ToString() : "0";
            txtM.Text = soLuongTheoSize.ContainsKey("M") ? soLuongTheoSize["M"].ToString() : "0";
            txtL.Text = soLuongTheoSize.ContainsKey("L") ? soLuongTheoSize["L"].ToString() : "0";
            txtXL.Text = soLuongTheoSize.ContainsKey("XL") ? soLuongTheoSize["XL"].ToString() : "0";
            txtXXL.Text = soLuongTheoSize.ContainsKey("XXL") ? soLuongTheoSize["XXL"].ToString() : "0";
            txtXXXL.Text = soLuongTheoSize.ContainsKey("XXXL") ? soLuongTheoSize["XXXL"].ToString() : "0";
        }

        public Dictionary<string, int> LaySoLuongKichThuoc()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (string size in kichThuocAo)
            {
                string tenTxt = "txt" + size;
                Control[] found = this.Controls.Find(tenTxt, true);
                if (found.Length > 0 && found[0] is TextBox)
                {
                    int sl = 0;
                    int.TryParse(((TextBox)found[0]).Text, out sl);
                    result[size] = sl;
                }
            }

            return result;
        }
        public void HienThiSoLuong(Dictionary<string, int> soLuongTheoSize)
        {
            txtS.Text = soLuongTheoSize.ContainsKey("S") ? soLuongTheoSize["S"].ToString() : "0";
            txtM.Text = soLuongTheoSize.ContainsKey("M") ? soLuongTheoSize["M"].ToString() : "0";
            txtL.Text = soLuongTheoSize.ContainsKey("L") ? soLuongTheoSize["L"].ToString() : "0";
            txtXL.Text = soLuongTheoSize.ContainsKey("XL") ? soLuongTheoSize["XL"].ToString() : "0";
            txtXXL.Text = soLuongTheoSize.ContainsKey("XXL") ? soLuongTheoSize["XXL"].ToString() : "0";
            txtXXXL.Text = soLuongTheoSize.ContainsKey("XXXL") ? soLuongTheoSize["XXXL"].ToString() : "0";
        }

    }
}
