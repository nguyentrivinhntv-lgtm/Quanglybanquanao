using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace quanlybanhang
{
    public partial class Form1 : Form
    {

        
        public Form1()
        {
            InitializeComponent();
            BoTronForm(40);
            this.Text = "GALAXYSHOP - Đăng nhập";
       
        }
        public static class session
        {
            public static string connectionString = @"Data Source=192.168.23.251\SQLEXPRESS,1433;Initial Catalog=QUANLYBANHANG;Persist Security Info=True;User ID=vinhmc;Password=123;TrustServerCertificate=True";

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
        private void BoTronForm(int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90); // góc trên trái
            path.AddArc(new Rectangle(this.Width - radius, 0, radius, radius), 270, 90); // góc trên phải
            path.AddArc(new Rectangle(this.Width - radius, this.Height - radius, radius, radius), 0, 90); // góc dưới phải
            path.AddArc(new Rectangle(0, this.Height - radius, radius, radius), 90, 90); // góc dưới trái
            path.CloseFigure();

            this.Region = new Region(path);
        }

        private void tb_tendn_TextChanged(object sender, EventArgs e)
        {

        }
        public static class GlobalUser
        {
            public static string UserName { get; set; }
            public static string Role { get; set; }
        }

        public static class SecurityHelper
        {
            public static string HashPassword(string password)
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(password);
                    byte[] hash = sha256.ComputeHash(bytes);

                    StringBuilder sb = new StringBuilder();
                    foreach (byte b in hash)
                        sb.Append(b.ToString("x2")); // hex
                    return sb.ToString();
                }
            }
        }
        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string tendn = tb_tendn.Text.Trim();
            string matkhau = tb_matkhau.Text.Trim();

            if (string.IsNullOrEmpty(tendn) || string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string matkhauBam = SecurityHelper.HashPassword(matkhau); // Băm mật khẩu người dùng nhập

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @tendn AND MatKhau = @matkhau";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@tendn", tendn);
                    cmd.Parameters.AddWithValue("@matkhau", matkhauBam); // So sánh với mật khẩu đã băm

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        // Lấy quyền
                        string roleQuery = "SELECT Quyen FROM TaiKhoan WHERE TenDangNhap = @tendn";
                        SqlCommand roleCmd = new SqlCommand(roleQuery, conn);
                        roleCmd.Parameters.AddWithValue("@tendn", tendn);
                        string role = roleCmd.ExecuteScalar()?.ToString();

                        // Lưu thông tin đăng nhập toàn cục
                        GlobalUser.UserName = tendn;
                        GlobalUser.Role = role;

     
                        tb_matkhau.Clear();
                        tb_tendn.Clear();

                       FormMain main = new FormMain(tendn, role); // truyền cả role vào
                    // gán mã từ DB
                    
                        this.Hide();
                        main.ShowDialog();
                        this.Show();

                    }
                    else
                    {
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private bool isPasswordHidden = true;

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            // Nếu bạn muốn click giữ Ctrl để xóa mật khẩu:
            if (Control.ModifierKeys == Keys.Control)
            {
                tb_matkhau.Clear();  // Xóa mật khẩu
                return;
            }

            if (isPasswordHidden)
            {
                tb_matkhau.UseSystemPasswordChar = false; // Hiện mật khẩu
                isPasswordHidden = false;
                // Bạn có thể đổi hình icon ở pictureBoxShowHide ở đây nếu muốn
            }
            else
            {
                tb_matkhau.UseSystemPasswordChar = true; // Ẩn mật khẩu
                isPasswordHidden = true;
                // Đổi lại icon nếu cần
            }
        }

        private void lb_xoa_Click(object sender, EventArgs e)
        {
            tb_matkhau.Clear();
            tb_tendn.Clear();
        }

        private void tb_matkhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tb_matkhau.Clear();
            tb_tendn.Clear();
        }
    }
}
