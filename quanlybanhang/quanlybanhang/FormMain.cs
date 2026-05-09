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
using System.Security.Cryptography.X509Certificates;
using System.Drawing.Text;
using static quanlybanhang.Form1;
using System.Text.RegularExpressions;

namespace quanlybanhang
{

    public partial class FormMain : Form
    {
      
        private string tenDangNhap;
        private int panelMenuStartLeft;
        private enum TrangThaiGiaoDien { None, BanHang, KhachHang, NhanVien, CaNhan}

        private TrangThaiGiaoDien giaoDienDangChon = TrangThaiGiaoDien.None;
        
        private string quyen;
        public FormMain(string tenDangNhap, string quyen)
        {
            InitializeComponent();
            this.tenDangNhap = tenDangNhap;
            this.quyen = quyen; // Gán quyền đúng!
 
            this.Text = "GALAXYSHOP - Trang chủ";

            lblTaiKhoan.Text = tenDangNhap;
            lbquyen.Text = quyen;

        }
     
        

        private void FormMain_Load(object sender, EventArgs e)
        {
           
            

            if (quyen == "Admin")
            {
                // Bật các chức năng chỉ Admin dùng
                btn_nhanvien.Visible = true;
                btn_sanpham.Visible = true;
                // ... nút nào dành riêng Admin thì bật lên
            }
            else
            {
                // Ẩn hoặc vô hiệu hóa nếu không phải Admin
                btn_nhanvien.Visible = false;
                btn_sanpham.Visible = false;
            }
            btn_banhang.Click += btn_banhang_Click;
            btn_khachhang.Click += btn_khachhang_Click;
            btn_nhanvien.Click += btn_nhanvien_Click;



            panelMenuStartLeft = panelMenu.Left;
            HienThiThongTinNhanVien(tenDangNhap);

           

        }
        
        private uc_banhang ucBanHang;

        private void btn_banhang_Click(object sender, EventArgs e)
        {

            string maNV = lb_manv.Text; // đây là label chứa mã nhân viên trong FormMain
            string tenNV = lbtenv.Text; // đây là label chứa họ tên nhân viên trong FormMain
            giaoDienDangChon = TrangThaiGiaoDien.BanHang;
           
            panelContent.Controls.Clear();
            ucBanHang = new uc_banhang(maNV, tenNV, quyen);
            ucBanHang.Dock = DockStyle.Fill;
            panelContent.Controls.Add(ucBanHang);
           
        }


       

      

        public DataTable LayThongTinNhanVien(string tenDangNhap)
        {
            string query = @"
                SELECT NV.MaNhanVien, NV.Ho, NV.Ten, NV.HinhAnh 
                FROM TaiKhoan TK 
                JOIN NhanVien NV ON TK.MaNhanVien = NV.MaNhanVien 
                WHERE TK.TenDangNhap = @tenDangNhap";

            // CHỖ NÀY BẠN THAY BẰNG CHUỖI KẾT NỐI CỦA BẠN
           

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@tenDangNhap", tenDangNhap);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        private void HienThiThongTinNhanVien(string tenDangNhap)
        {
            try
            {
                DataTable dt = LayThongTinNhanVien(tenDangNhap);

                if (dt.Rows.Count > 0)
                {
                    lb_manv.Text = dt.Rows[0]["MaNhanVien"].ToString();
                    lbtenv.Text = dt.Rows[0]["Ho"].ToString() + " " + dt.Rows[0]["Ten"].ToString();

                    // Lấy dữ liệu ảnh dưới dạng byte[]
                    if (dt.Rows[0]["HinhAnh"] != DBNull.Value)
                    {
                        byte[] imageBytes = (byte[])dt.Rows[0]["HinhAnh"];

                        // Dispose ảnh cũ nếu có
                        if (pb_hinhanhnv.Image != null)
                        {
                            pb_hinhanhnv.Image.Dispose();
                            pb_hinhanhnv.Image = null;
                        }

                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            pb_hinhanhnv.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        // Không có ảnh thì có thể load ảnh mặc định hoặc để null
                        pb_hinhanhnv.Image = null;
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin nhân viên.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thông tin nhân viên: " + ex.Message);
            }
        }


        


      

        private void LoadNhanVienInterface()
        {
            panelContent.Controls.Clear();

            uc_nhanvien uc = new uc_nhanvien(tenDangNhap);
            uc.Dock = DockStyle.Fill;
          
            panelContent.Controls.Add(uc);
        }

        private void LoadSanPhamInterface()
        {
            panelContent.Controls.Clear();
            string maNV = lb_manv.Text; // đây là label chứa mã nhân viên trong FormMain

            uc_sampham uc = new uc_sampham(maNV);
            uc.Dock = DockStyle.Fill;

            panelContent.Controls.Add(uc);
        }


        private void btn_sanpham_Click(object sender, EventArgs e)
        {
            if (GlobalUser.Role != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maNV = lb_manv.Text; // đây là label chứa mã nhân viên trong FormMain
  
            giaoDienDangChon = TrangThaiGiaoDien.NhanVien;
            LoadSanPhamInterface();
        }

        private void btn_khachhang_Click(object sender, EventArgs e)
        {
            giaoDienDangChon = TrangThaiGiaoDien.KhachHang;
            LoadKhachHangInterface();
        }
        private void LoadKhachHangInterface()
        {
            panelContent.Controls.Clear();
            uc_khachhang uc = new uc_khachhang(quyen);
            uc.Dock = DockStyle.Fill;
       
            panelContent.Controls.Add(uc);
        }
     
        private void btn_nhanvien_Click(object sender, EventArgs e)
        {
            if (GlobalUser.Role != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tendn = tenDangNhap;
            giaoDienDangChon = TrangThaiGiaoDien.NhanVien;
            LoadNhanVienInterface();
        }

        public uc_canhan uccahan;
        private void btn_canhan_Click(object sender, EventArgs e)
        {

            string maNV = lb_manv.Text; // đây là label chứa mã nhân viên trong FormMain
            string tenNV = lbtenv.Text; // đây là label chứa họ tên nhân viên trong FormMain
            giaoDienDangChon = TrangThaiGiaoDien.CaNhan;

            panelContent.Controls.Clear();
            uccahan = new uc_canhan(maNV, tenNV, tenDangNhap);
            uccahan.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uccahan);

        }

    }
}
