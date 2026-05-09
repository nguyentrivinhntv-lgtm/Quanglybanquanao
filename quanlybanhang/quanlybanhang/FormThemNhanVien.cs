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
using System.IO;
using System.Security.Cryptography;
using static quanlybanhang.Form1;
using DocumentFormat.OpenXml.Office.Word;


namespace quanlybanhang
{
    public partial class FormThemNhanVien : Form
    {
        
        private bool isReadOnly = false;
        private int manhanvien ;
        private string tendangnhap;
        public FormThemNhanVien(int maNV, bool readOnly,string tendn)
        {
            InitializeComponent();
            manhanvien = maNV;
            isReadOnly = readOnly;
            this.Text = "GALAXYSHOP - Thêm nhân viên";
            tendangnhap = tendn;
            // Lưu tên đăng nhập để dùng sau này
            if (isReadOnly && maNV > 0)
            {
                this.Text = "GALAXYSHOP - Xem thông tin nhân viên";
                btnLuu.Text = "Cập nhật";
                btnLuu.Enabled = true;
            }
            else
            {
                btnLuu.Text = "Thêm mới";
                btnLuu.Enabled = true;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string ho = txtHo.Text.Trim();
            string ten = txtTen.Text.Trim();
            DateTime ngaySinh = dtpNgaySinh.Value;
            string gioiTinh = cmbGioiTinh.Text;
            string sdt = txtSDT.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string chucVu = txtChucVu.Text.Trim();
            string sourceImagePath = txtHinhAnh.Text; // Đường dẫn ảnh gốc
            int luong;

            if (!int.TryParse(txtluong.Text.Trim(), out luong))
            {
                MessageBox.Show("Lương không hợp lệ!");
                return;
            }

            // Đọc ảnh thành byte[]
            byte[] imageBytes = null;
            if (!string.IsNullOrEmpty(sourceImagePath) && File.Exists(sourceImagePath))
            {
                imageBytes = File.ReadAllBytes(sourceImagePath);
            }

            string query = @"
INSERT INTO NhanVien (Ho, Ten, NgaySinh, GioiTinh, SoDienThoai, CCCD, ChucVu, HinhAnh, Luong)
VALUES (@Ho, @Ten, @NgaySinh, @GioiTinh, @SoDienThoai, @CCCD, @ChucVu, @HinhAnh, @Luong);
SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ho", ho);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@SoDienThoai", sdt);
                cmd.Parameters.AddWithValue("@CCCD", cccd);
                cmd.Parameters.AddWithValue("@ChucVu", chucVu);

                // Lưu byte[] vào SQL
                if (imageBytes != null)
                    cmd.Parameters.Add("@HinhAnh", SqlDbType.VarBinary).Value = imageBytes;
                else
                    cmd.Parameters.Add("@HinhAnh", SqlDbType.VarBinary).Value = DBNull.Value;

                cmd.Parameters.AddWithValue("@Luong", luong);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    int maNhanVien = Convert.ToInt32(result);
                    string tenDangNhap = maNhanVien.ToString();
                    string matKhau = HashPassword("1111");
                    string quyen = cboQuyen.SelectedItem?.ToString() ?? "User";

                    string insertTK = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Quyen, MaNhanVien) VALUES (@TDN, @MK, @Q, @MaNV)";
                    SqlCommand cmdTK = new SqlCommand(insertTK, conn);
                    cmdTK.Parameters.AddWithValue("@TDN", tenDangNhap);
                    cmdTK.Parameters.AddWithValue("@MK", matKhau);
                    cmdTK.Parameters.AddWithValue("@Q", quyen);
                    cmdTK.Parameters.AddWithValue("@MaNV", maNhanVien);
                    cmdTK.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Thêm nhân viên và tài khoản thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2")); // chuyển từng byte thành hex
                }
                return sb.ToString();
            }
        }
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtHinhAnh.Text = ofd.FileName;
                picNhanVien.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void FormThemNhanVien_Load(object sender, EventArgs e)
        {
            loadthongtin();
            cboQuyen.Items.AddRange(new string[] { "Admin", "User" });
            cboQuyen.SelectedIndex = 1; // Mặc định là User
            cmbGioiTinh.Items.AddRange(new string[] { "NAM", "NU" });
        }
        private void loadthongtin()
        {
            if (isReadOnly && manhanvien > 0)
            {
                bool isAdmin = tendangnhap == "admin";
                btnLuu.Enabled = isAdmin;
                btnChonanh.Enabled = isAdmin;
                txtHo.ReadOnly = txtTen.ReadOnly = txtSDT.ReadOnly = txtCCCD.ReadOnly = txtChucVu.ReadOnly = txtluong.ReadOnly = !isAdmin;
                cmbGioiTinh.Enabled = isAdmin;
                dtpNgaySinh.Enabled = isAdmin;
                cboQuyen.Visible = isAdmin;
                lbchonquyen.Visible = isAdmin;

                string query = "SELECT * FROM NhanVien WHERE MaNhanVien = @MaNV";
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNV", manhanvien);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtHo.Text = reader["Ho"].ToString();
                        txtTen.Text = reader["Ten"].ToString();
                        dtpNgaySinh.Value = Convert.ToDateTime(reader["NgaySinh"]);
                        cmbGioiTinh.Text = reader["GioiTinh"].ToString();
                        txtSDT.Text = reader["SoDienThoai"].ToString();
                        txtCCCD.Text = reader["CCCD"].ToString();
                        txtChucVu.Text = reader["ChucVu"].ToString();
                        txtluong.Text = reader["Luong"].ToString();

                        // Lấy ảnh dạng byte[] từ SQL
                        if (reader["HinhAnh"] != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])reader["HinhAnh"];
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                picNhanVien.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picNhanVien.Image = null; // Nếu không có ảnh
                        }
                    }
                }
            }
        }

        private void txtluong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Không cho nhập nhiều dấu chấm
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Không cho nhập nhiều dấu chấm
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtCCCD_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Không cho nhập nhiều dấu chấm
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }
    }
}
