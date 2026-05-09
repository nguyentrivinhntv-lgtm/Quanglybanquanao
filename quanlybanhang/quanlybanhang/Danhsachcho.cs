using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static quanlybanhang.Form1;

namespace quanlybanhang
{
    public partial class Danhsachcho : Form
    {
       
        private uc_banhang banHangControl;
        public Danhsachcho()
        {
            InitializeComponent();
            
            LoadDanhSachCho();
            this.Text = "GALAXYSHOP - Danh sách chờ";
            this.Icon = new Icon("logo_galaxyshop.ico"); // Đảm bảo file .ico có trong thư mục chạy
   

        }
        public Danhsachcho(uc_banhang banHang)
        {
            InitializeComponent();
            banHangControl = banHang ?? throw new ArgumentNullException(nameof(banHang));

            LoadDanhSachCho();
            dgvdanhsachcho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
        private void LoadDanhSachCho()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                string query = "SELECT * FROM DanhSachCho ORDER BY NgayLap DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvdanhsachcho.DataSource = dt;
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvdanhsachcho.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maCho = dgvdanhsachcho.CurrentRow.Cells["MaCho"].Value.ToString();

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa đơn hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Lấy danh sách sản phẩm và số lượng trong ChiTietDanhSachCho theo MaCho
                    string selectChiTiet = @"
    SELECT MaHang, MaKichThuoc, SoLuong
    FROM ChiTietDanhSachCho
    WHERE MaCho = @MaCho";

                    List<(int MaHang, int MaKichThuoc, int SoLuong)> dsSanPham = new List<(int, int, int)>();

                    using (SqlCommand cmd = new SqlCommand(selectChiTiet, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaCho", maCho);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int maHang = Convert.ToInt32(reader["MaHang"]);
                                int maKichThuoc = Convert.ToInt32(reader["MaKichThuoc"]);
                                int soLuong = Convert.ToInt32(reader["SoLuong"]);
                                dsSanPham.Add((maHang, maKichThuoc, soLuong));
                            }
                        }
                    }


                    // Cộng lại tồn kho
                    foreach (var sp in dsSanPham)
                    {
                        string updateKho = @"
        UPDATE MatHang_KichThuoc
        SET SoLuong = SoLuong + @SoLuong
        WHERE MaHang = @MaHang AND MaKichThuoc = @MaKichThuoc";

                        using (SqlCommand updateCmd = new SqlCommand(updateKho, conn, transaction))
                        {
                            updateCmd.Parameters.AddWithValue("@SoLuong", sp.SoLuong);
                            updateCmd.Parameters.AddWithValue("@MaHang", sp.MaHang);
                            updateCmd.Parameters.AddWithValue("@MaKichThuoc", sp.MaKichThuoc);
                            updateCmd.ExecuteNonQuery();
                        }
                    }


                    // Xóa chi tiết danh sách chờ
                    string deleteChiTiet = "DELETE FROM ChiTietDanhSachCho WHERE MaCho = @MaCho";
                    using (SqlCommand cmd = new SqlCommand(deleteChiTiet, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaCho", maCho);
                        cmd.ExecuteNonQuery();
                    }

                    // Xóa danh sách chờ
                    string deleteDSC = "DELETE FROM DanhSachCho WHERE MaCho = @MaCho";
                    using (SqlCommand cmd = new SqlCommand(deleteDSC, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaCho", maCho);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Xóa đơn hàng thành công và cập nhật tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachCho(); // Load lại dữ liệu
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi xóa đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnxoatatca_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa tất cả đơn hàng trong danh sách chờ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Lấy toàn bộ MaCho trong DanhSachCho
                    List<string> danhSachMaCho = new List<string>();

                    string selectMaCho = "SELECT MaCho FROM DanhSachCho";
                    using (SqlCommand cmd = new SqlCommand(selectMaCho, conn, transaction))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSachMaCho.Add(reader["MaCho"].ToString());
                        }
                    } // Đóng DataReader

                    // 2. Với từng MaCho, lấy chi tiết sản phẩm để cộng tồn kho
                    foreach (string maCho in danhSachMaCho)
                    {
                        string selectChiTiet = @"
    SELECT MaHang, MaKichThuoc, SoLuong
    FROM ChiTietDanhSachCho
    WHERE MaCho = @MaCho";

                        List<(int MaHang, int MaKichThuoc, int SoLuong)> dsSanPham = new List<(int, int, int)>();

                        using (SqlCommand cmd = new SqlCommand(selectChiTiet, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaCho", maCho);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int maHang = Convert.ToInt32(reader["MaHang"]);
                                    int maKichThuoc = Convert.ToInt32(reader["MaKichThuoc"]);
                                    int soLuong = Convert.ToInt32(reader["SoLuong"]);
                                    dsSanPham.Add((maHang, maKichThuoc, soLuong));
                                }
                            }
                        }


                        // Cộng tồn kho
                        foreach (var sp in dsSanPham)
                        {
                            string updateKho = @"
        UPDATE MatHang_KichThuoc
        SET SoLuong = SoLuong + @SoLuong
        WHERE MaHang = @MaHang AND MaKichThuoc = @MaKichThuoc";

                            using (SqlCommand updateCmd = new SqlCommand(updateKho, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@SoLuong", sp.SoLuong);
                                updateCmd.Parameters.AddWithValue("@MaHang", sp.MaHang);
                                updateCmd.Parameters.AddWithValue("@MaKichThuoc", sp.MaKichThuoc);
                                updateCmd.ExecuteNonQuery();
                            }
                        }

                    }

                    // 3. Xóa toàn bộ chi tiết danh sách chờ
                    string deleteChiTietAll = "DELETE FROM ChiTietDanhSachCho";
                    using (SqlCommand cmd = new SqlCommand(deleteChiTietAll, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Xóa toàn bộ danh sách chờ
                    string deleteDSCAll = "DELETE FROM DanhSachCho";
                    using (SqlCommand cmd = new SqlCommand(deleteDSCAll, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Đã xóa tất cả đơn hàng trong danh sách chờ và cập nhật tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload dữ liệu lên DataGridView
                    LoadDanhSachCho();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi xóa tất cả đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnthanhtoanlai_Click(object sender, EventArgs e)
        {
            if (dgvdanhsachcho.CurrentRow != null)
            {
                string maCho = dgvdanhsachcho.CurrentRow.Cells["MaCho"].Value.ToString();

                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();

                    // 1. Lấy thông tin đơn hàng
                    string queryThongTin = @"SELECT MaDonHang, MaKhachHang, TongTien ,TienGiam FROM DanhSachCho WHERE MaCho = @MaCho";
                    string queryKhachHang = @"SELECT TenKhachHang, SoDienThoai FROM KhachHang WHERE MaKhachHang = @MaKH";
                    string queryChiTiet = @"SELECT c.MaHang, m.TenHang, c.SoLuong, c.DonGia, c.ThanhTien, c.GiaNhapHang
                                    FROM ChiTietDanhSachCho c
                                    JOIN MatHang m ON c.MaHang = m.MaHang
                                    WHERE c.MaCho = @MaCho";

                    // 1. Lấy thông tin đơn hàng
                    string maDH = "", maKH = "";
                    decimal tongTien = 0;
                    decimal tiengiam = 0;
                    string tenKH = "", sdt = "";

                    using (SqlCommand cmd1 = new SqlCommand(queryThongTin, conn))
                    {
                        cmd1.Parameters.AddWithValue("@MaCho", maCho);
                        using (SqlDataReader reader = cmd1.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                maDH = reader["MaDonHang"].ToString();
                                maKH = reader["MaKhachHang"].ToString();
                                tongTien = Convert.ToDecimal(reader["TongTien"]);
                                tiengiam = reader["TienGiam"] != DBNull.Value ? Convert.ToDecimal(reader["TienGiam"]) : 0;
                            }
                        }
                    }

                    // 2. Lấy thông tin khách hàng
                    using (SqlCommand cmd2 = new SqlCommand(queryKhachHang, conn))
                    {
                        cmd2.Parameters.AddWithValue("@MaKH", maKH);
                        using (SqlDataReader reader = cmd2.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tenKH = reader["TenKhachHang"].ToString();
                                sdt = reader["SoDienThoai"].ToString();
                            }
                        }
                    }



                    DataTable dtChiTiet = new DataTable();
                    string queryChiTietGop = @"
                                        SELECT 
                        c.MaHang, 
                        m.TenHang, 
                        c.MaKichThuoc,
                        kt.TenKichThuoc,
                        SUM(c.SoLuong) AS SoLuong,
                        c.DonGia,
                        SUM(c.SoLuong * c.DonGia * (1 + ISNULL(c.VAT, 0) / 100.0)) AS ThanhTien,
                        ISNULL(c.VAT, 0) AS VAT,
                        c.GiaNhapHang
                    FROM ChiTietDanhSachCho c
                    JOIN MatHang m ON c.MaHang = m.MaHang
                    JOIN KichThuoc kt ON c.MaKichThuoc = kt.MaKichThuoc
                    WHERE c.MaCho = @MaCho
                    GROUP BY 
                        c.MaHang, 
                        m.TenHang, 
                        c.MaKichThuoc, 
                        kt.TenKichThuoc, 
                        c.DonGia, 
                        c.VAT,
                         c.GiaNhapHang";

                    SqlDataAdapter da = new SqlDataAdapter(queryChiTietGop, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MaCho", maCho);
                    da.Fill(dtChiTiet);


                    // 2. Load dữ liệu trở lại form bán hàng
                    banHangControl.LoadThongTinKhachHang(maKH, tenKH, sdt);
                    banHangControl.LoadHoaDon(maDH, tongTien, dtChiTiet,tiengiam);
                    // ⬅️ Load danh sách sản phẩm để khách chọn thêm
                    banHangControl.LoadDanhSachSanPhammoi();

                    // Bật chức năng thêm hàng
                    banHangControl.EnableThemHang(true);
                }

                // 3. Xóa hóa đơn khỏi danh sách chờ
                XoaDanhSachCho(maCho);

                // 4. Đóng form DanhSachCho
                this.Close();
            }
        }

        private void XoaDanhSachCho(string maCho)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Xóa chi tiết trước
                    string deleteChiTiet = "DELETE FROM ChiTietDanhSachCho WHERE MaCho = @MaCho";
                    using (SqlCommand cmd = new SqlCommand(deleteChiTiet, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaCho", maCho);
                        cmd.ExecuteNonQuery();
                    }

                    // Xóa danh sách chờ
                    string deleteDSC = "DELETE FROM DanhSachCho WHERE MaCho = @MaCho";
                    using (SqlCommand cmd = new SqlCommand(deleteDSC, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaCho", maCho);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi xóa danh sách chờ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    }
}
