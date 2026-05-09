using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static quanlybanhang.Form1;

namespace quanlybanhang
{
    public partial class uc_sampham : UserControl
    {
        public class SanPhamModel
        {
            public string MaMatHang { get; set; }
            public string TenMatHang { get; set; }
            public decimal DonGia { get; set; }
            public decimal VAT { get; set; }
            public byte[] HinhAnh { get; set; }

        }

        private string maNhanVienDangNhap;

        PrintDocument printDocument = new PrintDocument();

        private TextBox txtMaHang;


        public uc_sampham(string maNV)
        {
            InitializeComponent();

            // Tạo TextBox nhập mã hàng
            txtMaHang = new TextBox();
            txtMaHang.Name = "txtMaHang";
            txtMaHang.Width = 120;
            txtMaHang.Location = new Point(txtTimKiem.Left, txtTimKiem.Top + txtTimKiem.Height + 5); // đặt dưới ô tìm kiếm tên
            txtMaHang.TextChanged += txtMaHang_TextChanged;
            this.Controls.Add(txtMaHang);

            // Workaround for WinForms TextBox placeholder
            txtMaHang.ForeColor = Color.Gray;
            txtMaHang.Text = "Nhập mã hàng";
            txtMaHang.GotFocus += (s, e) => {
                if (txtMaHang.Text == "Nhập mã hàng")
                {
                    txtMaHang.Text = "";
                    txtMaHang.ForeColor = Color.Black;
                }
            };
            txtMaHang.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtMaHang.Text))
                {
                    txtMaHang.Text = "Nhập mã hàng";
                    txtMaHang.ForeColor = Color.Gray;
                }
            };

            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            LoadDanhSachSanPham();
            maNhanVienDangNhap = maNV;
            printDocument.PrintPage += new PrintPageEventHandler(PrintHoaDon);
            dgvchitietphieudalap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvphieudalap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKeSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();

            List<SanPhamModel> ketQua = new List<SanPhamModel>();
            try
            {
                ketQua = string.IsNullOrEmpty(keyword) ? LayDanhSachSanPham() : TimKiemSanPham(keyword);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message);
                return;
            }

            flowSanPham.Controls.Clear();
            foreach (SanPhamModel sp in ketQua)
            {
                uc_sanpham_item item = new uc_sanpham_item();
                item.SetData(sp);
                AddEventHandlers(item, sp);
                flowSanPham.Controls.Add(item);
            }
        }

        // 3. Thêm hàm xử lý sự kiện cho TextBox mã hàng
        private void txtMaHang_TextChanged(object sender, EventArgs e)
        {
            string maHang = txtMaHang.Text.Trim();
            if (string.IsNullOrEmpty(maHang))
            {
                LoadDanhSachSanPham();
                return;
            }

            // Tìm kiếm chính xác theo mã hàng
            var ketQua = TimKiemTheoMaHang(maHang);
            flowSanPham.Controls.Clear();
            foreach (SanPhamModel sp in ketQua)
            {
                uc_sanpham_item item = new uc_sanpham_item();
                item.SetData(sp);
                AddEventHandlers(item, sp);
                flowSanPham.Controls.Add(item);
            }
        }

        // 4. Thêm hàm tìm kiếm theo mã hàng
        private List<SanPhamModel> TimKiemTheoMaHang(string maHang)
        {
            var list = new List<SanPhamModel>();
            string query = "SELECT * FROM MatHang WHERE CAST(MaHang AS NVARCHAR) = @MaHang";
            try
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHang", maHang);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new SanPhamModel
                            {
                                MaMatHang = reader["MaHang"].ToString(),
                                TenMatHang = reader["TenHang"].ToString(),
                                DonGia = reader["DonGia"] != DBNull.Value ? Convert.ToDecimal(reader["DonGia"]) : 0,
                                HinhAnh = reader["HinhAnh"] != DBNull.Value ? (byte[])reader["HinhAnh"] : null,
                                VAT = reader["VAT"] != DBNull.Value ? Convert.ToDecimal(reader["VAT"]) : 0
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm theo mã hàng: " + ex.Message);
            }
            return list;
        }

        private void AddEventHandlers(uc_sanpham_item item, SanPhamModel sp)
        {
            item.btnXem.Click += (s, e) => XemSanPham(sp.MaMatHang);
            item.btnSua.Click += (s, e) => SuaSanPham(sp.MaMatHang);
            item.btnXoa.Click += (s, e) => XoaSanPham(sp.MaMatHang);
        }

        private void LoadDanhSachSanPham()
        {
            flowSanPham.Controls.Clear();
            List<SanPhamModel> danhSach = LayDanhSachSanPham();

            foreach (SanPhamModel sp in danhSach)
            {
                uc_sanpham_item item = new uc_sanpham_item();
                item.SetData(sp);
                item.btnXem.Click += (s, e) => XemSanPham(sp.MaMatHang);
                item.btnSua.Click += (s, e) => SuaSanPham(sp.MaMatHang);
                item.btnXoa.Click += (s, e) => XoaSanPham(sp.MaMatHang);
                flowSanPham.Controls.Add(item);
            }

            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
        }

        private List<SanPhamModel> LayDanhSachSanPham()
        {
            List<SanPhamModel> list = new List<SanPhamModel>();
            string query = "SELECT * FROM MatHang";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SanPhamModel
                    {
                        MaMatHang = reader["MaHang"].ToString(),
                        TenMatHang = reader["TenHang"].ToString(),
                       
                        DonGia = Convert.ToDecimal(reader["DonGia"]),

                        HinhAnh = reader["HinhAnh"] == DBNull.Value ? null : (byte[])reader["HinhAnh"],


                        VAT = Convert.ToDecimal(reader["VAT"])
                    });
                }
            }

            return list;
        }

        private void SuaSanPham(string maMH)
        {
            if (int.TryParse(maMH, out int maHang))
            {
                using (FromSuaSanPham form = new FromSuaSanPham(maHang))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadDanhSachSanPham();
                    }
                }
            }
            else
            {
                MessageBox.Show("Mã mặt hàng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void XemSanPham(string maMH)
        {
            if (int.TryParse(maMH, out int maHang))
            {
                using (froxemsanpham form = new froxemsanpham(maHang))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadDanhSachSanPham();
                    }
                }
            }
            else
            {
                MessageBox.Show("Mã mặt hàng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void XoaSanPham(string maMH)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();
                    try
                    {
                        // 1. Xóa dữ liệu liên quan trong bảng ChiTietPhieuNhap (nếu có)
                        string deleteChiTietPhieuNhap = "DELETE FROM ChiTietPhieuNhap WHERE MaHang = @MaMH";
                        using (SqlCommand cmdChiTietPN = new SqlCommand(deleteChiTietPhieuNhap, conn, tran))
                        {
                            cmdChiTietPN.Parameters.AddWithValue("@MaMH", maMH);
                            cmdChiTietPN.ExecuteNonQuery();
                        }

                        // 2. Xóa dữ liệu trong bảng MatHang_KichThuoc
                        string deleteChiTiet = "DELETE FROM MatHang_KichThuoc WHERE MaHang = @MaMH";
                        using (SqlCommand cmdChiTiet = new SqlCommand(deleteChiTiet, conn, tran))
                        {
                            cmdChiTiet.Parameters.AddWithValue("@MaMH", maMH);
                            cmdChiTiet.ExecuteNonQuery();
                        }

                        // 3. Xóa dữ liệu trong bảng MatHang
                        string deleteMH = "DELETE FROM MatHang WHERE MaHang = @MaMH";
                        using (SqlCommand cmd = new SqlCommand(deleteMH, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaMH", maMH);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                tran.Commit();
                                MessageBox.Show("Xóa sản phẩm thành công!");
                                LoadDanhSachSanPham();
                            }
                            else
                            {
                                tran.Rollback();
                                MessageBox.Show("Không tìm thấy sản phẩm cần xóa!");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }


        private List<SanPhamModel> TimKiemSanPham(string keyword)
        {
            var list = new List<SanPhamModel>();
            string query = @"SELECT * FROM MatHang 
                     WHERE CAST(MaHang AS NVARCHAR) LIKE @Keyword 
                        OR TenHang LIKE @Keyword 
                        OR DonViTinh LIKE @Keyword";

            try
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new SanPhamModel
                            {
                                MaMatHang = reader["MaHang"].ToString(),
                                TenMatHang = reader["TenHang"].ToString(),
                                DonGia = reader["DonGia"] != DBNull.Value ? Convert.ToDecimal(reader["DonGia"]) : 0,
                                HinhAnh = reader["HinhAnh"] != DBNull.Value ? (byte[])reader["HinhAnh"] : null,
                                VAT = reader["VAT"] != DBNull.Value ? Convert.ToDecimal(reader["VAT"]) : 0
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message);
            }

            return list;
        }


        private void btnthem_Click(object sender, EventArgs e)
        {
            using (formthemsanphan form = new formthemsanphan(maNhanVienDangNhap))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDanhSachSanPham(); // Cập nhật lại danh sách sau khi thêm
                }
            }
        }

        private void uc_sampham_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
         
            cboThongKeTheo.Items.AddRange(new string[] { "Ngày", "Tháng", "Quý", "Năm" });
            cboLoaiThongKe.Items.AddRange(new string[] { "Sản phẩm bán chạy", "Sản phẩm bán ế" });
            LoadPhieuDaLap();
            for (int i = 1; i <= 31; i++) cboNgay.Items.Add(i);
            for (int i = 1; i <= 12; i++) cboThang.Items.Add(i);
            for (int i = 1; i <= 4; i++) cboQuy.Items.Add(i);
            for (int i = 2022; i <= DateTime.Now.Year; i++) cboNam.Items.Add(i);

            cboThongKeTheo.SelectedIndexChanged += cboThongKeTheo_SelectedIndexChanged;
        }

        private void btnload_Click(object sender, EventArgs e)
        {
            LoadDanhSachSanPham();
        }

        private void btnthemnhacc_Click(object sender, EventArgs e)
        {
            if (GlobalUser.Role != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền xóa hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            fromnhacc frm = new fromnhacc();
            frm.ShowDialog();
   
        }
        private void LoadLoaiSanPham()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = "SELECT MaLoai, TenLoai FROM LoaiHang";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboLoai.DataSource = dt;
                cboLoai.DisplayMember = "TenLoai";
                cboLoai.ValueMember = "MaLoai";
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (cboLoai.SelectedValue != null)
            {
                int maLoai = Convert.ToInt32(cboLoai.SelectedValue);
                LoadSanPhamTheoLoai(maLoai);
            }
        }
        private void LoadSanPhamTheoLoai(int maLoai)
        {
            List<SanPhamModel> list = new List<SanPhamModel>();
            string query = "SELECT * FROM MatHang WHERE MaLoai = @MaLoai";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SanPhamModel
                    {
                        MaMatHang = reader["MaHang"].ToString(),
                        TenMatHang = reader["TenHang"].ToString(),
                        DonGia = Convert.ToDecimal(reader["DonGia"]),
                        VAT = Convert.ToDecimal(reader["VAT"]),
                        HinhAnh = reader["HinhAnh"] != DBNull.Value ? (byte[])reader["HinhAnh"] : null

                    });
                }
            }

            flowSanPham.Controls.Clear();
            foreach (SanPhamModel sp in list)
            {
                uc_sanpham_item item = new uc_sanpham_item();
                item.SetData(sp);
                item.btnXem.Click += (s, e2) => XemSanPham(sp.MaMatHang);
                item.btnSua.Click += (s, e2) => SuaSanPham(sp.MaMatHang);
                item.btnXoa.Click += (s, e2) => XoaSanPham(sp.MaMatHang);
                flowSanPham.Controls.Add(item);
            }
        }

        private void cboThongKeTheo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string theo = cboThongKeTheo.SelectedItem.ToString();

            cboNgay.Visible = (theo == "Ngày");
            cboThang.Visible = (theo == "Tháng" || theo == "Ngày");
            cboQuy.Visible = (theo == "Quý");
            cboNam.Visible = true;
        }

        private void btnThongKeSanPham_Click(object sender, EventArgs e)
        {
            if (cboThongKeTheo.SelectedItem == null || cboLoaiThongKe.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin thống kê.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string theo = cboThongKeTheo.SelectedItem.ToString();
            string loaiThongKe = cboLoaiThongKe.SelectedItem.ToString();

            // Kiểm tra bổ sung theo lựa chọn
            if (theo == "Ngày")
            {
                if (cboNgay.SelectedItem == null || cboThang.SelectedItem == null || cboNam.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Ngày, Tháng, Năm để thống kê theo ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (theo == "Tháng")
            {
                if (cboThang.SelectedItem == null || cboNam.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Tháng và Năm để thống kê theo tháng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (theo == "Quý")
            {
                if (cboQuy.SelectedItem == null || cboNam.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Quý và Năm để thống kê theo quý.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (theo == "Năm")
            {
                if (cboNam.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn Năm để thống kê theo năm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Lấy dữ liệu
            int ngay = cboNgay.SelectedItem != null ? Convert.ToInt32(cboNgay.SelectedItem) : 1;
            int thang = cboThang.SelectedItem != null ? Convert.ToInt32(cboThang.SelectedItem) : 1;
            int quy = cboQuy.SelectedItem != null ? Convert.ToInt32(cboQuy.SelectedItem) : 1;
            int nam = cboNam.SelectedItem != null ? Convert.ToInt32(cboNam.SelectedItem) : DateTime.Now.Year;

            string dieuKien = "";
            if (theo == "Ngày")
                dieuKien = "CAST(dd.NgayDat AS DATE) = @Ngay";
            else if (theo == "Tháng")
                dieuKien = "MONTH(dd.NgayDat) = @Thang AND YEAR(dd.NgayDat) = @Nam";
            else if (theo == "Quý")
                dieuKien = "DATEPART(QUARTER, dd.NgayDat) = @Quy AND YEAR(dd.NgayDat) = @Nam";
            else if (theo == "Năm")
                dieuKien = "YEAR(dd.NgayDat) = @Nam";

            string havingCondition = "";
            string orderBy = "ASC"; // mặc định

            if (loaiThongKe == "Sản phẩm bán ế")
            {
                havingCondition = " HAVING ISNULL(SUM(ct.SoLuong), 0) < 10";
                orderBy = "ASC";
            }

            else if (loaiThongKe == "Sản phẩm bán chạy")
            {
                havingCondition = " HAVING SUM(ct.SoLuong) >= 10";
                orderBy = "DESC";
            }

            string query = $@"
SELECT mh.MaHang, mh.TenHang, ISNULL(SUM(ct.SoLuong), 0) AS TongSoLuong
FROM MatHang mh
LEFT JOIN ChiTietDonHang ct ON mh.MaHang = ct.MaHang
LEFT JOIN DonDatHang dd ON dd.MaDonHang = ct.MaDonHang
{(string.IsNullOrEmpty(dieuKien) ? "" : $"WHERE {dieuKien}")}
GROUP BY mh.MaHang, mh.TenHang
{havingCondition}
ORDER BY TongSoLuong {orderBy}";


            try
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Gán tham số
                    if (theo == "Ngày") cmd.Parameters.AddWithValue("@Ngay", new DateTime(nam, thang, ngay));
                    if (theo == "Tháng") { cmd.Parameters.AddWithValue("@Thang", thang); cmd.Parameters.AddWithValue("@Nam", nam); }
                    if (theo == "Quý") { cmd.Parameters.AddWithValue("@Quy", quy); cmd.Parameters.AddWithValue("@Nam", nam); }
                    if (theo == "Năm") cmd.Parameters.AddWithValue("@Nam", nam);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvThongKeSanPham.DataSource = dt;

                    ThongKeNhapHang();
                    VeBieuDo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Gọi thêm thống kê nhập hàng

        private void ThongKeNhapHang()
        {
            string query = @"
    SELECT 
        mh.MaHang, 
        mh.TenHang,
        SUM(mk.SoLuong) AS TongSoLuongNhap,
        SUM(mk.SoLuong * mh.GiaNhapHang) AS TongTienNhap
    FROM MatHang_KichThuoc mk
    JOIN MatHang mh ON mk.MaHang = mh.MaHang
    GROUP BY mh.MaHang, mh.TenHang, mh.GiaNhapHang";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // KHÔNG gán lại dgvThongKeSanPham
                // dgvThongKeSanPham.DataSource = dt;

                // Hiển thị biểu đồ
                chartThongKe.Series.Clear();
                chartThongKe.Series.Add("Số lượng nhập");
                chartThongKe.Series["Số lượng nhập"].ChartType = SeriesChartType.Column;

                foreach (DataRow row in dt.Rows)
                {
                    string tenHang = row["TenHang"].ToString();
                    int soLuong = Convert.ToInt32(row["TongSoLuongNhap"]);
                    chartThongKe.Series["Số lượng nhập"].Points.AddXY(tenHang, soLuong);
                }
            }
        }


        private void VeBieuDo()
        {
            chartThongKe.Series.Clear();
            chartThongKe.Titles.Clear();
            chartThongKe.Titles.Add("Thống kê sản phẩm bán");

            Series series = new Series("Sản phẩm")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (DataGridViewRow row in dgvThongKeSanPham.Rows)
            {
                if (row.Cells["TenHang"].Value != null && row.Cells["TongSoLuong"].Value != null)
                {
                    string tenSP = row.Cells["TenHang"].Value.ToString();
                    int soLuong = Convert.ToInt32(row.Cells["TongSoLuong"].Value);
                    series.Points.AddXY(tenSP, soLuong);
                }
            }

            chartThongKe.Series.Add(series);
        }

        private void btnxuatexecl_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Excel Files|*.xlsx";
            saveFile.Title = "Lưu báo cáo thống kê";
            saveFile.FileName = "ThongKeSanPham.xlsx";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                ExportToExcel_ClosedXML(dgvThongKeSanPham, saveFile.FileName);
            }
        }
        private void ExportToExcel_ClosedXML(DataGridView dgv, string filePath)
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("ThongKe");

            // Tiêu đề cột
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                ws.Cell(1, i + 1).Style.Font.Bold = true;
                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            // Dữ liệu
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    ws.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[j].Value?.ToString();
                }
            }

            // Auto fit cột
            ws.Columns().AdjustToContents();

            // Lưu file
            try
            {
                wb.SaveAs(filePath);
                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
            }
        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel26_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadPhieuDaLap()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = @"SELECT 
                            p.MaPhieuNhap, 
                            p.NgayNhap, 
                            p.MaNCC, 
                            ncc.TenNCC, 
                            ncc.SoDienThoai, 
                            p.MaNhanVien, 
                          (nv.Ho + ' ' + nv.Ten) AS TenNV, 
                            p.TongTien, 
                            p.TrangThai 
                        FROM PhieuNhap p
                        JOIN NhaCungCap ncc ON p.MaNCC = ncc.MaNCC
                        JOIN NhanVien nv ON p.MaNhanVien = nv.MaNhanVien
                        ORDER BY p.NgayNhap DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvphieudalap.DataSource = dt;

                // Đặt tiêu đề tiếng Việt cho các cột hiển thị
                dgvphieudalap.Columns["MaPhieuNhap"].HeaderText = "Mã Phiếu Nhập";
                dgvphieudalap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                dgvphieudalap.Columns["TongTien"].HeaderText = "Tổng Tiền";
                dgvphieudalap.Columns["TrangThai"].HeaderText = "Trạng Thái";

                // Ẩn các cột không cần hiển thị
                dgvphieudalap.Columns["MaNCC"].Visible = false;
                dgvphieudalap.Columns["TenNCC"].Visible = false;
                dgvphieudalap.Columns["SoDienThoai"].Visible = false;
                dgvphieudalap.Columns["MaNhanVien"].Visible = false;
                dgvphieudalap.Columns["TenNV"].Visible = false;
            }
        }


        private void LoadChiTietPhieu(string maPhieuNhap)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = @"SELECT 
                            c.MaHang, 
                            m.TenHang, 
                            c.SoLuong, 
                            c.DonGiaNhap, 
                            (c.SoLuong * c.DonGiaNhap) AS ThanhTien
                         FROM ChiTietPhieuNhap c
                         JOIN MatHang m ON c.MaHang = m.MaHang
                         WHERE c.MaPhieuNhap = @MaPhieuNhap";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvchitietphieudalap.DataSource = dt;

                // Đặt tiêu đề cột tiếng Việt
                dgvchitietphieudalap.Columns["MaHang"].HeaderText = "Mã Hàng";
                dgvchitietphieudalap.Columns["TenHang"].HeaderText = "Tên Hàng";
                dgvchitietphieudalap.Columns["SoLuong"].HeaderText = "Số Lượng";
                dgvchitietphieudalap.Columns["DonGiaNhap"].HeaderText = "Đơn Giá Nhập";
                dgvchitietphieudalap.Columns["ThanhTien"].HeaderText = "Thành Tiền";

                // Format tiền tệ và căn lề (nếu cần)
                dgvchitietphieudalap.Columns["DonGiaNhap"].DefaultCellStyle.Format = "#,##0 VNĐ";
                dgvchitietphieudalap.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0 VNĐ";

                dgvchitietphieudalap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }


        private void dgvphieudalap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvphieudalap.Rows[e.RowIndex];

                lbmaphieunhap.Text = row.Cells["MaPhieuNhap"].Value.ToString();
                lbmancc.Text = row.Cells["MaNCC"].Value.ToString();
                lbtenncc.Text = row.Cells["TenNCC"].Value.ToString();
                lbsdt.Text = row.Cells["SoDienThoai"].Value.ToString();
                lbtennv.Text = row.Cells["TenNV"].Value.ToString();
                lbngaylap.Text = Convert.ToDateTime(row.Cells["NgayNhap"].Value).ToString("dd/MM/yyyy");
                lbtongtien.Text = string.Format("{0:#,##0}", row.Cells["TongTien"].Value);

                // Gọi hàm tải chi tiết phiếu nhập
                string maPhieuNhap = row.Cells["MaPhieuNhap"].Value.ToString();
                LoadChiTietPhieu(maPhieuNhap);
            }
        }

        private void btnxoahoadon_Click(object sender, EventArgs e)
        {
            string maPhieuNhap = lbmaphieunhap.Text.Trim();

            if (string.IsNullOrEmpty(maPhieuNhap))
            {
                MessageBox.Show("Chưa chọn phiếu để hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy phiếu này? Số lượng sẽ được trừ lại?",
                "Xác nhận hủy phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            List<(int MaHang, int MaKichThuoc, int SoLuong)> danhSachTru = new List<(int, int, int)>();


                            string truyVanChiTiet = @"
                        SELECT MaHang, MaKichThuoc, SoLuong 
                        FROM ChiTietPhieuNhap 
                        WHERE MaPhieuNhap = @MaPhieuNhap";

                            using (SqlCommand cmd = new SqlCommand(truyVanChiTiet, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        int maHang = Convert.ToInt32(reader["MaHang"]);
                                        int maKT = Convert.ToInt32(reader["MaKichThuoc"]);
                                        int sl = Convert.ToInt32(reader["SoLuong"]);
                                        danhSachTru.Add((maHang, maKT, sl));
                                    }
                                }
                            }

                            foreach (var item in danhSachTru)
                            {
                                string updateSL = @"
                            UPDATE MatHang_KichThuoc 
                            SET SoLuong = SoLuong - @SL 
                            WHERE MaHang = @MaHang AND MaKichThuoc = @MaKT";

                                using (SqlCommand cmdTru = new SqlCommand(updateSL, conn, tran))
                                {
                                    cmdTru.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmdTru.Parameters.AddWithValue("@MaHang", item.MaHang);
                                    cmdTru.Parameters.AddWithValue("@MaKT", item.MaKichThuoc);
                                    cmdTru.ExecuteNonQuery();
                                }
                            }

                            string capNhatTrangThai = @"
                        UPDATE PhieuNhap 
                        SET TrangThai = N'Đã hủy' 
                        WHERE MaPhieuNhap = @MaPhieuNhap";

                            using (SqlCommand cmdHuy = new SqlCommand(capNhatTrangThai, conn, tran))
                            {
                                cmdHuy.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                                cmdHuy.ExecuteNonQuery();
                            }

                            tran.Commit();

                            MessageBox.Show("Đã hủy phiếu nhập và cập nhật tồn kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadPhieuDaLap();
                            dgvchitietphieudalap.DataSource = null;
                            ClearForm();
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            MessageBox.Show("Lỗi khi hủy phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void ClearForm()
        {
            lbmaphieunhap.Text = "";
            lbmancc.Text = "";
            lbtenncc.Text = "";
            lbsdt.Text = "";
            lbtennv.Text = "";
            lbngaylap.Text = "";
            lbtongtien.Text = "";
        }

        private void btninhoadon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbmaphieunhap.Text))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            printDocument.PrintPage += PrintHoaDon; // Gắn sự kiện in
            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 800,
                Height = 600
            };
            previewDialog.ShowDialog();
            printDocument.PrintPage -= PrintHoaDon; // Tránh in lặp khi in nhiều lần
        }
        private void PrintHoaDon(object sender, PrintPageEventArgs e)
        {
            float x = 50, y = 30;
            Font fontRegular = new Font("Arial", 11);
            Font fontBold = new Font("Arial", 11, FontStyle.Bold);
            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            float lineHeight = fontRegular.GetHeight(e.Graphics) + 6;

            // TÊN CỬA HÀNG (hoặc LOGO)
            e.Graphics.DrawString("GALAXYSHOP - PHIẾU NHẬP HÀNG", fontTitle, Brushes.Black, x, y);
            y += lineHeight + 10;

            // THÔNG TIN PHIẾU
            e.Graphics.DrawString($"Mã phiếu nhập: {lbmaphieunhap.Text}", fontRegular, Brushes.Black, x, y); y += lineHeight;
            e.Graphics.DrawString($"Ngày nhập: {lbngaylap.Text}", fontRegular, Brushes.Black, x, y); y += lineHeight;
            e.Graphics.DrawString($"Nhà cung cấp: {lbtenncc.Text}", fontRegular, Brushes.Black, x, y); y += lineHeight;
            e.Graphics.DrawString($"SĐT NCC: {lbsdt.Text}", fontRegular, Brushes.Black, x, y); y += lineHeight;
            e.Graphics.DrawString($"Nhân viên nhập: {lbtennv.Text}", fontRegular, Brushes.Black, x, y); y += lineHeight;
            y += 10;

            // TIÊU ĐỀ BẢNG
            e.Graphics.FillRectangle(Brushes.LightGray, x, y, 500, lineHeight);
            e.Graphics.DrawRectangle(Pens.Black, x, y, 500, lineHeight);
            e.Graphics.DrawString("Sản phẩm", fontBold, Brushes.Black, x + 5, y);
            e.Graphics.DrawString("SL", fontBold, Brushes.Black, x + 200, y);
            e.Graphics.DrawString("Đơn giá", fontBold, Brushes.Black, x + 260, y);
            e.Graphics.DrawString("Thành tiền", fontBold, Brushes.Black, x + 360, y);
            y += lineHeight;

            // NỘI DUNG SẢN PHẨM
            foreach (DataGridViewRow row in dgvchitietphieudalap.Rows)
            {
                if (row.IsNewRow) continue;

                string tenSP = row.Cells["TenHang"].Value?.ToString();
                string soLuong = row.Cells["SoLuong"].Value?.ToString();
                string donGia = string.Format("{0:#,##0}", row.Cells["DonGiaNhap"].Value);
                string thanhTien = string.Format("{0:#,##0}", row.Cells["ThanhTien"].Value);

                // Vẽ dòng
                e.Graphics.DrawRectangle(Pens.Black, x, y, 500, lineHeight);
                e.Graphics.DrawString(tenSP, fontRegular, Brushes.Black, x + 5, y);
                e.Graphics.DrawString(soLuong, fontRegular, Brushes.Black, x + 200, y);
                e.Graphics.DrawString(donGia, fontRegular, Brushes.Black, x + 260, y);
                e.Graphics.DrawString(thanhTien, fontRegular, Brushes.Black, x + 360, y);
                y += lineHeight;
            }

            // Tổng tiền
            y += 10;
            e.Graphics.DrawString("Tổng tiền:", fontBold, Brushes.Black, x + 260, y);
            e.Graphics.DrawString($"{lbtongtien.Text} VNĐ", fontBold, Brushes.Black, x + 360, y);

            // Footer
            y += lineHeight + 20;
            e.Graphics.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontRegular, Brushes.Black, x, y);
            y += lineHeight;
            e.Graphics.DrawString("Cảm ơn quý khách!", new Font("Arial", 11, FontStyle.Italic), Brushes.Black, x, y);
        }

        private void btnspmoi_Click(object sender, EventArgs e)
        {
            using (themsanphammoi form = new themsanphammoi())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDanhSachSanPham(); // Cập nhật lại danh sách sau khi thêm
                }
            }
        }
    }
}
