using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static quanlybanhang.uc_nhanvien;
using System.IO;
using static quanlybanhang.Form1;
using System.Data.SqlClient;

namespace quanlybanhang
{
    public partial class uc_nhanvien_item : UserControl
    {
     
        public uc_nhanvien_item()
        {
            InitializeComponent();
        }
        public void SetData(NhanVienModel nv)
        {
            try
            {
                lblMaNhanVien.Text = "Mã NV: " + nv.MaNhanVien;
                lblHoTenNhanVien.Text = "Họ tên: " + nv.HoTen;
                lblNgaySinh.Text = "Ngày sinh: " + nv.NgaySinh.ToString("yyyy-MM-dd");
                lblGioiTinh.Text = "Giới tính: " + nv.GioiTinh;
                lblSDT.Text = "SĐT: " + nv.SoDienThoai;
                lblCCCD.Text = "CCCD: " + nv.CCCD;
                lblChucVu.Text = "Chức vụ: " + nv.ChucVu;

                // 🔹 Lấy ảnh từ SQL Server
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    string query = "SELECT HinhAnh FROM NhanVien WHERE MaNhanVien = @MaNV";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", nv.MaNhanVien);
                        object result = cmd.ExecuteScalar();

                        if (result != DBNull.Value && result != null)
                        {
                            byte[] imageBytes = (byte[])result;
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                picAnhNhanVien.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picAnhNhanVien.Image = null;  // hoặc ảnh mặc định
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load ảnh: " + ex.Message);
            }
        }


        public Button btnSua => btnsua;       // Thay btnSua_ bằng tên thực tế
        public Button btnXoa => btnxoa;
        public Button btnReset => btnResetPassword;

      
    }
}
