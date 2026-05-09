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
using System.Windows.Forms.DataVisualization.Charting;
using static quanlybanhang.Form1;
namespace quanlybanhang
{
    public partial class uc_canhan : UserControl

    {
       
        private string maNhanVien;
        private string tenNhanVien; 
        private string tendangnhap;
        public uc_canhan(string maNV, string tenNV, string tendn)
        {
            InitializeComponent();
            lbtennhanvien.Text = tenNV;
            tenNhanVien = tenNV;
            maNhanVien = maNV;
            tendangnhap = tendn; // Lưu lại để dùng sau
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uc_canhan_Load(object sender, EventArgs e)
        {
            loadthongtin();

            dtpTuNgay.Value = DateTime.Today.AddMonths(-1); // Mặc định từ tháng trước
            dtpDenNgay.Value = DateTime.Today;

        }
        private void loadthongtin()
        {
            string query = "SELECT ChucVu, HinhAnh FROM NhanVien WHERE MaNhanVien = @MaNV";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNhanVien);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Load chức vụ
                    lbchucvu.Text = reader["ChucVu"].ToString();

                    // Load ảnh từ VARBINARY(MAX)
                    if (reader["HinhAnh"] != DBNull.Value)
                    {
                        byte[] imageData = (byte[])reader["HinhAnh"];
                        using (MemoryStream ms = new MemoryStream(imageData))
                        {
                            picanh.Image = Image.FromStream(ms);
                            picanh.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    else
                    {
                        picanh.Image = null; // Hoặc đặt ảnh mặc định
                    }
                }
            }
        }

        private void btnxemthongtincanhan_Click(object sender, EventArgs e)
        {
            // int maNV = LayMaNhanVienDangNhap(); // lỗi
            int maNV = int.Parse(maNhanVien); // vì maNhanVien là string
            using (FormThemNhanVien frm = new FormThemNhanVien(maNV, true,tendangnhap))
            {
                frm.ShowDialog();
            }

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
           
            string query = @"
        SELECT 
            COUNT(DISTINCT ddh.MaDonHang) AS SoLuongHoaDon,
            SUM(ct.SoLuong) AS TongSoLuongSanPham,
            SUM(ct.ThanhTien) AS TongTien
        FROM DonDatHang ddh
        JOIN ChiTietDonHang ct ON ddh.MaDonHang = ct.MaDonHang
        WHERE ddh.NgayDat BETWEEN @TuNgay AND @DenNgay
    ";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int soHD = reader["SoLuongHoaDon"] != DBNull.Value ? Convert.ToInt32(reader["SoLuongHoaDon"]) : 0;
                    int soSP = reader["TongSoLuongSanPham"] != DBNull.Value ? Convert.ToInt32(reader["TongSoLuongSanPham"]) : 0;
                    decimal tongTien = reader["TongTien"] != DBNull.Value ? Convert.ToDecimal(reader["TongTien"]) : 0;

                    lbSoHoaDon.Text = $"Số hóa đơn: {soHD}";
                    lbSoSanPham.Text = $"Sản phẩm bán: {soSP}";
                    lbTongTien.Text = $"Tổng tiền: {tongTien:N0} VNĐ";
                }
            }
            Load3BieuDoThongKe();
        }
        private void Load3BieuDoThongKe()
        {
            chartThongKeTongTien.Series.Clear();
            chartThongKeSoLuongSP.Series.Clear();
            chartThongKeSoHoaDon.Series.Clear();

            chartThongKeTongTien.ChartAreas.Clear();
            chartThongKeSoLuongSP.ChartAreas.Clear();
            chartThongKeSoHoaDon.ChartAreas.Clear();

            chartThongKeTongTien.ChartAreas.Add("Area1");
            chartThongKeSoLuongSP.ChartAreas.Add("Area2");
            chartThongKeSoHoaDon.ChartAreas.Add("Area3");

            Series seriesTien = new Series("Tổng tiền") { ChartType = SeriesChartType.Column };
            Series seriesSL = new Series("Số lượng SP") { ChartType = SeriesChartType.Column };
            Series seriesHD = new Series("Số hóa đơn") { ChartType = SeriesChartType.Column };

            string query = @"
        SELECT 
            CONVERT(date, ddh.NgayDat) AS Ngay,
            SUM(ct.ThanhTien) AS TongTien,
            SUM(ct.SoLuong) AS TongSL,
            COUNT(DISTINCT ddh.MaDonHang) AS SoHoaDon
        FROM DonDatHang ddh
        JOIN ChiTietDonHang ct ON ddh.MaDonHang = ct.MaDonHang
        WHERE ddh.NgayDat BETWEEN @TuNgay AND @DenNgay
        GROUP BY CONVERT(date, ddh.NgayDat)
        ORDER BY Ngay
    ";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string ngay = Convert.ToDateTime(reader["Ngay"]).ToString("dd/MM");
                    decimal tongTien = Convert.ToDecimal(reader["TongTien"]);
                    int soLuong = Convert.ToInt32(reader["TongSL"]);
                    int soHoaDon = Convert.ToInt32(reader["SoHoaDon"]);

                    seriesTien.Points.AddXY(ngay, tongTien);
                    seriesSL.Points.AddXY(ngay, soLuong);
                    seriesHD.Points.AddXY(ngay, soHoaDon);
                }
            }

            chartThongKeTongTien.Series.Add(seriesTien);
            chartThongKeSoLuongSP.Series.Add(seriesSL);
            chartThongKeSoHoaDon.Series.Add(seriesHD);
        }


       

        private void btndoimatkhau_Click(object sender, EventArgs e)
        {
            FormDoiMatKhau frm = new FormDoiMatKhau(tendangnhap);
            frm.ShowDialog();
        }

       

     
    }
}
