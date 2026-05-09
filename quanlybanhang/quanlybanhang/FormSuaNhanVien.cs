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
using static quanlybanhang.Form1;
namespace quanlybanhang
{
    public partial class FormSuaNhanVien : Form
    {
        
        private string maNhanVien; // Lưu mã nhân viên cần sửa

        public FormSuaNhanVien(string maNV)
        {
            InitializeComponent();
            maNhanVien = maNV;  
            LoadComboBoxes();
            LoadThongTinNhanVien(maNhanVien);
           
            this.Text = "GALAXYSHOP - Nhân viên";

        }
        private void LoadThongTinNhanVien(string maNV)
        {
            try
            {
                string query = "SELECT * FROM NhanVien WHERE MaNhanVien = @MaNhanVien";

                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNV);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtHo.Text = reader["Ho"].ToString();
                        txtTen.Text = reader["Ten"].ToString();
                        dtpNgaySinh.Value = Convert.ToDateTime(reader["NgaySinh"]);
                        cmbGioiTinh.SelectedItem = reader["GioiTinh"].ToString();
                        txtSDT.Text = reader["SoDienThoai"].ToString();
                        txtCCCD.Text = reader["CCCD"].ToString();
                        txtChucVu.Text = reader["ChucVu"].ToString();
                        txtLuong.Text = reader["Luong"].ToString();

                        // Load ảnh từ SQL (VARBINARY)
                        if (reader["HinhAnh"] != DBNull.Value)
                        {
                            byte[] imgData = (byte[])reader["HinhAnh"];
                            using (MemoryStream ms = new MemoryStream(imgData))
                            {
                                picNhanVien.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picNhanVien.Image = null; // Không có ảnh
                        }
                    }
                    reader.Close();

                    // Load quyền từ bảng TaiKhoan
                    string queryQuyen = "SELECT TenDangNhap, Quyen FROM TaiKhoan WHERE MaNhanVien = @MaNV";
                    SqlCommand cmdQuyen = new SqlCommand(queryQuyen, conn);
                    cmdQuyen.Parameters.AddWithValue("@MaNV", maNV);
                    SqlDataReader readerQuyen = cmdQuyen.ExecuteReader();

                    if (readerQuyen.Read())
                    {
                        string tenDangNhap = readerQuyen["TenDangNhap"].ToString();
                        string quyen = readerQuyen["Quyen"].ToString();

                        if (!cboquyen.Items.Contains("Admin"))
                            cboquyen.Items.Add("Admin");
                        if (!cboquyen.Items.Contains("User"))
                            cboquyen.Items.Add("User");

                        cboquyen.SelectedItem = quyen;

                        if (tenDangNhap.ToLower() == "admin")
                        {
                            txtHo.Enabled = false;
                            txtTen.Enabled = false;
                            dtpNgaySinh.Enabled = false;
                            cmbGioiTinh.Enabled = false;
                            txtSDT.Enabled = false;
                            txtCCCD.Enabled = false;
                            txtChucVu.Enabled = false;
                            txtLuong.Enabled = false;
                            txtHinhAnh.Enabled = false;
                            cboquyen.Enabled = false;
                            cboquyen.Text = quyen;
                            cboquyen.BackColor = Color.LightGray;
                        }
                        else
                        {
                            cboquyen.Enabled = true;
                            cboquyen.BackColor = Color.White;
                        }
                    }
                    readerQuyen.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Đọc ảnh từ đường dẫn thành mảng byte
                byte[] imageBytes = null;
                if (!string.IsNullOrWhiteSpace(txtHinhAnh.Text) && File.Exists(txtHinhAnh.Text))
                {
                    imageBytes = File.ReadAllBytes(txtHinhAnh.Text);
                }

                string query = @"UPDATE NhanVien SET
        Ho = @Ho,
        Ten = @Ten,
        NgaySinh = @NgaySinh,
        GioiTinh = @GioiTinh,
        SoDienThoai = @SDT,
        CCCD = @CCCD,
        ChucVu = @ChucVu,
        HinhAnh = @HinhAnh, -- Lưu dạng VARBINARY
        Luong = @Luong
    WHERE MaNhanVien = @MaNhanVien";

                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Ho", txtHo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Ten", txtTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@GioiTinh", cmbGioiTinh.Text);
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text.Trim());
                    cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text.Trim());
                    cmd.Parameters.AddWithValue("@Luong", int.Parse(txtLuong.Text.Trim()));
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

                    // Nếu có ảnh thì lưu, không thì NULL
                    if (imageBytes != null)
                        cmd.Parameters.Add("@HinhAnh", SqlDbType.VarBinary).Value = imageBytes;
                    else
                        cmd.Parameters.Add("@HinhAnh", SqlDbType.VarBinary).Value = DBNull.Value;

                    cmd.ExecuteNonQuery();

                    // Cập nhật quyền nếu được phép
                    if (cboquyen.Enabled && cboquyen.SelectedItem != null)
                    {
                        string queryQuyen = "UPDATE TaiKhoan SET Quyen = @Quyen WHERE MaNhanVien = @MaNV";
                        SqlCommand cmdQuyen = new SqlCommand(queryQuyen, conn);
                        cmdQuyen.Parameters.AddWithValue("@Quyen", cboquyen.SelectedItem.ToString());
                        cmdQuyen.Parameters.AddWithValue("@MaNV", maNhanVien);
                        cmdQuyen.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật nhân viên thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FormSuaNhanVien_Load(object sender, EventArgs e)
        {

        }
        private void LoadComboBoxes()
        {
            // Load giới tính
            cmbGioiTinh.Items.Clear();
            cmbGioiTinh.Items.Add("NAM");
            cmbGioiTinh.Items.Add("NU");

            // Load quyền
            cboquyen.Items.Clear();
            cboquyen.Items.Add("User");
            cboquyen.Items.Add("Admin");
        }
        private void btnChonanh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh nhân viên";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;

                    // Hiển thị ảnh lên PictureBox
                    picNhanVien.Image = Image.FromFile(filePath);

                    // Gán đường dẫn vào TextBox (có thể dùng để lưu/copy sau)
                    txtHinhAnh.Text = filePath;
                }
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

        private void txtLuong_KeyPress(object sender, KeyPressEventArgs e)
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
