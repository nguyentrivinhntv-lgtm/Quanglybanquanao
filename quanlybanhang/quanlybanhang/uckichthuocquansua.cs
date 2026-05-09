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
    public partial class uckichthuocquansua : UserControl
    {
   

        private List<string> kichThuocQuan = new List<string> { "36", "37", "38", "39", "40", "41", "42", "43", "44", "45" };
      
        private FlowLayoutPanel flowLayoutPanelKichThuoc;
        private int maHang;
        public uckichthuocquansua(int maHang)
        {
            InitializeComponent();
           
            this.maHang = maHang;
            LoadKichThuoc();
        }
        // Load số lượng theo kích thước từ DB và gán vào các TextBox như txt36, txt37, ...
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
                    string tenKichThuoc = reader["TenKichThuoc"].ToString();
                    int soLuong = Convert.ToInt32(reader["SoLuong"]);
                    soLuongTheoSize[tenKichThuoc] = soLuong;
                }
            }

            // Gán dữ liệu vào các TextBox tương ứng
            txt36.Text = soLuongTheoSize.ContainsKey("36") ? soLuongTheoSize["36"].ToString() : "0";
            txt37.Text = soLuongTheoSize.ContainsKey("37") ? soLuongTheoSize["37"].ToString() : "0";
            txt38.Text = soLuongTheoSize.ContainsKey("38") ? soLuongTheoSize["38"].ToString() : "0";
            txt39.Text = soLuongTheoSize.ContainsKey("39") ? soLuongTheoSize["39"].ToString() : "0";
            txt40.Text = soLuongTheoSize.ContainsKey("40") ? soLuongTheoSize["40"].ToString() : "0";
            txt41.Text = soLuongTheoSize.ContainsKey("41") ? soLuongTheoSize["41"].ToString() : "0";
            txt42.Text = soLuongTheoSize.ContainsKey("42") ? soLuongTheoSize["42"].ToString() : "0";
            txt43.Text = soLuongTheoSize.ContainsKey("43") ? soLuongTheoSize["43"].ToString() : "0";
            txt44.Text = soLuongTheoSize.ContainsKey("44") ? soLuongTheoSize["44"].ToString() : "0";
            txt45.Text = soLuongTheoSize.ContainsKey("45") ? soLuongTheoSize["45"].ToString() : "0";

        }
        // Lấy số lượng nhập cho từng kích thước quần
        public Dictionary<string, int> LaySoLuongKichThuoc()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (string size in kichThuocQuan)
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
            txt36.Text = soLuongTheoSize.ContainsKey("36") ? soLuongTheoSize["36"].ToString() : "0";
            txt37.Text = soLuongTheoSize.ContainsKey("37") ? soLuongTheoSize["37"].ToString() : "0";
            txt38.Text = soLuongTheoSize.ContainsKey("38") ? soLuongTheoSize["38"].ToString() : "0";
            txt39.Text = soLuongTheoSize.ContainsKey("39") ? soLuongTheoSize["39"].ToString() : "0";
            txt40.Text = soLuongTheoSize.ContainsKey("40") ? soLuongTheoSize["40"].ToString() : "0";
            txt41.Text = soLuongTheoSize.ContainsKey("41") ? soLuongTheoSize["41"].ToString() : "0";
            txt42.Text = soLuongTheoSize.ContainsKey("42") ? soLuongTheoSize["42"].ToString() : "0";
        }


    }


}
