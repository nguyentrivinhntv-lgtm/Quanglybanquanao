using ClosedXML.Excel;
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
using static quanlybanhang.uc_nhanvien_item;

namespace quanlybanhang
{
    public partial class uc_nhanvien : UserControl
    {
      
        private string tenDangNhap;
        public uc_nhanvien(string tendn)
        {
            InitializeComponent();
            LoadDanhSachNhanVien();
            tenDangNhap=tendn;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public class NhanVienModel
        {
            public string MaNhanVien { get; set; }
            public string HoTen { get; set; }
            public DateTime NgaySinh { get; set; }
            public string GioiTinh { get; set; }
            public string SoDienThoai { get; set; }
            public string CCCD { get; set; }
            public string ChucVu { get; set; }
            public byte[] AnhNhanVien { get; set; } // 👈 Đổi sang byte[]
            public decimal Luong { get; set; }
        }

        private void LoadDanhSachNhanVien()
        {
            flowNhanVien.Controls.Clear();
            List<NhanVienModel> danhSach = LayDanhSachNhanVien("Tất cả", "Tất cả");

            foreach (NhanVienModel nv in danhSach)
            {
                uc_nhanvien_item item = new uc_nhanvien_item();
                item.SetData(nv);
                item.btnSua.Click += (s, e) => SuaNhanVien(nv.MaNhanVien);
                item.btnXoa.Click += (s, e) => XoaNhanVien(nv.MaNhanVien);
                item.btnReset.Click += (s, e) => ResetPassword(nv.MaNhanVien);
      
                flowNhanVien.Controls.Add(item);
            }

            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

        }
    
        private List<NhanVienModel> LayDanhSachNhanVien(string gioiTinh, string chucVu)
        {
            List<NhanVienModel> list = new List<NhanVienModel>();
            string query = "SELECT MaNhanVien, Ho, Ten, NgaySinh, GioiTinh, SoDienThoai, CCCD, ChucVu, HinhAnh, Luong FROM NhanVien WHERE 1=1";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (gioiTinh != "Tất cả")
                {
                    query += " AND GioiTinh = @GioiTinh";
                    cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                }

                if (chucVu != "Tất cả")
                {
                    query += " AND ChucVu = @ChucVu";
                    cmd.Parameters.AddWithValue("@ChucVu", chucVu);
                }

                cmd.CommandText = query;

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new NhanVienModel
                    {
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        HoTen = reader["Ho"].ToString() + " " + reader["Ten"].ToString(),
                        NgaySinh = Convert.ToDateTime(reader["NgaySinh"]),
                        GioiTinh = reader["GioiTinh"].ToString(),
                        SoDienThoai = reader["SoDienThoai"].ToString(),
                        CCCD = reader["CCCD"].ToString(),
                        ChucVu = reader["ChucVu"].ToString(),
                        AnhNhanVien = reader["HinhAnh"] == DBNull.Value ? null : (byte[])reader["HinhAnh"],
                        Luong = Convert.ToDecimal(reader["Luong"])
                    });
                }

            }

            return list;
        }



        private void SuaNhanVien(string maNV)
        {
            using (FormSuaNhanVien form = new FormSuaNhanVien(maNV)) // Truyền mã nhân viên
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDanhSachNhanVien(); // Cập nhật lại danh sách sau khi sửa
                }
            }
        }

        private void XoaNhanVien(string maNV)
        {
            if (maNV == "1")
            {
                MessageBox.Show("Không thể xóa nhân viên quản trị hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Thoát khỏi hàm, không thực hiện xóa
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    try
                    {
                        conn.Open();

                        // Xóa tài khoản trước nếu có
                        string deleteTaiKhoan = "DELETE FROM TaiKhoan WHERE MaNhanVien = @MaNV";
                        SqlCommand cmdTK = new SqlCommand(deleteTaiKhoan, conn);
                        cmdTK.Parameters.AddWithValue("@MaNV", maNV);
                        cmdTK.ExecuteNonQuery();

                        // Xóa nhân viên
                        string deleteNV = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNV";
                        SqlCommand cmdNV = new SqlCommand(deleteNV, conn);
                        cmdNV.Parameters.AddWithValue("@MaNV", maNV);
                        int rowsAffected = cmdNV.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa nhân viên thành công!");
                            LoadDanhSachNhanVien(); // Cập nhật lại danh sách
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên cần xóa!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }

        }

        private void ResetPassword(string maNV)
        {
            if (maNV == "1")
            {
                MessageBox.Show("Không thể đổi mật khẩu viên quản trị hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Thoát khỏi hàm, không thực hiện xóa
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn đặt lại mật khẩu mặc định là '1111'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    try
                    {
                        conn.Open();

                        // Băm mật khẩu mặc định trước khi lưu
                        string defaultPassword = "1111";
                        string hashedPassword = SecurityHelper.HashPassword(defaultPassword);

                        string query = "UPDATE TaiKhoan SET MatKhau = @MatKhau WHERE MaNhanVien = @MaNV";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MatKhau", hashedPassword); // Sử dụng mật khẩu đã băm
                        cmd.Parameters.AddWithValue("@MaNV", maNV);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để đặt lại mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đặt lại mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
       

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            using (FormThemNhanVien form = new FormThemNhanVien(0, false,tenDangNhap))

            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDanhSachNhanVien(); // Load lại danh sách sau khi thêm
                }
            }
        }

        private void uc_nhanvien_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.AddRange(new string[] { "Tất cả", "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;

            cboChucVu.Items.AddRange(new string[] { "Tất cả", "Bán thời gian", "Chính thức", "Quản lý" });
            cboChucVu.SelectedIndex = 0;
            cboThongKeTheo.Items.Clear();
            cboThongKeTheo.Items.Add("Tháng");
            cboThongKeTheo.Items.Add("Quý");
            cboThongKeTheo.Items.Add("Năm");
            cboThongKeTheo.SelectedIndex = 0; // Mặc định chọn "Tháng"
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i.ToString());
            }
            cboThang.SelectedIndex = 0;
            cboQuy.Items.Clear();
            for (int i = 1; i <= 4; i++)
            {
                cboQuy.Items.Add(i.ToString());
            }
            cboQuy.SelectedIndex = 0;
            cboNam.Items.Clear();
            int namHienTai = DateTime.Now.Year;
            for (int i = 2020; i <= namHienTai; i++)
            {
                cboNam.Items.Add(i.ToString());
            }
            cboNam.SelectedItem = namHienTai.ToString(); // Mặc định chọn năm hiện tại


        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            string gioiTinh = cboGioiTinh.SelectedItem.ToString();
            string chucVu = cboChucVu.SelectedItem.ToString();

            List<NhanVienModel> danhSach = LayDanhSachNhanVien(gioiTinh, chucVu);

            flowNhanVien.Controls.Clear();
            foreach (NhanVienModel nv in danhSach)
            {
                uc_nhanvien_item item = new uc_nhanvien_item();
                item.SetData(nv);
                flowNhanVien.Controls.Add(item);
            }
        }
        private List<NhanVienModel> TimKiemNhanVien(string keyword)
        {
            List<NhanVienModel> list = new List<NhanVienModel>();
            string query = @"SELECT MaNhanVien, Ho, Ten, NgaySinh, GioiTinh, SoDienThoai, CCCD, ChucVu, HinhAnh, Luong 
                     FROM NhanVien 
                     WHERE Ho + ' ' + Ten LIKE @Keyword 
                        OR SoDienThoai LIKE @Keyword 
                        OR CCCD LIKE @Keyword 
                        OR ChucVu LIKE @Keyword";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new NhanVienModel
                    {
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        HoTen = reader["Ho"].ToString() + " " + reader["Ten"].ToString(),
                        NgaySinh = Convert.ToDateTime(reader["NgaySinh"]),
                        GioiTinh = reader["GioiTinh"].ToString(),
                        SoDienThoai = reader["SoDienThoai"].ToString(),
                        CCCD = reader["CCCD"].ToString(),
                        ChucVu = reader["ChucVu"].ToString(),
                        AnhNhanVien = reader["HinhAnh"] == DBNull.Value ? null : (byte[])reader["HinhAnh"],
                        Luong = Convert.ToDecimal(reader["Luong"])
                    });
                }

            }

            return list;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            List<NhanVienModel> danhSach;

            if (string.IsNullOrEmpty(keyword))
            {
                danhSach = LayDanhSachNhanVien("Tất cả", "Tất cả");
            }
            else
            {
                danhSach = TimKiemNhanVien(keyword);
            }

            flowNhanVien.Controls.Clear();
            foreach (NhanVienModel nv in danhSach)
            {
                uc_nhanvien_item item = new uc_nhanvien_item();
                item.SetData(nv);
                item.btnSua.Click += (s, ev) => SuaNhanVien(nv.MaNhanVien);
                item.btnXoa.Click += (s, ev) => XoaNhanVien(nv.MaNhanVien);
                item.btnReset.Click += (s, ev) => ResetPassword(nv.MaNhanVien);

                flowNhanVien.Controls.Add(item);
            }
        }

        private void cboThongKeTheo_SelectedIndexChanged(object sender, EventArgs e)
        {

            string loai = cboThongKeTheo.SelectedItem.ToString();

            cboThang.Visible = loai == "Tháng";
            cboQuy.Visible = loai == "Quý";
        }
        private void ThongKeNhanVien()
        {
            string loai = cboThongKeTheo.Text; // "Tháng", "Quý", "Năm"
            if (cboNam.SelectedItem == null) return;
            int nam = Convert.ToInt32(cboNam.SelectedItem);
            int thangOrQuy = 0;

            if (loai == "Tháng" && cboThang.SelectedItem != null)
                thangOrQuy = Convert.ToInt32(cboThang.SelectedItem);
            else if (loai == "Quý" && cboQuy.SelectedItem != null)
                thangOrQuy = Convert.ToInt32(cboQuy.SelectedItem);

            string query = @"SELECT nv.MaNhanVien, nv.Ho + ' ' + nv.Ten AS HoTen,
                            COUNT(ddh.MaDonHang) AS SoLuongHoaDon,
                            SUM(ddh.TongTien) AS TongTien
                     FROM DonDatHang ddh
                     JOIN NhanVien nv ON ddh.MaNhanVien = nv.MaNhanVien
                     WHERE YEAR(ddh.NgayDat) = @Nam ";

            if (loai == "Tháng")
                query += "AND MONTH(ddh.NgayDat) = @GiaTri ";
            else if (loai == "Quý")
                query += "AND DATEPART(QUARTER, ddh.NgayDat) = @GiaTri ";

            query += "GROUP BY nv.MaNhanVien, nv.Ho, nv.Ten";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nam", nam);
                    if (loai != "Năm") cmd.Parameters.AddWithValue("@GiaTri", thangOrQuy);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            // Kiểm tra nếu không có dữ liệu
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu trong thời gian này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvNhanVien.DataSource = null;

                chartTongTien.Series[0].Points.Clear();
                chartSoHoaDon.Series[0].Points.Clear();
                return;
            }

            // Sắp xếp và lấy top 10
            var sorted = dt.AsEnumerable()
                .OrderByDescending(row => Convert.ToDecimal(row["TongTien"]))
                .ThenByDescending(row => Convert.ToInt32(row["SoLuongHoaDon"]));

            DataTable top10 = sorted.Take(10).CopyToDataTable();

            // Gán vào dgv
            dgvNhanVien.DataSource = top10;

            // Chart Tổng tiền
            chartTongTien.Series[0].Points.Clear();
            chartTongTien.Series[0].LegendText = "Tổng tiền";
            foreach (DataRow row in top10.Rows)
            {
                chartTongTien.Series[0].Points.AddXY(row["HoTen"].ToString(), row["TongTien"]);
            }

            // Chart Số hóa đơn
            chartSoHoaDon.Series[0].Points.Clear();
            chartSoHoaDon.Series[0].LegendText = "Số hóa đơn";
            foreach (DataRow row in top10.Rows)
            {
                chartSoHoaDon.Series[0].Points.AddXY(row["HoTen"].ToString(), row["SoLuongHoaDon"]);
            }
        }


        private void btnthongke_Click(object sender, EventArgs e)
        {
            ThongKeNhanVien();
        }

        private void btnxuat_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.Title = "Lưu file Excel";
                saveFileDialog.FileName = "ThongKeNhanVien.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("ThongKeNhanVien");

                        // Ghi header
                        for (int i = 0; i < dgvNhanVien.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = dgvNhanVien.Columns[i].HeaderText;
                            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                        }

                        // Ghi dữ liệu
                        for (int i = 0; i < dgvNhanVien.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvNhanVien.Columns.Count; j++)
                            {
                                worksheet.Cell(i + 2, j + 1).Value = dgvNhanVien.Rows[i].Cells[j].Value?.ToString() ?? "";
                            }
                        }

                        // Tự động chỉnh kích thước cột
                        worksheet.Columns().AdjustToContents();

                        // Lưu file
                        workbook.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}

