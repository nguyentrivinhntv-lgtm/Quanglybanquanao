using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static quanlybanhang.uc_sampham;
using System.IO;
using System.Data.SqlClient;
using static quanlybanhang.Form1;
namespace quanlybanhang
{
    public partial class uc_sanpham_item : UserControl
    {
        public Button btnXem => this.btnXemChiTiet;
        public Button btnSua => this.btnSuaSanPham;
        public Button btnXoa => this.btnXoaSanPham;
        public uc_sanpham_item()
        {
            InitializeComponent();
        }
        public void SetData(SanPhamModel sp)
        {
            try
            {
                lblTenSP.Text = sp.TenMatHang;

                decimal giaCoVAT = sp.DonGia + (sp.DonGia * sp.VAT / 100);
                lblGiaBan.Text = $"Giá: {giaCoVAT:N0} đ (đã VAT)";

                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    string query = "SELECT HinhAnh FROM MatHang WHERE MaHang = @MaMatHang";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaMatHang", sp.MaMatHang);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])result;
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                picAnh.Image?.Dispose();  // Giải phóng ảnh cũ nếu có
                                picAnh.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picAnh.Image?.Dispose();
                            picAnh.Image = null;  // hoặc gán ảnh mặc định
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load ảnh: " + ex.Message);
            }
        }




    }
}
