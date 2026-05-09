using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static quanlybanhang.Form1;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using ClosedXML.Excel;
using System.IO;

namespace quanlybanhang
{
     public partial class uc_banhang : UserControl
    {


        private string quyen;
        public uc_banhang(string maNV, string tenNV, string quyen)
        {
            InitializeComponent();
            // Hiển thị thông tin lên các label tương ứng
            lb_manhvien.Text = maNV;
            lb_tennhanvien.Text = tenNV;
            lb_ngaylaphd.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txttimkiem.TextChanged += txttimkiem_TextChanged; // Đăng ký event
            btndanhsachcho.Click += btndanhsachcho_Click;
       
            dgvchitiethoadondalap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvhoadon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvhoadondalap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvsanpham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            quyen = quyen; // Lưu quyền để dùng sau này
        }

        

        private void uc_banhang_Load(object sender, EventArgs e)
        {
            LoadSoDienThoaiKhachHang();
            dgvhoadondalap.CellClick += dgvhoadondalap_CellClick;
            LoadDanhSachHoaDondalap();
            if (GlobalUser.Role != "Admin")
            {
                btnxoahoadon.Enabled = false;
                btnxoahoadon.Visible = false;
            }
            cbosapxep.Items.Add("Ngày lập tăng dần");
            cbosapxep.Items.Add("Ngày lập giảm dần");
            cbosapxep.Items.Add("Tổng tiền tăng dần");
            cbosapxep.Items.Add("Tổng tiền giảm dần");
            cbosapxep.SelectedIndex = 1;
          
            LoadComboBox();
            // Ẩn hiện combo phù hợp với loại thống kê
            dgvhoadon.Columns.Add("MaHang", "Mã hàng");
            dgvhoadon.Columns.Add("TenHang", "Tên hàng");
            dgvhoadon.Columns.Add("MaKichThuoc", "Mã kích thước");
            dgvhoadon.Columns.Add("TenKichThuoc", "Kích thước");
            dgvhoadon.Columns.Add("SoLuong", "Số lượng");
            dgvhoadon.Columns.Add("DonGia", "Đơn giá");
            dgvhoadon.Columns.Add("VAT", "VAT (%)");
            dgvhoadon.Columns.Add("GiaNhapHang", "Giá nhập");
            dgvhoadon.Columns.Add("ThanhTien", "Thành tiền");
        }

       


        private void LoadSoDienThoaiKhachHang()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT SoDienThoai FROM KhachHang", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comboBoxSoDienThoai.Items.Add(reader["SoDienThoai"].ToString());
                }
            }
        }

        private void comboBoxSoDienThoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadThongTinKhachHang(comboBoxSoDienThoai.Text);
        }

        private void comboBoxSoDienThoai_TextChanged(object sender, EventArgs e)
        {
            if (comboBoxSoDienThoai.Text.Length >= 10) // số điện thoại đủ dài
            {
                LoadThongTinKhachHang(comboBoxSoDienThoai.Text);
            }
        }
        private void LoadThongTinKhachHang(string soDienThoai)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT MaKhachHang, TenKhachHang FROM KhachHang WHERE SoDienThoai = @sdt", conn);
                cmd.Parameters.AddWithValue("@sdt", soDienThoai);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lb_Makh.Text = reader["MaKhachHang"].ToString();
                    lb_hotenkh.Text = reader["TenKhachHang"].ToString();
                }
                else
                {
                    lb_Makh.Text = "(Không tìm thấy)";
                    lb_hotenkh.Text = "(Không tìm thấy)";
                }
            }
        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {
            using (var frm = new FormThemKhachHang( quyen))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadSoDienThoaiKhachHang();                // nạp lại combobox
                    comboBoxSoDienThoai.Text = frm.SoDienThoaiMoi;
                    LoadThongTinKhachHang(frm.SoDienThoaiMoi); // hiển thị chi tiết

                    if (frm.PhanTramGiam > 0)
                        MessageBox.Show(
                          $"Giảm {frm.PhanTramGiam}% từ {frm.NgayBatDauGiam:d} đến {frm.NgayKetThucGiam:d}",
                          "Khuyến mãi được áp dụng",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Tạo mã hóa đơn tự động (ví dụ: HD001, HD002...)
            string maHD = TaoMaHoaDonTuDong();
            lb_mahoadon.Text = maHD;

            // Load sản phẩm lên dataGridViewSanPham
            LoadDanhSachSanPham();
        }
        private string TaoMaHoaDonTuDong()
        {
            string maHD = "HD001";
            try
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();

                    // Lấy mã lớn nhất từ bảng DonDatHang (chỉ những mã bắt đầu bằng "HD")
                    string sql1 = "SELECT TOP 1 MaDonHang FROM DonDatHang WHERE MaDonHang LIKE 'HD%' ORDER BY MaDonHang DESC";
                    SqlCommand cmd1 = new SqlCommand(sql1, conn);
                    object result1 = cmd1.ExecuteScalar();

                    // Lấy mã lớn nhất từ bảng DanhSachCho (chỉ những mã bắt đầu bằng "HD")
                    string sql2 = "SELECT TOP 1 MaDonHang FROM DanhSachCho WHERE MaDonHang LIKE 'HD%' ORDER BY MaDonHang DESC";
                    SqlCommand cmd2 = new SqlCommand(sql2, conn);
                    object result2 = cmd2.ExecuteScalar();

                    int maxSo = 0;

                    if (result1 != null && result1.ToString().Length >= 5)
                    {
                        if (int.TryParse(result1.ToString().Substring(2), out int so1))
                        {
                            maxSo = Math.Max(maxSo, so1);
                        }
                    }

                    if (result2 != null && result2.ToString().Length >= 5)
                    {
                        if (int.TryParse(result2.ToString().Substring(2), out int so2))
                        {
                            maxSo = Math.Max(maxSo, so2);
                        }
                    }

                    maHD = "HD" + (maxSo + 1).ToString("D3");
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi hoặc log
                MessageBox.Show("Lỗi khi tạo mã hóa đơn tự động: " + ex.Message);
            }
            return maHD;
        }



        private void LoadDanhSachSanPham()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string sql = @"
            SELECT MaHang, TenHang, DonGia, HinhAnh, VAT, GiaNhapHang
            FROM MatHang
            GROUP BY MaHang, TenHang, DonGia, HinhAnh, VAT, GiaNhapHang
            ORDER BY MaHang
        ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvsanpham.DataSource = dt;

                // Ẩn cột Hình ảnh và Giá nhập
                if (dgvsanpham.Columns.Contains("HinhAnh"))
                    dgvsanpham.Columns["HinhAnh"].Visible = false;

                if (dgvsanpham.Columns.Contains("GiaNhapHang"))
                    dgvsanpham.Columns["GiaNhapHang"].Visible = false;

                // Đặt tên cột tiếng Việt
                dgvsanpham.Columns["MaHang"].HeaderText = "Mã hàng";
                dgvsanpham.Columns["TenHang"].HeaderText = "Tên hàng";
                dgvsanpham.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvsanpham.Columns["VAT"].HeaderText = "Thuế VAT (%)";
            }
        }


        private void dgvsanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvsanpham.Rows[e.RowIndex];
                string maHang = row.Cells["MaHang"].Value?.ToString();

                // Lấy ảnh từ DB
                if (!string.IsNullOrEmpty(maHang))
                {
                    byte[] hinhAnhBytes = LayHinhAnhTuCSDL(maHang);

                    if (hinhAnhBytes != null && hinhAnhBytes.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(hinhAnhBytes))
                        {
                            pictureBoxSanPham.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pictureBoxSanPham.Image = null;
                        MessageBox.Show("Sản phẩm này chưa có ảnh trong cơ sở dữ liệu.");
                    }

                    // Load kích thước
                    LoadKichThuocChoSanPham(maHang);
                }
            }
        }

        private byte[] LayHinhAnhTuCSDL(string maHang)
        {
            byte[] imageData = null;

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                string query = "SELECT HinhAnh FROM MatHang WHERE MaHang = @MaHang";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHang", maHang);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && result != null)
                {
                    imageData = (byte[])result;
                }
            }

            return imageData;
        }

        private void LoadKichThuocChoSanPham(string maHang)
        {
            string query = @"
        SELECT kt.MaKichThuoc, kt.TenKichThuoc, mhkt.SoLuong
        FROM MatHang_KichThuoc mhkt
        JOIN KichThuoc kt ON mhkt.MaKichThuoc = kt.MaKichThuoc
        WHERE mhkt.MaHang = @MaHang AND mhkt.SoLuong > 0
        ORDER BY kt.TenKichThuoc";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHang", maHang);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                comboBoxKichThuoc.Items.Clear();
                while (reader.Read())
                {
                    string display = $"{reader["TenKichThuoc"]}";
                    comboBoxKichThuoc.Items.Add(new ComboBoxItem
                    {
                        Text = display,
                        Value = reader["MaKichThuoc"].ToString()
                    });
                }

                if (comboBoxKichThuoc.Items.Count > 0)
                    comboBoxKichThuoc.SelectedIndex = 0;

                conn.Close();
            }
        }


        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvsanpham.CurrentRow == null || dgvsanpham.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm hợp lệ.");
                    return;
                }

                if (string.IsNullOrEmpty(comboBoxKichThuoc.Text))
                {
                    MessageBox.Show("Vui lòng chọn kích thước.");
                    return;
                }

                if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Vui lòng nhập số lượng hợp lệ.");
                    return;
                }

                var rowSP = dgvsanpham.CurrentRow;

                object maHangObj = rowSP.Cells["MaHang"].Value;
                object tenHangObj = rowSP.Cells["TenHang"].Value;
                object donGiaObj = rowSP.Cells["DonGia"].Value;
                object giaNhapObj = rowSP.Cells["GiaNhapHang"].Value;
                object vatObj = rowSP.Cells["VAT"].Value;

                if (maHangObj == null || tenHangObj == null || donGiaObj == null || giaNhapObj == null)
                {
                    MessageBox.Show("Thông tin sản phẩm không đầy đủ.");
                    return;
                }

                string maHang = maHangObj.ToString();
                string tenHang = tenHangObj.ToString();
                decimal donGia = Convert.ToDecimal(donGiaObj);
                decimal giaNhaphang = Convert.ToDecimal(giaNhapObj);
                decimal vat = vatObj != null ? Convert.ToDecimal(vatObj) : 0;

                ComboBoxItem selectedItem = comboBoxKichThuoc.SelectedItem as ComboBoxItem;
                if (selectedItem == null)
                {
                    MessageBox.Show("Kích thước không hợp lệ.");
                    return;
                }

                string maKichThuoc = selectedItem.Value;
                string tenKichThuoc = selectedItem.Text;

                if (!TruTonKho(maHang, maKichThuoc, soLuong))
                {
                    return;
                }

                decimal donGiaSauVAT = donGia * (1 + vat / 100);
                decimal thanhTien = donGiaSauVAT * soLuong;

                // Kiểm tra nếu đã có mặt hàng đó trong hóa đơn
                foreach (DataGridViewRow row in dgvhoadon.Rows)
                {
                    if (row.Cells["MaHang"].Value?.ToString() == maHang &&
                        row.Cells["MaKichThuoc"].Value?.ToString() == maKichThuoc)
                    {
                        int slCu = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        int soLuongMoi = slCu + soLuong;

                        row.Cells["SoLuong"].Value = soLuongMoi;
                        row.Cells["DonGia"].Value = donGia;
                        row.Cells["VAT"].Value = vat;
                        row.Cells["GiaNhapHang"].Value = giaNhaphang;
                        row.Cells["ThanhTien"].Value = soLuongMoi * donGia * (1 + vat / 100);
                        TinhTongTien();
                        return;
                    }
                    
                }

                // Thêm mới sản phẩm vào hóa đơn
                int rowIndex = dgvhoadon.Rows.Add();
                DataGridViewRow newRow = dgvhoadon.Rows[rowIndex];

                newRow.Cells["MaHang"].Value = maHang;
                newRow.Cells["TenHang"].Value = tenHang;
                newRow.Cells["MaKichThuoc"].Value = maKichThuoc;
                newRow.Cells["TenKichThuoc"].Value = tenKichThuoc;
                newRow.Cells["SoLuong"].Value = soLuong;
                newRow.Cells["DonGia"].Value = donGia;
                newRow.Cells["VAT"].Value = vat;
                newRow.Cells["GiaNhapHang"].Value = giaNhaphang;
                newRow.Cells["ThanhTien"].Value = thanhTien;

                TinhTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
            }
        }


        private bool TruTonKho(string maHang, string maKichThuoc, int soLuongMua)
        {
            using (SqlConnection con = new SqlConnection(session.connectionString))
            {
                con.Open();

                // Dùng giao dịch để đảm bảo atomic
                using (SqlTransaction tran = con.BeginTransaction())
                    try
                    {
                        // 1) Lấy tồn kho hiện tại
                        SqlCommand cmdSelect = new SqlCommand(
                            @"SELECT SoLuong
                  FROM MatHang_Kichthuoc
                  WHERE MaHang = @MaHang AND MaKichThuoc = @MaKichThuoc",
                            con, tran);

                        cmdSelect.Parameters.AddWithValue("@MaHang", maHang);
                        cmdSelect.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);

                        object result = cmdSelect.ExecuteScalar();
                        int tonKho = result == null ? 0 : Convert.ToInt32(result);

                        if (tonKho < soLuongMua)
                        {
                            tran.Rollback();
                            MessageBox.Show($"Sản phẩm chỉ còn {tonKho} - không đủ số lượng.");
                            return false;
                        }

                        // 2) Trừ tồn
                        SqlCommand cmdUpdate = new SqlCommand(
                            @"UPDATE MatHang_Kichthuoc
                  SET SoLuong = SoLuong - @SoLuongMua
                  WHERE MaHang = @MaHang AND MaKichThuoc = @MaKichThuoc",
                            con, tran);

                        cmdUpdate.Parameters.AddWithValue("@SoLuongMua", soLuongMua);
                        cmdUpdate.Parameters.AddWithValue("@MaHang", maHang);
                        cmdUpdate.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);

                        cmdUpdate.ExecuteNonQuery();
                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;   // ném lên cho hàm gọi bắt
                    }
            }
        }
        public bool CoDonHangChuaThanhToan()
        {
            // Giả sử dgvhoadon là DataGridView hóa đơn
            return dgvhoadon.Rows.Count > 0;
        }


        public class ComboBoxItem
        {
            public string Text { get; set; }
            public string Value { get; set; } // MaKichThuoc

            public override string ToString()
            {
                return Text;
            }
        }

        private void TinhTongTien()
        {
            decimal tongHang = 0;
          
            foreach (DataGridViewRow row in dgvhoadon.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                {
                    tongHang += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                }
            }

            // Lấy mã khách hàng từ label
            string maKH = lb_Makh.Text.Trim();
            decimal phanTramGiam = GetDiscountPercent(maKH);  // gọi hàm ở bước trước

            decimal tienGiam = tongHang * phanTramGiam / 100m;
            decimal thanhToan = tongHang - tienGiam;
        
            // Gán hiển thị tổng tiền sau giảm
            lb_tongsotien.Text = thanhToan.ToString("N0") + " VND";
            lb_tongsotien.Tag = thanhToan;  // dùng để insert DB
            lblGiamGia.Text = $"-{tienGiam:N0} VND ({phanTramGiam}%)";
            lblGiamGia.Visible = phanTramGiam > 0;
            lblGiamGia.Text = tienGiam.ToString("N0") + " VND";
            lblGiamGia.Tag = tienGiam;
        }
        private decimal GetDiscountPercent(string maKH)
        {
            if (string.IsNullOrEmpty(maKH)) return 0;

            const string sql = @"
        SELECT TOP 1 PhanTramGiam
        FROM   Sale
        WHERE  MaKhachHang = @makh
          AND  TrangThai = 1
          AND  GETDATE() BETWEEN NgayBatDau AND NgayKetThuc";

            using (SqlConnection cn = new SqlConnection(
                   session.connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@makh", maKH);
                cn.Open();
                object kq = cmd.ExecuteScalar();
                return kq != null ? Convert.ToDecimal(kq) : 0;
            }
        }

        private void txttimkiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txttimkiem.Text.Trim();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                TimKiemSanPham(tuKhoa);
            }
            else
            {
                LoadDanhSachSanPham();
            }
        }
        private void TimKiemSanPham(string tuKhoa)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string sql = @"
            SELECT MaHang, TenHang, DonGia, HinhAnh,GiaNhapHang, VAT
FROM MatHang
WHERE MaHang LIKE @tuKhoa OR TenHang LIKE @tuKhoa
ORDER BY MaHang";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                dgvsanpham.DataSource = dt;
            }
        }

        private void btn_HuyHD_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy hóa đơn không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Formxacnhanhuyhd formXacNhan = new Formxacnhanhuyhd();
                if (formXacNhan.ShowDialog() == DialogResult.OK)
                {
                    string tenDN = formXacNhan.TenDangNhap?.Trim();
                    string matKhau = formXacNhan.MatKhau?.Trim();

                    if (KiemTraTaiKhoan(tenDN, matKhau))
                    {
                        // ✅ Trả hàng lại tồn kho trước khi xóa
                        foreach (DataGridViewRow row in dgvhoadon.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string maHang = row.Cells["MaHang"].Value?.ToString();
                            string maKichThuoc = row.Cells["MaKichThuoc"].Value?.ToString();
                            int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

                            if (!string.IsNullOrEmpty(maHang) && !string.IsNullOrEmpty(maKichThuoc))
                            {
                                if (!CongTonKho(maHang, maKichThuoc, soLuong))
                                {
                                    MessageBox.Show($"Lỗi khi hoàn trả hàng tồn kho: {maHang}-{maKichThuoc}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                        }

                        // ✅ Xóa dữ liệu sản phẩm
                        if (dgvsanpham.DataSource != null)
                            dgvsanpham.DataSource = null;
                        dgvsanpham.Rows.Clear();

                        // ✅ Xóa dữ liệu hóa đơn
                        if (dgvhoadon.DataSource != null && dgvhoadon.DataSource is DataTable dt)
                            dt.Clear();
                        else
                            dgvhoadon.Rows.Clear();

                        // ✅ Xóa hình ảnh
                        pictureBoxSanPham.Image = null;

                        // ✅ Reset các thông tin
                        comboBoxSoDienThoai.Text = "";
                        lb_Makh.Text = "";
                        lb_mahoadon.Text = "";
                        lb_hotenkh.Text = "";
                        lb_tongsotien.Text = "0 VND";
                        lb_tongsotien.Tag = 0;
                        comboBoxKichThuoc.Text = "";

                        MessageBox.Show("Đã hủy hóa đơn và hoàn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private bool CongTonKho(string maHang, string maKichThuoc, int soLuongTraLai)
        {
            using (SqlConnection con = new SqlConnection(
                   @"Data Source=VINH\SQLEXPRESS;Initial Catalog=QUANLYBANHANG;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction())
                    try
                    {
                        // Cộng lại tồn
                        SqlCommand cmd = new SqlCommand(
                            @"UPDATE MatHang_KichThuoc
                  SET SoLuong = SoLuong + @SoLuong
                  WHERE MaHang = @MaHang AND MaKichThuoc = @MaKichThuoc", con, tran);

                        cmd.Parameters.AddWithValue("@SoLuong", soLuongTraLai);
                        cmd.Parameters.AddWithValue("@MaHang", maHang);
                        cmd.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)      // chưa có bản ghi -> thêm mới
                        {
                            SqlCommand insert = new SqlCommand(
                                @"INSERT INTO MatHang_KichThuoc (MaHang, MaKichThuoc, SoLuong)
                      VALUES (@MaHang, @MaKichThuoc, @SoLuong)", con, tran);
                            insert.Parameters.AddWithValue("@MaHang", maHang);
                            insert.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);
                            insert.Parameters.AddWithValue("@SoLuong", soLuongTraLai);
                            insert.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        return false;
                    }
            }
        }

        private bool KiemTraTaiKhoan(string tenDN, string matKhau)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @tenDN AND MatKhau = @matKhau";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenDN", tenDN);
                cmd.Parameters.AddWithValue("@matKhau", matKhau);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvhoadon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Lấy dòng được chọn
                DataGridViewRow row = dgvhoadon.SelectedRows[0];

                // Xóa dòng khỏi dgvhoadon
                dgvhoadon.Rows.Remove(row);

                // Cập nhật lại tổng tiền
                TinhTongTien();
            }
        }
      



        private void btncho_Click(object sender, EventArgs e)
        {
            if (dgvhoadon.Rows.Count == 0)
            {
                MessageBox.Show("Không có sản phẩm nào trong hóa đơn để đưa vào danh sách chờ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string maCho = TaoMaDanhSachChoTuDong(conn, transaction);

                    string tongTienText = lb_tongsotien.Text.Replace(" VND", "").Replace(",", "").Trim();
                    if (!decimal.TryParse(tongTienText, out decimal tongTien))
                    {
                        MessageBox.Show("Tổng tiền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string tonggiamText = lblGiamGia.Text.Replace(" VND", "").Replace(",", "").Trim();
                    if (!decimal.TryParse(tonggiamText, out decimal tiengiam))
                    {
                        MessageBox.Show("Tổng giảm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string maDH = lb_mahoadon.Text.Trim();
                    if (string.IsNullOrEmpty(maDH))
                    {
                        MessageBox.Show("Không có mã đơn hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string maKhachHang = lb_Makh.Text.Trim();
                    int maKhachHangInt;

                    // Nếu không có mã khách hàng hoặc sai → dùng khách lẻ
                    if (!int.TryParse(maKhachHang, out maKhachHangInt))
                    {
                        maKhachHangInt = GetOrCreateDefaultCustomerId(conn, transaction);
                    }

                    // Chèn vào DanhSachCho
                    string insertDSC = @"
INSERT INTO DanhSachCho (MaCho, NgayLap, MaKhachHang, TongTien, MaDonHang, TienGiam)
VALUES (@MaCho, GETDATE(), @MaKhachHang, @TongTien, @MaDonHang, @TienGiam)";
                    using (SqlCommand cmd = new SqlCommand(insertDSC, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MaCho", maCho);
                        cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHangInt);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien);
                        cmd.Parameters.AddWithValue("@MaDonHang", maDH);
                        cmd.Parameters.AddWithValue("@TienGiam", tiengiam);
                        cmd.ExecuteNonQuery();
                    }

                    // Lặp qua sản phẩm
                    foreach (DataGridViewRow row in dgvhoadon.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string maHang = row.Cells["MaHang"].Value?.ToString();
                        string tenHang = row.Cells["TenHang"].Value?.ToString();

                        if (!int.TryParse(row.Cells["MaKichThuoc"].Value?.ToString(), out int maKichThuoc))
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Lỗi định dạng kích thước của sản phẩm {tenHang}.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                        decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                        decimal thanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                        decimal vat = 0;
                        if (row.Cells["VAT"]?.Value != null)
                            decimal.TryParse(row.Cells["VAT"].Value.ToString(), out vat);
                        decimal giaNhapHang = Convert.ToDecimal(row.Cells["GiaNhapHang"].Value);

                        // Kiểm tra tồn kho
                        string checkQuery = "SELECT SoLuong FROM MatHang_KichThuoc WHERE MaHang = @MaHang AND MaKichThuoc = @MaKichThuoc";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@MaHang", maHang);
                            checkCmd.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);
                            object result = checkCmd.ExecuteScalar();
                            int soLuongTon = result != null ? Convert.ToInt32(result) : 0;

                            if (soLuongTon < soLuong)
                            {
                                transaction.Rollback();
                                MessageBox.Show($"Sản phẩm {tenHang} (kích thước {maKichThuoc}) không đủ hàng trong kho!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Thêm chi tiết
                        string insertCT = @"
INSERT INTO ChiTietDanhSachCho (MaCho, MaHang, TenHang, SoLuong, DonGia, ThanhTien, MaKichThuoc, VAT, GiaNhapHang)
VALUES (@MaCho, @MaHang, @TenHang, @SoLuong, @DonGia, @ThanhTien, @MaKichThuoc, @VAT, @GiaNhapHang)";
                        using (SqlCommand cmd = new SqlCommand(insertCT, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaCho", maCho);
                            cmd.Parameters.AddWithValue("@MaHang", maHang);
                            cmd.Parameters.AddWithValue("@TenHang", tenHang);
                            cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmd.Parameters.AddWithValue("@DonGia", donGia);
                            cmd.Parameters.AddWithValue("@ThanhTien", thanhTien);
                            cmd.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);
                            cmd.Parameters.AddWithValue("@VAT", vat);
                            cmd.Parameters.AddWithValue("@GiaNhapHang", giaNhapHang);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Đã đưa hóa đơn vào danh sách chờ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reset
                    dgvhoadon.Rows.Clear();
                    lb_tongsotien.Text = "0 VND";
                    lb_tongsotien.Tag = 0;
                    lb_Makh.Text = "";
                    lb_mahoadon.Text = "";
                    lb_hotenkh.Text = "";
                    lblGiamGia.Text = "";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi đưa vào danh sách chờ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private int GetOrCreateDefaultCustomerId(SqlConnection cnn, SqlTransaction tran)
        {
            const string phoneDefault = "0000000000";
            // 1. Lấy mã nếu đã tồn tại
            var cmdGet = new SqlCommand("SELECT MaKhachHang FROM KhachHang WHERE SoDienThoai = @phone", cnn, tran);
            cmdGet.Parameters.AddWithValue("@phone", phoneDefault);
            object idObj = cmdGet.ExecuteScalar();
            if (idObj != null) return Convert.ToInt32(idObj);

            // 2. Nếu chưa có → tạo mới
            var cmdIns = new SqlCommand(@"
INSERT INTO KhachHang (TenKhachHang, SoDienThoai)
VALUES (N'Khách lẻ', @phone);
SELECT SCOPE_IDENTITY();", cnn, tran);
            cmdIns.Parameters.AddWithValue("@phone", phoneDefault);
            return Convert.ToInt32(cmdIns.ExecuteScalar());
        }

        private string TaoMaDanhSachChoTuDong(SqlConnection conn, SqlTransaction transaction)
        {
            string maCho = "CHO001";
            string sql = "SELECT TOP 1 MaCho FROM DanhSachCho ORDER BY MaCho DESC";
            SqlCommand cmd = new SqlCommand(sql, conn, transaction);
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                string lastMa = result.ToString();
                int so = int.Parse(lastMa.Substring(3)) + 1;
                maCho = "CHO" + so.ToString("D3");
            }
            return maCho;
        }
    
        private void btndanhsachcho_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is Danhsachcho)
                {
                    form.Activate(); // Đưa form lên phía trước
                    return;          // Không mở thêm form mới nữa
                }
            }

            // Nếu chưa mở, thì tạo mới
            Danhsachcho formDanhSachCho = new Danhsachcho(this);
            formDanhSachCho.Show();

        }

        public void LoadThongTinKhachHang(string maKH, string tenKH, string sdt)
        {
            lb_Makh.Text = maKH;
            lb_hotenkh.Text = tenKH;
            comboBoxSoDienThoai.Text = sdt;
        }
      
           public void LoadHoaDon(string maHD, decimal tongTien, DataTable dt, decimal tiengiam )
        {
            lb_mahoadon.Text = maHD;
            lb_tongsotien.Text = tongTien.ToString("N0") + " VND";
            lblGiamGia.Text = tiengiam.ToString("N0") + " VND";
            dgvhoadon.Rows.Clear(); // quan trọng nếu không dùng DataSource

            foreach (DataRow row in dt.Rows)
            {
                dgvhoadon.Rows.Add(
                    row["MaHang"],
                    row["TenHang"],
                    row["MaKichThuoc"],
                    row["TenKichThuoc"],
                    row["SoLuong"],
                    row["DonGia"],
                     row["VAT"],
                    row["GiaNhapHang"],
                    row["ThanhTien"]
               
                   
                );
            }
        }

        
        public void LoadDanhSachSanPhammoi()
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                string query = "SELECT MaHang, TenHang, DonGia, SoLuong, HinhAnh FROM MatHang";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvsanpham.DataSource = dt;
            }
        }
        public void EnableThemHang(bool enable)
        {
            // Cho phép chọn hàng và thêm vào dgvHoaDon
            dgvsanpham.Enabled = enable;
            btnThem.Enabled = enable;
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {

            TinhTongTien();

            string maHD = lb_mahoadon.Text;
            string ngayLap = lb_ngaylaphd.Text;
            string maKH = lb_Makh.Text;
            string tenKH = lb_hotenkh.Text;
            string maNV = lb_manhvien.Text;
            // Lấy tổng tiền và tiền giảm từ Tag
            decimal tongTienSauGiam = 0;
            if (lb_tongsotien.Tag != null)
            {
                tongTienSauGiam = (decimal)lb_tongsotien.Tag;
            }
          
            decimal tongtiengiam = 0;
            if (lblGiamGia.Tag != null)
            {
                tongtiengiam = (decimal)lblGiamGia.Tag;
            }

            MessageBox.Show($"Tổng tiền sau giảm: {tongTienSauGiam:N0} VND | Giảm giá: {tongtiengiam:N0} VND");

            // Truyền sang form thanh toán
            thanhtoan formTT = new thanhtoan(maHD, ngayLap, maKH, tenKH, tongTienSauGiam.ToString("N0"), tongtiengiam.ToString("N0"),maNV);
            formTT.DgvHoaDon = this.dgvhoadon;
            formTT.ShowDialog();

            // Xóa dữ liệu trên dgv và reset giao diện
            ClearDataAfterPayment();
            LoadDanhSachHoaDondalap();
        }
        
        private void ClearDataAfterPayment()
        {
            for (int i = dgvhoadon.Rows.Count - 1; i >= 0; i--)
            {
                if (!dgvhoadon.Rows[i].IsNewRow)
                    dgvhoadon.Rows.RemoveAt(i);
            }
            for (int i = dgvsanpham.Rows.Count - 1; i >= 0; i--)
            {
                if (!dgvsanpham.Rows[i].IsNewRow)
                    dgvsanpham.Rows.RemoveAt(i);
            }
            lb_tongsotien.Text = "0";
            lb_tongsotien.Tag = null;
            lb_hotenkh.Text = "";
            lb_Makh.Text = "";
            lb_mahoadon.Text = "";
            txtSoLuong.Text = "";
            comboBoxKichThuoc.Text = "";
            comboBoxSoDienThoai.Text = "";
            pictureBoxSanPham.Image = null;
        }
      
  

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void LoadDanhSachHoaDondalap()
        {
            string orderBy = "d.NgayDat DESC"; // Mặc định
            string selected = cbosapxep.SelectedItem != null ? cbosapxep.SelectedItem.ToString() : "";

            if (selected == "Ngày lập tăng dần")
                orderBy = "d.NgayDat ASC";
            else if (selected == "Ngày lập giảm dần")
                orderBy = "d.NgayDat DESC";
            else if (selected == "Tổng tiền tăng dần")
                orderBy = "d.TongTien ASC";
            else if (selected == "Tổng tiền giảm dần")
                orderBy = "d.TongTien DESC";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();

                string sql = $@"
SELECT 
    d.MaDonHang, 
    d.NgayDat, 
    d.TongTien, 
    d.TienThua, 
    kh.MaKhachHang, 
    kh.TenKhachHang, 
    kh.SoDienThoai,
    nv.Ho + ' ' + nv.Ten AS TenNhanVien
FROM DonDatHang d
LEFT JOIN KhachHang kh ON d.MaKhachHang = kh.MaKhachHang
LEFT JOIN NhanVien nv ON d.MaNhanVien = nv.MaNhanVien
ORDER BY {orderBy}";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    dgvhoadondalap.DataSource = dt;
                    dgvhoadondalap.Columns["MaDonHang"].HeaderText = "Mã đơn hàng";
                    dgvhoadondalap.Columns["NgayDat"].HeaderText = "Ngày lập";
                    dgvhoadondalap.Columns["TongTien"].HeaderText = "Tổng tiền";
                    dgvhoadondalap.Columns["TienThua"].HeaderText = "Tiền thừa";
                    dgvhoadondalap.Columns["MaKhachHang"].HeaderText = "Mã khách hàng";
                    dgvhoadondalap.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
                    dgvhoadondalap.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvhoadondalap.Columns["TenNhanVien"].HeaderText = "Nhân viên lập";
                }
            }
        }

        private void dgvhoadondalap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvhoadondalap.Rows[e.RowIndex];

            lb_mahddl.Text = r.Cells["MaDonHang"].Value != null ? r.Cells["MaDonHang"].Value.ToString() : "";
            lb_makhdl.Text = r.Cells["MaKhachHang"].Value != null ? r.Cells["MaKhachHang"].Value.ToString() : "";
            lb_tenkhdl.Text = r.Cells["TenKhachHang"].Value != null ? r.Cells["TenKhachHang"].Value.ToString() : "";
            lb_sdtdl.Text = r.Cells["SoDienThoai"].Value != null ? r.Cells["SoDienThoai"].Value.ToString() : "";
            lb_tennvdl.Text = r.Cells["TenNhanVien"].Value != null ? r.Cells["TenNhanVien"].Value.ToString() : ""; // ✅ Thêm dòng này

            DateTime ngay;
            if (DateTime.TryParse(r.Cells["NgayDat"].Value != null ? r.Cells["NgayDat"].Value.ToString() : "", out ngay))
                lb_ngaylaphddl.Text = ngay.ToString("dd/MM/yyyy");
            else
                lb_ngaylaphddl.Text = "";

            decimal tong;
            if (decimal.TryParse(r.Cells["TongTien"].Value != null ? r.Cells["TongTien"].Value.ToString() : "", out tong))
                lb_tongtiendl.Text = tong.ToString("N0") + " VND";
            else
                lb_tongtiendl.Text = "";

            string maDonHang = r.Cells["MaDonHang"].Value != null ? r.Cells["MaDonHang"].Value.ToString() : "";
            LoadChiTietHoaDonDaLap(maDonHang);
        }
        private void LoadChiTietHoaDonDaLap(string maDonHang)
        {
            string query = @"
SELECT ctdh.MaHang, mh.TenHang, ctdh.SoLuong, ctdh.DonGia, ctdh.ThanhTien, mt.TenKichThuoc ,mh.VAT, mh.GiaNhapHang
FROM ChiTietDonHang ctdh
JOIN MatHang mh ON ctdh.MaHang = mh.MaHang
JOIN KichThuoc mt ON ctdh.MaKichThuoc = mt.MaKichThuoc 

WHERE ctdh.MaDonHang = @MaDonHang";

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvchitiethoadondalap.DataSource = dt;
                    // Đổi tên cột hiển thị sang tiếng Việt
                    // Đặt lại tiêu đề cột tiếng Việt cho dgvchitiethoadondalap
                    dgvchitiethoadondalap.Columns["MaHang"].HeaderText = "Mã hàng";
                    dgvchitiethoadondalap.Columns["TenHang"].HeaderText = "Tên hàng";
                    dgvchitiethoadondalap.Columns["SoLuong"].HeaderText = "Số lượng";
                    dgvchitiethoadondalap.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgvchitiethoadondalap.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dgvchitiethoadondalap.Columns["TenKichThuoc"].HeaderText = "Kích thước";
                    dgvchitiethoadondalap.Columns["VAT"].HeaderText = "Thuế VAT";
                    dgvchitiethoadondalap.Columns["GiaNhapHang"].HeaderText = "Giá nhập";



                }
            }
        }

        private void btnxoahoadon_Click(object sender, EventArgs e)
        {
            if (GlobalUser.Role != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền xóa hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvhoadondalap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maDonHang = "";
            try
            {
                maDonHang = dgvhoadondalap.CurrentRow.Cells["MaDonHang"].Value != null
                    ? dgvhoadondalap.CurrentRow.Cells["MaDonHang"].Value.ToString()
                    : dgvhoadondalap.CurrentRow.Cells[0].Value.ToString();
            }
            catch
            {
                maDonHang = "";
            }

            if (string.IsNullOrEmpty(maDonHang))
            {
                MessageBox.Show("Không thể lấy mã đơn hàng để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn " + maDonHang + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            XoaHoaDon(maDonHang);
            LoadDanhSachHoaDondalap();
        }

        
        private void XoaHoaDon(string maDonHang)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                try
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    string sql1 = "DELETE FROM ChiTietDonHang WHERE MaDonHang = @MaDonHang";
                    using (SqlCommand cmd1 = new SqlCommand(sql1, conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        cmd1.ExecuteNonQuery();
                    }

                    string sql2 = "DELETE FROM DonDatHang WHERE MaDonHang = @MaDonHang";
                    using (SqlCommand cmd2 = new SqlCommand(sql2, conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@MaDonHang", maDonHang);
                        cmd2.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_load_Click(object sender, EventArgs e)
        {
            LoadDanhSachHoaDondalap();
        }
        private void TimKiemHoaDon(string tuKhoa)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();

                string sql = @"
SELECT d.MaDonHang, d.NgayDat, d.TongTien, d.TienThua,
       kh.MaKhachHang, kh.TenKhachHang, kh.SoDienThoai
FROM DonDatHang d
LEFT JOIN KhachHang kh ON d.MaKhachHang = kh.MaKhachHang
WHERE d.MaDonHang LIKE @tuKhoa OR kh.SoDienThoai LIKE @tuKhoa
ORDER BY d.NgayDat DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    dgvhoadondalap.DataSource = dt;
                }
            }
        }

        private void txtkiemhoadon_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtkiemhoadon.Text.Trim();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                TimKiemHoaDon(tuKhoa);
            }
            else
            {
                LoadDanhSachHoaDondalap();
            }
        }
       

        private void cbosapxep_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachHoaDondalap();
        }
        private PrintDocument printDocument = new PrintDocument();
        private DataTable chiTietHoaDonData; // Dữ liệu chi tiết hóa đơn
        private decimal tienGiamIn = 0m;
        private decimal tongThanhToanIn = 0m;   // để in ra
        private decimal ttongThanhTienGocmoi = 0m;
        private void btninhoadon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lb_mahddl.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để in!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1) Lấy lại chi tiết hóa đơn
            chiTietHoaDonData = (DataTable)dgvchitiethoadondalap.DataSource;

            // 2) Tính Tổng thành tiền gốc trực tiếp từ cột decimal
            decimal tongThanhTienGoc = chiTietHoaDonData
                                       .AsEnumerable()
                                       .Sum(r => r.Field<decimal>("ThanhTien"));

            // 3) Parse tổng tiền thanh toán từ label
            //    -> Bóc hết ký tự không phải số
            string numericText = Regex.Replace(lb_tongtiendl.Text, @"[^\d]", "");
            decimal.TryParse(numericText, out tongThanhToanIn);

            // 4) Tính tiền giảm
            tienGiamIn = tongThanhTienGoc - tongThanhToanIn;
            ttongThanhTienGocmoi = tongThanhTienGoc;
            // 5) In
            printDocument.PrintPage += PrintDocument_PrintPage;
            using (PrintPreviewDialog ppd = new PrintPreviewDialog { Document = printDocument })
            {
                ppd.ShowDialog();
            }
            printDocument.PrintPage -= PrintDocument_PrintPage;   // tránh lặp
        }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font font = new Font("Arial", 10);
            Font boldFont = new Font("Arial", 11, FontStyle.Bold);
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near };
            StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far };

            float y = 20;
            float marginLeft = 50;
            float width = e.MarginBounds.Width;

            // Tiêu đề
            g.DrawString("HÓA ĐƠN BÁN HÀNG", titleFont, Brushes.Black, new RectangleF(marginLeft, y, width, 30), sfCenter);
            y += 40;

            // Thông tin hóa đơn
            g.DrawString($"Mã HĐ: {lb_mahddl.Text}", font, Brushes.Black, marginLeft, y); y += 20;
            g.DrawString($"Ngày lập: {lb_ngaylaphddl.Text}", font, Brushes.Black, marginLeft, y); y += 20;
            g.DrawString($"Khách hàng: {lb_tenkhdl.Text}", font, Brushes.Black, marginLeft, y); y += 20;
            g.DrawString($"SĐT: {lb_sdtdl.Text}", font, Brushes.Black, marginLeft, y); y += 30;

            // Tiêu đề bảng
            float col1 = marginLeft;      // STT
            float col2 = col1 + 40;       // Tên hàng
            float col3 = col2 + 200;      // SL
            float col4 = col3 + 50;       // Đơn giá
            float col5 = col4 + 100;      // Thành tiền

            g.DrawString("STT", boldFont, Brushes.Black, new RectangleF(col1, y, 40, 20), sfLeft);
            g.DrawString("Tên hàng", boldFont, Brushes.Black, new RectangleF(col2, y, 200, 20), sfLeft);
            g.DrawString("SL", boldFont, Brushes.Black, new RectangleF(col3, y, 50, 20), sfCenter);
            g.DrawString("Đơn giá", boldFont, Brushes.Black, new RectangleF(col4, y, 100, 20), sfRight);
            g.DrawString("Thành tiền", boldFont, Brushes.Black, new RectangleF(col5, y, 100, 20), sfRight);
            y += 25;

            // Nội dung chi tiết hóa đơn
            int stt = 1;
            foreach (DataRow row in chiTietHoaDonData.Rows)
            {
                string ten = row["TenHang"].ToString();
                string sl = row["SoLuong"].ToString();
                string dg = Convert.ToDecimal(row["DonGia"]).ToString("N0");
                string tt = Convert.ToDecimal(row["ThanhTien"]).ToString("N0");

                g.DrawString(stt.ToString(), font, Brushes.Black, new RectangleF(col1, y, 40, 20), sfLeft);
                g.DrawString(ten, font, Brushes.Black, new RectangleF(col2, y, 200, 20), sfLeft);
                g.DrawString(sl, font, Brushes.Black, new RectangleF(col3, y, 50, 20), sfCenter);
                g.DrawString(dg, font, Brushes.Black, new RectangleF(col4, y, 100, 20), sfRight);
                g.DrawString(tt, font, Brushes.Black, new RectangleF(col5, y, 100, 20), sfRight);

                y += 22;
                stt++;
            }

            // Dòng kẻ ngăn cách
            y += 10;
            g.DrawLine(Pens.Black, marginLeft, y, marginLeft + 500, y);
            y += 10;

            // Tổng tiền, tiền giảm, thanh toán
            g.DrawString($"Tổng tiền: {ttongThanhTienGocmoi:N0} VNĐ", font, Brushes.Black, col4, y, sfRight); y += 20;
            g.DrawString($"Tiền giảm: {tienGiamIn:N0} VNĐ", font, Brushes.Black, col4, y, sfRight); y += 20;
            g.DrawString($"Tổng tiền thanh toán: {lb_tongtiendl.Text}", boldFont, Brushes.Black, col4, y, sfRight); y += 30;

            // Lời cảm ơn
            g.DrawString("Cảm ơn quý khách!", new Font("Arial", 10, FontStyle.Italic), Brushes.Black, new RectangleF(marginLeft, y, width, 20), sfCenter);

        }
        


        private void btnThongKe_Click(object sender, EventArgs e)
        {
            string thongKeTheo = cboThongKeTheo.SelectedItem?.ToString();
            int nam = int.Parse(cboNam.SelectedItem.ToString());
            int thang = cboThang.SelectedIndex + 1;  // giả sử tháng từ 1–12
            int quy = cboQuy.SelectedIndex + 1;      // giả sử quý từ 1–4

            string dieuKien = "";
            if (thongKeTheo == "Tháng")
                dieuKien = "YEAR(ddh.NgayDat) = @Nam AND MONTH(ddh.NgayDat) = @Thang";
            else if (thongKeTheo == "Quý")
                dieuKien = "YEAR(ddh.NgayDat) = @Nam AND DATEPART(QUARTER, ddh.NgayDat) = @Quy";
            else
                dieuKien = "YEAR(ddh.NgayDat) = @Nam";

            string sql = $@"
        SELECT 
            COUNT(DISTINCT ddh.MaDonHang) AS SoHoaDon,
            ISNULL(SUM(ct.ThanhTien), 0) AS TongTien,
            ISNULL(SUM(ct.ThanhTien * ct.VAT / 100.0), 0) AS TongVAT,
            ISNULL(SUM((ct.ThanhTien - (ct.ThanhTien * ct.VAT / 100.0)) - (ct.GiaNhapHang * ct.SoLuong)), 0) AS LoiNhuan
        FROM DonDatHang ddh
        JOIN ChiTietDonHang ct ON ddh.MaDonHang = ct.MaDonHang
        WHERE {dieuKien}
    ";

            int soHD = 0;
            decimal tongTien = 0, tongVAT = 0, loiNhuan = 0;

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Nam", nam);
                if (sql.Contains("@Thang")) cmd.Parameters.AddWithValue("@Thang", thang);
                if (sql.Contains("@Quy")) cmd.Parameters.AddWithValue("@Quy", quy);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        soHD = reader["SoHoaDon"] != DBNull.Value ? Convert.ToInt32(reader["SoHoaDon"]) : 0;
                        tongTien = reader["TongTien"] != DBNull.Value ? Convert.ToDecimal(reader["TongTien"]) : 0;
                        tongVAT = reader["TongVAT"] != DBNull.Value ? Convert.ToDecimal(reader["TongVAT"]) : 0;
                        loiNhuan = reader["LoiNhuan"] != DBNull.Value ? Convert.ToDecimal(reader["LoiNhuan"]) : 0;
                    }
                }
            }

            // Hiển thị ra các label
            lbTongHD.Text = soHD.ToString();
            lbTongTienHoaDon.Text = string.Format("{0:N0} VNĐ", tongTien);
            lbTongVAT.Text = string.Format("{0:N0} VNĐ", tongVAT);
            lbLoiNhuan.Text = string.Format("{0:N0} VNĐ", loiNhuan);

            // Vẽ biểu đồ
            LoadBieuDoThongKe(soHD, tongTien, tongVAT, loiNhuan);
        }
        private void LoadComboBox()
        {
            cboThongKeTheo.Items.AddRange(new string[] { "Tháng", "Quý", "Năm" });
            cboThongKeTheo.SelectedIndex = 0;

            for (int i = 1; i <= 12; i++) cboThang.Items.Add("Tháng " + i);
            cboThang.SelectedIndex = DateTime.Now.Month - 1;

            for (int i = 1; i <= 4; i++) cboQuy.Items.Add("Quý " + i);
            cboQuy.SelectedIndex = (DateTime.Now.Month - 1) / 3;

            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 5; i <= currentYear; i++) cboNam.Items.Add(i.ToString());
            cboNam.SelectedItem = currentYear.ToString();
        }

        private void cboThongKeTheo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string value = cboThongKeTheo.SelectedItem?.ToString();
            cboThang.Enabled = value == "Tháng";
            cboQuy.Enabled = value == "Quý";
        }

        private void LoadBieuDoThongKe(int soHoaDon, decimal tongTien, decimal tongVAT, decimal loiNhuan)
        {
            chartThongKe.Series.Clear();
            chartThongKe.ChartAreas.Clear();
            chartThongKe.Titles.Clear();

            ChartArea area = new ChartArea("ThongKeArea");
            chartThongKe.ChartAreas.Add(area);

            Series series = new Series("Thống kê");
            series.ChartType = SeriesChartType.Column;
            series.Points.AddXY("Số hóa đơn", soHoaDon);
            series.Points.AddXY("Tổng tiền", tongTien);
            series.Points.AddXY("Tổng VAT", tongVAT);
            series.Points.AddXY("Lợi nhuận", loiNhuan);

            // Gắn series vào chart
            chartThongKe.Series.Add(series);

            // Tiêu đề
            chartThongKe.Titles.Add("BIỂU ĐỒ THỐNG KÊ HÓA ĐƠN");

            // Hiển thị giá trị trên cột
            series.IsValueShownAsLabel = true;

            // Định dạng đơn vị (nếu cần)
            series.LabelFormat = "#,##0";
        }

        private void btnxuatthongke_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ label
            int soHD = int.Parse(lbTongHD.Text);
            decimal tongTien = decimal.Parse(lbTongTienHoaDon.Text.Replace(" VNĐ", "").Replace(",", ""));
            decimal tongVAT = decimal.Parse(lbTongVAT.Text.Replace(" VNĐ", "").Replace(",", ""));
            decimal loiNhuan = decimal.Parse(lbLoiNhuan.Text.Replace(" VNĐ", "").Replace(",", ""));

            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Excel Workbook|*.xlsx",
                Title = "Lưu thống kê ra Excel",
                FileName = "ThongKeHoaDon.xlsx"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("ThongKe");

                        ws.Cell("A1").Value = "Chỉ tiêu";
                        ws.Cell("B1").Value = "Giá trị";

                        ws.Cell("A2").Value = "Số hóa đơn";
                        ws.Cell("B2").Value = soHD;

                        ws.Cell("A3").Value = "Tổng tiền";
                        ws.Cell("B3").Value = tongTien;

                        ws.Cell("A4").Value = "Tổng VAT";
                        ws.Cell("B4").Value = tongVAT;

                        ws.Cell("A5").Value = "Lợi nhuận";
                        ws.Cell("B5").Value = loiNhuan;

                        // Định dạng
                        ws.Columns().AdjustToContents();
                        ws.Range("A1:B1").Style.Font.Bold = true;

                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void dgvhoadon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
