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

    public partial class FormThemKhachHang : Form
    {
        private string quyendn;
        public string SoDienThoaiMoi { get; private set; }
        public float PhanTramGiam { get; private set; } = 5;
        public DateTime NgayBatDauGiam { get; private set; } = DateTime.Today;
        public DateTime NgayKetThucGiam { get; private set; } = DateTime.Today.AddDays(30);
        public FormThemKhachHang( string quyen)
        {
            InitializeComponent();
            // trong InitializeComponent hoặc Designer.cs
            this.Text = "GALAXYSHOP - Thêm khách hàng";
            quyendn = quyen;

        }
     
        private void btnThem_Click(object sender, EventArgs e)
        {
            string ten = txtTenKH.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            float giam = (float)nudPhanTramGiam.Value;
            DateTime ngayBD = dtpNgayBatDau.Value.Date;
            DateTime ngayKT = dtpNgayKetThuc.Value.Date;

            if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên và số điện thoại!");
                return;
            }
            if (ngayKT <= ngayBD)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(
                session.connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1) thêm KH & lấy ID mới
                    string sqlKH =
                        "INSERT INTO KhachHang (TenKhachHang, SoDienThoai, DiaChi) " +
                        "OUTPUT INSERTED.MaKhachHang " +
                        "VALUES (@ten, @sdt, @diachi)";
                    SqlCommand cmdKH = new SqlCommand(sqlKH, conn, tran);
                    cmdKH.Parameters.AddWithValue("@ten", ten);
                    cmdKH.Parameters.AddWithValue("@sdt", sdt);
                    cmdKH.Parameters.AddWithValue("@diachi", diaChi);
                    int newID = (int)cmdKH.ExecuteScalar();

                    // 2) nếu có giảm giá → thêm SALE
                    if (giam > 0)
                    {
                        string sqlSale =
                            "INSERT INTO Sale (MaKhachHang, PhanTramGiam, NgayBatDau, NgayKetThuc) " +
                            "VALUES (@makh, @giam, @nbd, @nkt)";
                        SqlCommand cmdSale = new SqlCommand(sqlSale, conn, tran);
                        cmdSale.Parameters.AddWithValue("@makh", newID);
                        cmdSale.Parameters.AddWithValue("@giam", giam);
                        cmdSale.Parameters.AddWithValue("@nbd", ngayBD);
                        cmdSale.Parameters.AddWithValue("@nkt", ngayKT);
                        cmdSale.ExecuteNonQuery();
                    }

                    tran.Commit();
                    // —— trả dữ liệu ra ngoài
                    SoDienThoaiMoi = sdt;
                    PhanTramGiam = giam;
                    NgayBatDauGiam = ngayBD;
                    NgayKetThucGiam = ngayKT;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi thêm khách hàng/khuyến mãi: " + ex.Message);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void FormThemKhachHang_Load(object sender, EventArgs e)
        {
            nudPhanTramGiam.ReadOnly = quyendn != "admin";
            nudPhanTramGiam.Text = "5"; // Mặc định phần trăm giảm là 5%
        }
    }
}
