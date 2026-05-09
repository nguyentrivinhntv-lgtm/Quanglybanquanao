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
    public partial class froxemsanpham : Form
    {
       
        private int maHangXem;
        private uckichthuocaosua uckichthuocaosua;
        private uckichthuocquansua uckichthuocquansua;
        public froxemsanpham(int maHang)
        {
            InitializeComponent();
            maHangXem = maHang;
            this.Text = "GALAXYSHOP - Xem sản phẩm";
         
            LoadLoaiHang();
            LoadNhaCungCap();
            LoadThongTinSanPham();

            cboLoaiHang.Enabled = false;
        }
        private void LoadThongTinSanPham()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM MatHang WHERE MaHang = @MaHang";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHang", maHangXem);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            txtTenHang.Text = rd["TenHang"].ToString();
                            txtDonViTinh.Text = rd["DonViTinh"].ToString();
                            txtGiaNhap.Text = rd["GiaNhapHang"].ToString();
                            txtGiaBan.Text = rd["DonGia"].ToString();
                            numVAT.Value = rd["VAT"] != DBNull.Value ? Convert.ToDecimal(rd["VAT"]) : 0;
                            int maNCC = rd["MaNCC"] != DBNull.Value ? Convert.ToInt32(rd["MaNCC"]) : 0;
                            int maLoai = rd["MaLoai"] != DBNull.Value ? Convert.ToInt32(rd["MaLoai"]) : 0;

                            cboLoaiHang.SelectedValue = maLoai;
                            cboNhaCungCap.SelectedValue = maNCC;

                            // Xử lý ảnh từ dữ liệu VARBINARY
                            if (rd["HinhAnh"] != DBNull.Value)
                            {
                                byte[] imageData = (byte[])rd["HinhAnh"];
                                using (MemoryStream ms = new MemoryStream(imageData))
                                {
                                    picHinhAnh.Image = Image.FromStream(ms);
                                }

                                // Nếu muốn lưu tạm file ảnh (tuỳ bạn có cần)
                                // File.WriteAllBytes(Application.StartupPath + @"\AnhSanPham\" + "temp.jpg", imageData);
                            }
                            else
                            {
                                picHinhAnh.Image = null; // Hoặc ảnh mặc định
                            }
                        }
                    }
                }
            }

            // Làm tất cả control readonly
            txtTenHang.ReadOnly = true;
            txtDonViTinh.ReadOnly = true;
            txtGiaNhap.ReadOnly = true;
            txtGiaBan.ReadOnly = true;
            txtHinhAnh.ReadOnly = true;
            cboNhaCungCap.Enabled = false;
            cboLoaiHang.Enabled = false;
            numVAT.Enabled = false;

            btnChonanh.Visible = false; // Ẩn nút chọn ảnh
        }


        private void LoadLoaiHang()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = "SELECT MaLoai, TenLoai FROM LoaiHang";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboLoaiHang.DataSource = dt;
                cboLoaiHang.DisplayMember = "TenLoai";
                cboLoaiHang.ValueMember = "MaLoai";
            }
        }

        private void LoadNhaCungCap()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = "SELECT MaNCC, TenNCC FROM NhaCungCap";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboNhaCungCap.DataSource = dt;
                cboNhaCungCap.DisplayMember = "TenNCC";
                cboNhaCungCap.ValueMember = "MaNCC";
            }
        }

        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiHang.SelectedItem is DataRowView row)
            {
                int maLoai = Convert.ToInt32(row["MaLoai"]);

                flowPanelKichThuoc.Controls.Clear();

                if (maLoai == 1)
                {
                    uckichthuocaosua = new uckichthuocaosua(maHangXem);
                    DisableAllControls(uckichthuocaosua);
                    flowPanelKichThuoc.Controls.Add(uckichthuocaosua);
                }
                else if (maLoai == 2)
                {
                    uckichthuocquansua = new uckichthuocquansua(maHangXem);
                    DisableAllControls(uckichthuocquansua);
                    flowPanelKichThuoc.Controls.Add(uckichthuocquansua);
                }
            }
        }
        private void DisableAllControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox tb)
                    tb.ReadOnly = true;
                else if (control is NumericUpDown nud)
                    nud.Enabled = false;
                else
                    control.Enabled = false;
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
