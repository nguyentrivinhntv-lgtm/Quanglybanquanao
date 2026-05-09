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
using static quanlybanhang.Form1;

namespace quanlybanhang
{
    public partial class FormDoiMatKhau : Form
    {
       
        private string tenDangNhap;

        public FormDoiMatKhau(string tdn)
        {
            InitializeComponent();
            tenDangNhap = tdn;
            lbtendn.Text = tenDangNhap;
            this.Text = "GALAXYSHOP - Đổi mật khẩu";
      
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string mkCu = txtMatKhauCu.Text.Trim();
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string nhapLai = txtNhapLaiMK.Text.Trim();

            if (mkMoi != nhapLai)
            {
                MessageBox.Show("Mật khẩu mới không khớp!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = "SELECT MatKhau FROM TaiKhoan WHERE TenDangNhap = @TDN";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TDN", tenDangNhap);
                string matKhauDB = (string)cmd.ExecuteScalar();

                if (matKhauDB != SecurityHelper.HashPassword(mkCu))
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!");
                    return;
                }

                string queryUpdate = "UPDATE TaiKhoan SET MatKhau = @MK WHERE TenDangNhap = @TDN";
                SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn);
                cmdUpdate.Parameters.AddWithValue("@MK", SecurityHelper.HashPassword(mkMoi));
                cmdUpdate.Parameters.AddWithValue("@TDN", tenDangNhap);
                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }

        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool isPasswordHidden = true;
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                txtMatKhauCu.Clear();  // Xóa mật khẩu
                return;
            }

            if (isPasswordHidden)
            {
                txtMatKhauCu.UseSystemPasswordChar = false; // Hiện mật khẩu
                isPasswordHidden = false;
                // Bạn có thể đổi hình icon ở pictureBoxShowHide ở đây nếu muốn
            }
            else
            {
                txtMatKhauCu.UseSystemPasswordChar = true; // Ẩn mật khẩu
                isPasswordHidden = true;
                // Đổi lại icon nếu cần
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                txtMatKhauMoi.Clear();  // Xóa mật khẩu
                return;
            }

            if (isPasswordHidden)
            {
                txtMatKhauMoi.UseSystemPasswordChar = false; // Hiện mật khẩu
                isPasswordHidden = false;
                // Bạn có thể đổi hình icon ở pictureBoxShowHide ở đây nếu muốn
            }
            else
            {
                txtMatKhauCu.UseSystemPasswordChar = true; // Ẩn mật khẩu
                isPasswordHidden = true;
                // Đổi lại icon nếu cần
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                txtNhapLaiMK.Clear();  // Xóa mật khẩu
                return;
            }

            if (isPasswordHidden)
            {
                txtNhapLaiMK.UseSystemPasswordChar = false; // Hiện mật khẩu
                isPasswordHidden = false;
                // Bạn có thể đổi hình icon ở pictureBoxShowHide ở đây nếu muốn
            }
            else
            {
                txtNhapLaiMK.UseSystemPasswordChar = true; // Ẩn mật khẩu
                isPasswordHidden = true;
                // Đổi lại icon nếu cần
            }
        }
    }
}
