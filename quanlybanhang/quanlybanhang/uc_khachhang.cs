using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static quanlybanhang.Form1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace quanlybanhang
{
    
    public partial class uc_khachhang : UserControl
    {
        
        private string quyen;
        public uc_khachhang( string quyendn)
        {
            InitializeComponent();
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKeKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.quyen = quyendn; // Lưu quyền đăng nhập
        }

        private void uc_khachhang_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
            lb_NgayTao.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            LoadComboBox();
            LoadComboBoxtrangthai();
            txtPhanTramGiam.ReadOnly = quyen != "admin";
            txtPhanTramGiam.Text = "5"; // Mặc định phần trăm giảm là 5%
        }

      
        private void LoadKhachHang()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                string sql = "SELECT * FROM KhachHang";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKhachHang.DataSource = dt;
            }
        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();

                // 1. Thêm khách hàng
                string sql = "INSERT INTO KhachHang (TenKhachHang, SoDienThoai, DiaChi, NgayTao) " +
                             "VALUES (@TenKhachHang, @SDT, @DiaChi, GETDATE()); " +
                             "SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenKhachHang", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSoDienThoai.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                int newMaKH = Convert.ToInt32(cmd.ExecuteScalar()); // Lấy mã khách hàng vừa thêm

                // 2. Nếu có nhập khuyến mãi, thì thêm Sale
                if (!string.IsNullOrEmpty(txtPhanTramGiam.Text))
                {
                    int phanTram;
                    if (!int.TryParse(txtPhanTramGiam.Text, out phanTram) || phanTram < 0 || phanTram > 100)
                    {
                        MessageBox.Show("Phần trăm giảm không hợp lệ!");
                        return;
                    }

                    bool trangThai = cbTrangThai.Text == "Áp dụng" ? true : false;

                    string sqlSale = "INSERT INTO Sale (MaKhachHang, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai) " +
                                     "VALUES (@MaKH, @PhanTramGiam, @NgayBatDau, @NgayKetThuc, @TrangThai)";
                    SqlCommand cmdSale = new SqlCommand(sqlSale, conn);
                    cmdSale.Parameters.AddWithValue("@MaKH", newMaKH);
                    cmdSale.Parameters.AddWithValue("@PhanTramGiam", phanTram);
                    cmdSale.Parameters.AddWithValue("@NgayBatDau", dtpNgayBatDau.Value);
                    cmdSale.Parameters.AddWithValue("@NgayKetThuc", dtpNgayKetThuc.Value);
                    cmdSale.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmdSale.ExecuteNonQuery();
                }

                // Reset input
                txtHoTen.Text = "";
                txtSoDienThoai.Text = "";
                txtDiaChi.Text = "";
                txtPhanTramGiam.Text = "5";
                cbTrangThai.SelectedIndex = -1;
                lb_NgayTao.Text = "";
                MessageBox.Show("Thêm khách hàng (và khuyến mãi nếu có) thành công!");
                LoadKhachHang();
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                int maKH = Convert.ToInt32(row.Cells["MaKhachHang"].Value);

                // Hiển thị thông tin khách hàng
                txtHoTen.Text = row.Cells["TenKhachHang"].Value.ToString();
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();

                // Hiển thị ngày tạo nếu có cột NgayTao
                if (row.Cells["NgayTao"] != null && row.Cells["NgayTao"].Value != DBNull.Value)
                {
                    DateTime ngayTao = Convert.ToDateTime(row.Cells["NgayTao"].Value);
                    lb_NgayTao.Text = ngayTao.ToString("dd/MM/yyyy");
                }

                // Truy vấn khuyến mãi trong bảng Sale
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    string sqlSale = "SELECT TOP 1 PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai FROM Sale WHERE MaKhachHang = @MaKH";
                    SqlCommand cmdSale = new SqlCommand(sqlSale, conn);
                    cmdSale.Parameters.AddWithValue("@MaKH", maKH);
                    SqlDataReader reader = cmdSale.ExecuteReader();

                    if (reader.Read())
                    {
                        txtPhanTramGiam.Text = reader["PhanTramGiam"].ToString();
                        dtpNgayBatDau.Value = Convert.ToDateTime(reader["NgayBatDau"]);
                        dtpNgayKetThuc.Value = Convert.ToDateTime(reader["NgayKetThuc"]);
                        bool trangThai = Convert.ToBoolean(reader["TrangThai"]);
                        cbTrangThai.Text = trangThai ? "Áp dụng" : "Không áp dụng";

                    }
                    else
                    {
                        // Nếu không có Sale, reset các trường
                        txtPhanTramGiam.Text = "";
                        dtpNgayBatDau.Value = DateTime.Now;
                        dtpNgayKetThuc.Value = DateTime.Now;
                        cbTrangThai.SelectedIndex = -1;
                    }
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow != null)
            {
                int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["MaKhachHang"].Value);
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();

                    // 1. Cập nhật thông tin khách hàng
                    string sql = "UPDATE KhachHang SET TenKhachHang = @TenKhachHang, SoDienThoai = @SDT, DiaChi = @DiaChi WHERE MaKhachHang = @MaKH";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TenKhachHang", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@SDT", txtSoDienThoai.Text);
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.ExecuteNonQuery();

                    // 2. Cập nhật hoặc thêm khuyến mãi
                    // 2. Cập nhật hoặc thêm khuyến mãi
                    if (!string.IsNullOrEmpty(txtPhanTramGiam.Text))
                    {
                        int phanTram;
                        if (!int.TryParse(txtPhanTramGiam.Text, out phanTram) || phanTram < 0 || phanTram > 100)
                        {
                            MessageBox.Show("Phần trăm giảm không hợp lệ!");
                            return;
                        }

                        // Chuyển đổi cbTrangThai.Text sang kiểu bool
                        bool trangThai = cbTrangThai.Text == "Áp dụng";

                        string checkSql = "SELECT COUNT(*) FROM Sale WHERE MaKhachHang = @MaKH";
                        SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                        checkCmd.Parameters.AddWithValue("@MaKH", maKH);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            // Đã có, cập nhật
                            string updateSale = "UPDATE Sale SET PhanTramGiam = @PhanTramGiam, NgayBatDau = @NgayBatDau, NgayKetThuc = @NgayKetThuc, TrangThai = @TrangThai WHERE MaKhachHang = @MaKH";
                            SqlCommand cmdSale = new SqlCommand(updateSale, conn);
                            cmdSale.Parameters.AddWithValue("@PhanTramGiam", phanTram);
                            cmdSale.Parameters.AddWithValue("@NgayBatDau", dtpNgayBatDau.Value);
                            cmdSale.Parameters.AddWithValue("@NgayKetThuc", dtpNgayKetThuc.Value);
                            cmdSale.Parameters.AddWithValue("@TrangThai", trangThai); // sửa tại đây
                            cmdSale.Parameters.AddWithValue("@MaKH", maKH);
                            cmdSale.ExecuteNonQuery();
                        }
                        else
                        {
                            // Chưa có, thêm mới
                            string insertSale = "INSERT INTO Sale (MaKhachHang, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai) VALUES (@MaKH, @PhanTramGiam, @NgayBatDau, @NgayKetThuc, @TrangThai)";
                            SqlCommand cmdSale = new SqlCommand(insertSale, conn);
                            cmdSale.Parameters.AddWithValue("@MaKH", maKH);
                            cmdSale.Parameters.AddWithValue("@PhanTramGiam", phanTram);
                            cmdSale.Parameters.AddWithValue("@NgayBatDau", dtpNgayBatDau.Value);
                            cmdSale.Parameters.AddWithValue("@NgayKetThuc", dtpNgayKetThuc.Value);
                            cmdSale.Parameters.AddWithValue("@TrangThai", trangThai); // sửa tại đây
                            cmdSale.ExecuteNonQuery();
                        }
                    }


                    // Reset form
                    txtHoTen.Text = "";
                    txtSoDienThoai.Text = "";
                    txtDiaChi.Text = "";
                    txtPhanTramGiam.Text = "";
                    cbTrangThai.SelectedIndex = -1;
                    lb_NgayTao.Text = "";
                    MessageBox.Show("Cập nhật khách hàng (và khuyến mãi nếu có) thành công!");
                    LoadKhachHang();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow != null)
            {
                int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["MaKhachHang"].Value);
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(session.connectionString))
                    {
                        conn.Open();

                        // 1. Xóa khuyến mãi nếu có
                        string deleteSale = "DELETE FROM Sale WHERE MaKhachHang = @MaKH";
                        SqlCommand cmdSale = new SqlCommand(deleteSale, conn);
                        cmdSale.Parameters.AddWithValue("@MaKH", maKH);
                        cmdSale.ExecuteNonQuery();

                        // 2. Xóa khách hàng
                        string sql = "DELETE FROM KhachHang WHERE MaKhachHang = @MaKH";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        cmd.ExecuteNonQuery();

                        txtHoTen.Text = "";
                        txtSoDienThoai.Text = "";
                        txtDiaChi.Text = "";
                        txtPhanTramGiam.Text = "";
                        cbTrangThai.SelectedIndex = -1;
                        lb_NgayTao.Text = "";

                        MessageBox.Show("Xóa khách hàng (và khuyến mãi nếu có) thành công!");
                        LoadKhachHang();
                    }
                }
            }
        }
        private void LoadComboBox()
        {
            cboThongKeTheo.Items.AddRange(new string[] { "Ngày", "Tháng", "Năm" });
            cboThongKeTheo.SelectedIndex = 0;

            for (int i = 1; i <= 31; i++) cboNgay.Items.Add(i);
            for (int i = 1; i <= 12; i++) cboThang.Items.Add(i);
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 5; i <= currentYear; i++) cboNam.Items.Add(i);

            cboNgay.SelectedIndex = DateTime.Now.Day - 1;
            cboThang.SelectedIndex = DateTime.Now.Month - 1;
            cboNam.SelectedItem = currentYear;
        }
        private void btnThongKeKH_Click(object sender, EventArgs e)
        {
            if (cboThongKeTheo.SelectedItem == null || cboNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ kiểu thống kê và năm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kieu = cboThongKeTheo.SelectedItem.ToString();
            int nam = Convert.ToInt32(cboNam.SelectedItem);
            DateTime tuNgay, denNgay;

            if (kieu == "Ngày")
            {
                if (cboThang.SelectedItem == null || cboNgay.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn ngày và tháng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int thang = Convert.ToInt32(cboThang.SelectedItem);
                int ngay = Convert.ToInt32(cboNgay.SelectedItem);

                try
                {
                    tuNgay = new DateTime(nam, thang, ngay);
                }
                catch
                {
                    MessageBox.Show("Ngày không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                denNgay = tuNgay.AddDays(1).AddSeconds(-1);
            }
            else if (kieu == "Tháng")
            {
                if (cboThang.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn tháng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int thang = Convert.ToInt32(cboThang.SelectedItem);
                tuNgay = new DateTime(nam, thang, 1);
                denNgay = tuNgay.AddMonths(1).AddSeconds(-1);
            }
            else // Năm
            {
                tuNgay = new DateTime(nam, 1, 1);
                denNgay = tuNgay.AddYears(1).AddSeconds(-1);
            }

            string sql = @"
 SELECT 
     kh.MaKhachHang,
     kh.TenKhachHang,
     COUNT(DISTINCT ddh.MaDonHang) AS SoLuongDon,
     ISNULL(SUM(ct.ThanhTien), 0) AS TongTien
 FROM DonDatHang ddh
 JOIN KhachHang kh ON ddh.MaKhachHang = kh.MaKhachHang
 JOIN ChiTietDonHang ct ON ddh.MaDonHang = ct.MaDonHang
 WHERE ddh.NgayDat BETWEEN @TuNgay AND @DenNgay
 GROUP BY kh.MaKhachHang, kh.TenKhachHang";

            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê khách hàng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu trong khoảng thời gian này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvThongKeKH.DataSource = null;
                chartThongKeKH.Series.Clear();
                return;
            }

            dgvThongKeKH.DataSource = dt;

            chartThongKeKH.Series.Clear();
            chartThongKeKH.Titles.Clear();
            chartThongKeKH.Titles.Add($"Top 10 khách hàng theo {kieu.ToLower()}");

            var series = chartThongKeKH.Series.Add("Tổng tiền");
            series.ChartType = SeriesChartType.Column;

            var top10 = dt.AsEnumerable()
                          .OrderByDescending(r => r.Field<decimal>("TongTien"))
                          .Take(10);

            foreach (var row in top10)
            {
                string tenKH = row["TenKhachHang"].ToString();
                decimal tongTien = Convert.ToDecimal(row["TongTien"]);
                series.Points.AddXY(tenKH, tongTien);
            }
        }

        private void cboThongKeTheo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string kieu = cboThongKeTheo.SelectedItem.ToString();
            cboNgay.Visible = (kieu == "Ngày");
            cboThang.Visible = (kieu == "Ngày" || kieu == "Tháng");
            cboNam.Visible = true;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvThongKeKH.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "ThongKeKhachHang.xlsx"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var wb = new XLWorkbook())
                        {
                            var ws = wb.Worksheets.Add("ThongKeKH");

                            // Ghi header
                            for (int j = 0; j < dgvThongKeKH.Columns.Count; j++)
                            {
                                ws.Cell(1, j + 1).Value = dgvThongKeKH.Columns[j].HeaderText;
                            }

                            // Ghi dữ liệu
                            for (int i = 0; i < dgvThongKeKH.Rows.Count; i++)
                            {
                                if (dgvThongKeKH.Rows[i].IsNewRow) continue;

                                for (int j = 0; j < dgvThongKeKH.Columns.Count; j++)
                                {
                                    var value = dgvThongKeKH.Rows[i].Cells[j].Value;
                                    ws.Cell(i + 2, j + 1).Value = value?.ToString() ?? "";
                                }
                            }

                            wb.SaveAs(sfd.FileName);
                            MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtHoTen.Text = "";
            txtSoDienThoai.Text = "";
            txtDiaChi.Text = "";
            lb_NgayTao.Text = "";
        }
        private void LoadComboBoxtrangthai()
        {
           
        
            cbTrangThai.Items.Clear();
            cbTrangThai.Items.Add("Áp dụng");
            cbTrangThai.Items.Add("Không áp dụng");
        }

    }

}

