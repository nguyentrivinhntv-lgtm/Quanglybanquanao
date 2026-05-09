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
using System.Drawing.Printing;
namespace quanlybanhang
{
    public partial class formthemsanphan : Form
    {
        public string connectionString = @"Data Source=VINH\SQLEXPRESS;Initial Catalog=QUANLYBANHANG;Integrated Security=True;TrustServerCertificate=True";
        private ucKichThuocAo ucKichThuocAo;
        private ucKichThuocQuan ucKichThuocQuan;
        private int maPhieuNhap = 0;
        private string maNhanVien;
        private uckichthuocaosua uckichthuocaosua;
        private uckichthuocquansua uckichthuocquansua;
        private PrintDocument printDocument = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();

        public class KichThuoc
        {
            public int MaKichThuoc { get; set; }
            public string TenKichThuoc { get; set; }
        }

        private DataTable dtMatHang;
        public formthemsanphan(string maNhanVienDangNhap)
        {
            InitializeComponent();
            this.FormClosing += Formthemsanphan_FormClosing;

            cboLoaiHang.Items.Clear();
  
            cboLoaiHang.Items.Add("Áo");
            cboLoaiHang.Items.Add("Quần");
            this.Text = "GALAXYSHOP - Thêm sản phẩm";
         

            // Chọn mặc định 1 item (ví dụ "Áo") để sự kiện SelectedIndexChanged có thể chạy
            if (cboLoaiHang.Items.Count > 0)
                cboLoaiHang.SelectedIndex = 0;
            maNhanVien = maNhanVienDangNhap;
            LoadMatHang();
    
        }
        private void LoadNhaCungCap()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT MaNCC, TenNCC FROM NhaCungCap", conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboNhaCungCap.DataSource = dt;
                cboNhaCungCap.DisplayMember = "TenNCC";
                cboNhaCungCap.ValueMember = "MaNCC";
            }
        }
        private List<KichThuoc> LayKichThuocTheoLoai(int maLoai)
        {
            List<KichThuoc> ds = new List<KichThuoc>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = (maLoai == 1)
                    ? "SELECT * FROM KichThuoc WHERE MaKichThuoc BETWEEN 1 AND 6"
                    : "SELECT * FROM KichThuoc WHERE MaKichThuoc BETWEEN 7 AND 15";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    ds.Add(new KichThuoc()
                    {
                        MaKichThuoc = rd.GetInt32(0),
                        TenKichThuoc = rd.GetString(1)
                    });
                }
            }
            return ds;
        }


        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiHang.SelectedItem == null)
                return;

            int maLoai = Convert.ToInt32(cboLoaiHang.SelectedValue);
            List<KichThuoc> danhSach = LayKichThuocTheoLoai(maLoai);

            flowPanelKichThuoc.Controls.Clear();
            if (maLoai == 1) // 1 = Áo
            {
                ucKichThuocAo = new ucKichThuocAo();
                ucKichThuocAo.Size = flowPanelKichThuoc.ClientSize;
                flowPanelKichThuoc.Controls.Add(ucKichThuocAo);
            }
            else // 2 = Quần
            {
                ucKichThuocQuan = new ucKichThuocQuan();
                ucKichThuocQuan.Size = flowPanelKichThuoc.ClientSize;
                flowPanelKichThuoc.Controls.Add(ucKichThuocQuan);
            }
        }
     

        private void formthemsanphan_Load(object sender, EventArgs e)
        {
            LoadNhaCungCap();
            LoadLoaiHang();
            Xoa();




        }
        private void LoadLoaiHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT MaLoai, TenLoai FROM LoaiHang", conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboLoaiHang.DisplayMember = "TenLoai";
                cboLoaiHang.ValueMember = "MaLoai";
                cboLoaiHang.DataSource = dt;

                if (cboLoaiHang.Items.Count > 0)
                    cboLoaiHang.SelectedIndex = 0;
            }
        }
        private void Xoa()
        {
            cbomatHang.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (maPhieuNhap == 0)
            {
                MessageBox.Show("Bạn cần tạo phiếu nhập trước khi lưu sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // không thực hiện tiếp
            }

            Dictionary<string, int> dsKichThuoc;

            bool laMatHangMoi = (cbomatHang.SelectedItem == null || cbomatHang.SelectedValue == null);

            if (laMatHangMoi)
            {
                // Thêm mới → lấy từ uckichthuocao / quần
                if (cboLoaiHang.Text == "Áo" && ucKichThuocAo != null)
                    dsKichThuoc = ucKichThuocAo.LaySoLuongKichThuoc();
                else if (ucKichThuocQuan != null)
                    dsKichThuoc = ucKichThuocQuan.LaySoLuongKichThuoc();
                else
                    dsKichThuoc = new Dictionary<string, int>();
            }
            else
            {
                // Cũ → lấy từ uckichthuocaosua / quansua
                if (cboLoaiHang.Text == "Áo" && ucKichThuocAo != null)
                    dsKichThuoc = ucKichThuocAo.LaySoLuongKichThuoc();
                else if (ucKichThuocQuan != null)
                    dsKichThuoc = ucKichThuocQuan.LaySoLuongKichThuoc();
                else
                    dsKichThuoc = new Dictionary<string, int>();
            }

            int maMH = -1;
 

            string tenHang = txtTenHang.Text;
            string dvt = txtDonViTinh.Text;
            decimal giaNhap = decimal.Parse(txtGianhap.Text);
            decimal vat = numVAT.Value;
            decimal giaBan = decimal.Parse(txtGiaBan.Text);
            string hinhAnh = Path.GetFileName(txtHinhAnh.Tag?.ToString() ?? "");
            int maNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue);
            int maLoai = Convert.ToInt32(cboLoaiHang.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (!laMatHangMoi)
                        {
                            // Mặt hàng cũ
                            maMH = Convert.ToInt32(cbomatHang.SelectedValue);
                        }
                        else
                        {
                            // Thêm mặt hàng mới
                            using (SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO MatHang(TenHang, DonViTinh, GiaNhapHang, VAT, DonGia, HinhAnh, MaNCC, MaLoai)
                        VALUES (@Ten, @DVT, @GiaNhapHang, @VAT, @DonGia, @Anh, @MaNCC, @MaLoai);
                        SELECT SCOPE_IDENTITY()", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ten", tenHang);
                                cmd.Parameters.AddWithValue("@DVT", dvt);
                                cmd.Parameters.AddWithValue("@GiaNhapHang", giaNhap);
                                cmd.Parameters.AddWithValue("@VAT", vat);
                                cmd.Parameters.AddWithValue("@DonGia", giaBan);
                                cmd.Parameters.AddWithValue("@Anh", hinhAnh);
                                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                                cmd.Parameters.AddWithValue("@MaLoai", maLoai);

                                maMH = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }

                        foreach (var item in dsKichThuoc)
                        {
                            int maKT = LayMaKichThuocTuTen(item.Key);

                            if (!laMatHangMoi)
                            {
                                // Mặt hàng cũ: cập nhật hoặc thêm số lượng
                                using (SqlCommand cmdKT = new SqlCommand(@"
IF EXISTS (SELECT * FROM MatHang_KichThuoc WHERE MaHang = @MaMH AND MaKichThuoc = @MaKT)
    UPDATE MatHang_KichThuoc SET SoLuong = SoLuong + @SL WHERE MaHang = @MaMH AND MaKichThuoc = @MaKT
ELSE
    INSERT INTO MatHang_KichThuoc (MaHang, MaKichThuoc, SoLuong) VALUES (@MaMH, @MaKT, @SL)", conn, tran))
                                {
                                    cmdKT.Parameters.AddWithValue("@MaMH", maMH);
                                    cmdKT.Parameters.AddWithValue("@MaKT", maKT);
                                    cmdKT.Parameters.AddWithValue("@SL", item.Value);
                                    cmdKT.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Mặt hàng mới: luôn insert
                                using (SqlCommand cmdKT = new SqlCommand(@"INSERT INTO MatHang_KichThuoc(MaHang, MaKichThuoc, SoLuong)
                            VALUES (@MaMH, @MaKT, @SL)", conn, tran))
                                {
                                    cmdKT.Parameters.AddWithValue("@MaMH", maMH);
                                    cmdKT.Parameters.AddWithValue("@MaKT", maKT);
                                    cmdKT.Parameters.AddWithValue("@SL", item.Value);
                                    cmdKT.ExecuteNonQuery();
                                }
                            }

                            // Thêm vào ChiTietPhieuNhap
                            using (SqlCommand cmdCTPN = new SqlCommand(@"INSERT INTO ChiTietPhieuNhap 
                        (MaPhieuNhap, MaHang, MaKichThuoc, SoLuong, DonGiaNhap)
                        VALUES (@MaPhieu, @MaHang, @MaKichThuoc, @SL, @Gia)", conn, tran))
                            {
                                cmdCTPN.Parameters.AddWithValue("@MaPhieu", maPhieuNhap);
                                cmdCTPN.Parameters.AddWithValue("@MaHang", maMH);
                                cmdCTPN.Parameters.AddWithValue("@MaKichThuoc", maKT);
                                cmdCTPN.Parameters.AddWithValue("@SL", item.Value);
                                cmdCTPN.Parameters.AddWithValue("@Gia", giaNhap);
                                cmdCTPN.ExecuteNonQuery();
                            }
                        }

                        // Lưu ảnh (nếu là mặt hàng mới)
                        if (laMatHangMoi)
                        {
                            string savePath = Application.StartupPath + @"\AnhSanPham\" + hinhAnh;
                            if (!File.Exists(savePath) && !string.IsNullOrEmpty(hinhAnh))
                                File.Copy(txtHinhAnh.Tag.ToString(), savePath, true);
                        }

                        tran.Commit();

                        if (laMatHangMoi)
                        {
                            MessageBox.Show("Thêm mặt hàng mới thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Đã thêm kích thước và chi tiết phiếu nhập!");
                        }

                        HienThiChiTietPhieu(maPhieuNhap);

                        if (laMatHangMoi)
                        {
                            // Reset form
                            txtTenHang.Clear();
                            txtDonViTinh.Clear();
                            txtGiaBan.Clear();
                            txtGianhap.Clear();
                            picHinhAnh.Image = null;
                            txtHinhAnh.Text = "";
                            txtHinhAnh.Tag = null;
                        }
                        else
                        {
                            txtTenHang.Clear();
                            txtDonViTinh.Clear();
                            txtGiaBan.Clear();
                            txtGianhap.Clear();
                            picHinhAnh.Image = null;
                            txtHinhAnh.Text = "";
                            txtHinhAnh.Tag = null;
                          
                        }
                       
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lỗi khi thêm mặt hàng: " + ex.Message);
                    }
                }
            }
        }
        private void HienThiChiTietPhieu(int maPhieu)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Câu truy vấn giữ nguyên tên cột gốc
                string query = @"
SELECT 
    ctpn.MaPhieuNhap, 
    mh.TenHang, 
    kt.TenKichThuoc,  
    ctpn.SoLuong, 
    ctpn.DonGiaNhap, 
    pn.NgayNhap
FROM ChiTietPhieuNhap ctpn
JOIN MatHang mh ON ctpn.MaHang = mh.MaHang
JOIN PhieuNhap pn ON pn.MaPhieuNhap = ctpn.MaPhieuNhap
JOIN KichThuoc kt ON ctpn.MaKichThuoc = kt.MaKichThuoc
WHERE ctpn.MaPhieuNhap = @MaPhieuNhap";

                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@MaPhieuNhap", maPhieu);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    

                    dgvPhieu.DataSource = dt;

                    // Cho phép chỉnh sửa
                    dgvPhieu.ReadOnly = false;

                    // Cho phép sửa số lượng và đơn giá
                    dgvPhieu.Columns["SoLuong"].ReadOnly = false;
                    dgvPhieu.Columns["DonGiaNhap"].ReadOnly = false;

                    // Đặt tiêu đề tiếng Việt
                    dgvPhieu.Columns["MaPhieuNhap"].HeaderText = "Mã phiếu";
                    dgvPhieu.Columns["TenHang"].HeaderText = "Tên hàng";
                    dgvPhieu.Columns["TenKichThuoc"].HeaderText = "Kích thước";
                    dgvPhieu.Columns["SoLuong"].HeaderText = "Số lượng";
                    dgvPhieu.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
                    dgvPhieu.Columns["NgayNhap"].HeaderText = "Ngày nhập";

                    // Khóa chỉnh sửa các cột còn lại
                    dgvPhieu.Columns["MaPhieuNhap"].ReadOnly = true;
                    dgvPhieu.Columns["TenHang"].ReadOnly = true;
                    dgvPhieu.Columns["TenKichThuoc"].ReadOnly = true;
                    dgvPhieu.Columns["NgayNhap"].ReadOnly = true;
                }

                // Lấy trạng thái phiếu
                string queryTrangThai = "SELECT TrangThai FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieu";
                using (SqlCommand cmd = new SqlCommand(queryTrangThai, conn))
                {
                    cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string trangThai = result.ToString();
                        lblTrangThai.Text = $"Trạng thái: {trangThai}";

                        // Tô màu theo trạng thái
                        switch (trangThai)
                        {
                            case "Chưa xác nhận":
                                lblTrangThai.ForeColor = Color.Orange;
                                break;
                            case "Đã xác nhận":
                                lblTrangThai.ForeColor = Color.Green;
                                break;
                            case "Đã hủy":
                                lblTrangThai.ForeColor = Color.Red;
                                break;
                            default:
                                lblTrangThai.ForeColor = Color.Black;
                                break;
                        }
                    }
                }
            }
        }




        private void HienThiThongTinNhaCungCap(int maNCC)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TenNCC, SoDienThoai FROM NhaCungCap WHERE MaNCC = @MaNCC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblNhaCungCap.Text = "Nhà cung cấp: " + reader["TenNCC"].ToString();
                            lblSDTNCC.Text = "SĐT: " + reader["SoDienThoai"].ToString();
                        }
                        else
                        {
                            lblNhaCungCap.Text = "Nhà cung cấp: ---";
                            lblSDTNCC.Text = "SĐT: ---";
                        }
                    }
                }
            }
        }




        private int LayMaKichThuocTuTen(string tenKT)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT MaKichThuoc FROM KichThuoc WHERE TenKichThuoc = @Ten", conn);
                cmd.Parameters.AddWithValue("@Ten", tenKT);
                var result = cmd.ExecuteScalar();
                return (result != null) ? Convert.ToInt32(result) : 0;
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Chọn ảnh sản phẩm";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;
                picHinhAnh.Image = Image.FromFile(imagePath);   // Hiển thị ảnh
                txtHinhAnh.Text = imagePath;                    // Hiển thị đường dẫn
                txtHinhAnh.Tag = imagePath;                     // Gán vào Tag để sử dụng khi lưu
            }

        }
        private bool daXacNhan = true;
        private void btntaophieu_Click(object sender, EventArgs e)
        {
            daXacNhan = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                int maNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue); // ✅ Lấy mã nhà cung cấp

                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO PhieuNhap (NgayNhap, MaNCC, GhiChu, MaNhanVien)
            VALUES (@NgayNhap, @MaNCC, @GhiChu, @MaNhanVien); 
            SELECT SCOPE_IDENTITY()", conn);

                cmd.Parameters.AddWithValue("@NgayNhap", DateTime.Now);
                cmd.Parameters.AddWithValue("@MaNCC", maNCC); // Sử dụng biến maNCC đã khai báo
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

                maPhieuNhap = Convert.ToInt32(cmd.ExecuteScalar());

                MessageBox.Show("Đã tạo phiếu nhập. Mã phiếu: " + maPhieuNhap);

                // ✅ Gọi hàm hiển thị thông tin nhà cung cấp
                HienThiThongTinNhaCungCap(maNCC);
            }
        }

     

        private void cbomatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
           

            if (cbomatHang.SelectedValue == null || cbomatHang.SelectedValue is DataRowView)
                return;

            int maHang = Convert.ToInt32(cbomatHang.SelectedValue);


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Lấy thông tin cơ bản mặt hàng
                string query = @"
            SELECT TenHang, DonViTinh, GiaNhapHang, DonGia, VAT, HinhAnh, MaLoai
            FROM MatHang
            WHERE MaHang = @MaHang";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHang", maHang);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtTenHang.Text = reader["TenHang"].ToString();
                            txtDonViTinh.Text = reader["DonViTinh"].ToString();
                            txtGianhap.Text = reader["GiaNhapHang"].ToString();
                            txtGiaBan.Text = reader["DonGia"].ToString();
                            numVAT.Value = Convert.ToDecimal(reader["VAT"]);
                            cboLoaiHang.SelectedValue = reader["MaLoai"];

                            string fileAnh = reader["HinhAnh"].ToString();
                            string pathAnh = Path.Combine(Application.StartupPath, "AnhSanPham", fileAnh);

                            if (File.Exists(pathAnh))
                                picHinhAnh.Image = Image.FromFile(pathAnh);
                            else
                                picHinhAnh.Image = null;

                            txtHinhAnh.Tag = pathAnh;
                        }
                    }
                }

                // Gọi hàm load kích thước (ở dưới)
 
                // Sau khi load chi tiết mặt hàng:
     

            }

        }

        private void LoadMatHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaHang, TenHang FROM MatHang";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    dtMatHang = new DataTable();
                    adapter.Fill(dtMatHang);

                    cbomatHang.DataSource = dtMatHang;
                    cbomatHang.DisplayMember = "TenHang";
                    cbomatHang.ValueMember = "MaHang";
                }
            }
        }

        private void Formthemsanphan_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!daXacNhan)
            {
                MessageBox.Show(
                    "Bạn chưa xác nhận phiếu. Vui lòng xác nhận trước khi thoát!",
                    "Không thể đóng form",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                e.Cancel = true; // Không cho đóng form
            }
        }


        private void btnxacnhan_Click(object sender, EventArgs e)
        {
            if (maPhieuNhap == 0)
            {
                MessageBox.Show("Chưa có phiếu để xác nhận.");
                return;
            }
            daXacNhan = true;
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvPhieu.Rows)
            {
                if (row.Cells["SoLuong"].Value != null && row.Cells["DonGiaNhap"].Value != null)
                {
                    int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal gia = Convert.ToDecimal(row.Cells["DonGiaNhap"].Value);
                    tongTien += sl * gia;
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE PhieuNhap SET TrangThai = N'Đã xác nhận', TongTien = @TongTien WHERE MaPhieuNhap = @MaPhieu";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TongTien", tongTien);
                    cmd.Parameters.AddWithValue("@MaPhieu", maPhieuNhap);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Phiếu đã được xác nhận với tổng tiền: " + tongTien.ToString("N0") + " VND");

            // ✅ Cập nhật trạng thái cho label
           lblTrangThai.Text = "Đã xác nhận";
            lblTrangThai.ForeColor = Color.Green; // Cho nổi bật

        }

        private void btnhuyphieu_Click(object sender, EventArgs e)
        {
            if (maPhieuNhap == 0)
            {
                MessageBox.Show("Chưa có phiếu để hủy.");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy phiếu này? Số lượng sẽ được trừ lại.", "Xác nhận hủy phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Tạo danh sách lưu thông tin cần cập nhật
                            List<(int MaHang, int MaKichThuoc, int SoLuong)> danhSachTru = new List<(int, int, int)>();

                            string truyVanChiTiet = @"
                        SELECT MaHang, MaKichThuoc, SoLuong 
                        FROM ChiTietPhieuNhap 
                        WHERE MaPhieuNhap = @MaPhieuNhap";

                            using (SqlCommand cmdCT = new SqlCommand(truyVanChiTiet, conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                                using (SqlDataReader reader = cmdCT.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        int maHang = (int)reader["MaHang"];
                                        int maKT = (int)reader["MaKichThuoc"];
                                        int soLuong = (int)reader["SoLuong"];
                                        danhSachTru.Add((maHang, maKT, soLuong));
                                    }
                                } // reader đã được đóng ở đây
                            }

                            // 2. Trừ số lượng trong MatHang_KichThuoc
                            foreach (var item in danhSachTru)
                            {
                                using (SqlCommand cmdTru = new SqlCommand(@"
                            UPDATE MatHang_KichThuoc 
                            SET SoLuong = SoLuong - @SL 
                            WHERE MaHang = @MaHang AND MaKichThuoc = @MaKT", conn, tran))
                                {
                                    cmdTru.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmdTru.Parameters.AddWithValue("@MaHang", item.MaHang);
                                    cmdTru.Parameters.AddWithValue("@MaKT", item.MaKichThuoc);
                                    cmdTru.ExecuteNonQuery();
                                }
                            }

                            // 3. Cập nhật trạng thái phiếu
                            using (SqlCommand cmdHuy = new SqlCommand(@"
                        UPDATE PhieuNhap SET TrangThai = N'Đã hủy' 
                        WHERE MaPhieuNhap = @MaPhieuNhap", conn, tran))
                            {
                                cmdHuy.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                                cmdHuy.ExecuteNonQuery();
                            }

                            tran.Commit();
                            MessageBox.Show("Phiếu đã được hủy và số lượng đã được trừ lại.");

                            HienThiChiTietPhieu(maPhieuNhap); // Refresh lại grid
                            ClearForm();
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            MessageBox.Show("Lỗi khi hủy phiếu: " + ex.Message);
                        }
                    }
                }
            }
        }
        private void ClearForm()
        {
      
            lblTrangThai.Text = "";

            dgvPhieu.DataSource = null;
            dgvPhieu.Rows.Clear();
            dgvPhieu.Refresh();


            maPhieuNhap = 0; // Đặt lại mã phiếu đang chọn
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow != null)
            {
                // Lấy thông tin chi tiết dòng đang chọn
                int maPhieu = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaPhieuNhap"].Value);
                string tenHang = dgvPhieu.CurrentRow.Cells["TenHang"].Value.ToString();
                string tenKichThuoc = dgvPhieu.CurrentRow.Cells["TenKichThuoc"].Value.ToString();

                // Lấy mã hàng và mã kích thước
                int maHang = LayMaMatHangTuTen(tenHang);
                int maKT = LayMaKichThuocTuTenn(tenKichThuoc);

                // Hỏi xác nhận
                DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa dòng: {tenHang} - Size {tenKichThuoc}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction tran = conn.BeginTransaction();
                        try
                        {
                            // 1. Trừ lại số lượng trong bảng MatHang_KichThuoc
                            using (SqlCommand cmdUpdate = new SqlCommand(@"
                        UPDATE MatHang_KichThuoc
                        SET SoLuong = SoLuong - (
                            SELECT SoLuong 
                            FROM ChiTietPhieuNhap 
                            WHERE MaPhieuNhap = @MaPhieu AND MaHang = @MaHang AND MaKichThuoc = @MaKT
                        )
                        WHERE MaHang = @MaHang AND MaKichThuoc = @MaKT", conn, tran))
                            {
                                cmdUpdate.Parameters.AddWithValue("@MaPhieu", maPhieu);
                                cmdUpdate.Parameters.AddWithValue("@MaHang", maHang);
                                cmdUpdate.Parameters.AddWithValue("@MaKT", maKT);
                                cmdUpdate.ExecuteNonQuery();
                            }

                            // 2. Xóa khỏi bảng ChiTietPhieuNhap
                            using (SqlCommand cmd = new SqlCommand(@"DELETE FROM ChiTietPhieuNhap 
                            WHERE MaPhieuNhap = @MaPhieu AND MaHang = @MaHang AND MaKichThuoc = @MaKT", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                                cmd.Parameters.AddWithValue("@MaHang", maHang);
                                cmd.Parameters.AddWithValue("@MaKT", maKT);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            MessageBox.Show("Xóa dòng thành công!");

                            // Load lại chi tiết phiếu
                            HienThiChiTietPhieu(maPhieu);
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            MessageBox.Show("Lỗi xóa dòng: " + ex.Message);
                        }
                    }
                }
            }

        }
        private int LayMaMatHangTuTen(string tenHang)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaHang FROM MatHang WHERE TenHang = @TenHang";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenHang", tenHang);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        private int LayMaKichThuocTuTenn(string tenKT)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaKichThuoc FROM KichThuoc WHERE TenKichThuoc = @TenKT";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenKT", tenKT);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvPhieu_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && (dgvPhieu.Columns[e.ColumnIndex].Name == "SoLuong" || dgvPhieu.Columns[e.ColumnIndex].Name == "DonGiaNhap"))
            {
                try
                {
                    DataGridViewRow row = dgvPhieu.Rows[e.RowIndex];

                    int maPhieu = Convert.ToInt32(row.Cells["MaPhieuNhap"].Value);
                    string tenHang = row.Cells["TenHang"].Value.ToString();
                    string tenKichThuoc = row.Cells["TenKichThuoc"].Value.ToString();
                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["DonGiaNhap"].Value);

                    int maHang = LayMaMatHangTuTen(tenHang);
                    int maKT = LayMaKichThuocTuTen(tenKichThuoc);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction tran = conn.BeginTransaction();

                        string query = @"UPDATE ChiTietPhieuNhap 
                                 SET SoLuong = @SL, DonGiaNhap = @DonGia 
                                 WHERE MaPhieuNhap = @MaPhieu AND MaHang = @MaHang AND MaKichThuoc = @MaKT";

                        using (SqlCommand cmd = new SqlCommand(query, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SL", soLuong);
                            cmd.Parameters.AddWithValue("@DonGia", donGia);
                            cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                            cmd.Parameters.AddWithValue("@MaHang", maHang);
                            cmd.Parameters.AddWithValue("@MaKT", maKT);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                }
            }
        }

        private void dgvPhieu_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPhieu.IsCurrentCellDirty)
            {
                dgvPhieu.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btninphieu_Click(object sender, EventArgs e)
        {
            printDocument.PrintPage += PrintDocument_PrintPage;
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog(); // Xem trước
                                             // printDocument.Print(); // Nếu muốn in trực tiếp luôn không cần xem
        }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontHeader = new Font("Arial", 14, FontStyle.Bold);
            Font font = new Font("Arial", 11);
            Font fontBold = new Font("Arial", 11, FontStyle.Bold);
            Brush brush = Brushes.Black;

            float y = 100;

            // ======== TIÊU ĐỀ ========
            g.DrawString("PHIẾU NHẬP HÀNG", fontHeader, brush, 300, y);
            y += 40;
            g.DrawString(lblNhaCungCap.Text, font, brush, 50, y);
            y += 25;
            g.DrawString(lblSDTNCC.Text, font, brush, 50, y);
            y += 25;
            g.DrawString(lblTrangThai.Text, font, brush, 50, y);
            y += 40;

            // ======== MÃ PHIẾU + NGÀY NHẬP ========
            if (dgvPhieu.Rows.Count > 0)
            {
                var row = dgvPhieu.Rows[0];
                string maPhieu = row.Cells["MaPhieuNhap"].Value?.ToString();
                DateTime ngayNhap = Convert.ToDateTime(row.Cells["NgayNhap"].Value);

                g.DrawString("Mã phiếu: " + maPhieu, font, brush, 50, y);
                y += 25;
                g.DrawString("Ngày nhập: " + ngayNhap.ToString("dd/MM/yyyy"), font, brush, 50, y);
                y += 25;
            }

            // ======== TIÊU ĐỀ CÁC CỘT ========
            g.DrawString("Tên hàng", fontBold, brush, 50, y);
            g.DrawString("Kích thước", fontBold, brush, 200, y);
            g.DrawString("Số lượng", fontBold, brush, 350, y);
            g.DrawString("Đơn giá", fontBold, brush, 450, y);
            g.DrawString("Thành tiền", fontBold, brush, 550, y);
            y += 25;

            // ======== IN DỮ LIỆU ========
            foreach (DataGridViewRow row in dgvPhieu.Rows)
            {
                if (row.IsNewRow) continue;

                string tenHang = row.Cells["TenHang"].Value?.ToString();
                string kichThuoc = row.Cells["TenKichThuoc"].Value?.ToString();
                string soLuong = row.Cells["SoLuong"].Value?.ToString();
                string donGia = row.Cells["DonGiaNhap"].Value?.ToString();
                decimal thanhTien = 0;

                if (decimal.TryParse(soLuong, out decimal sl) && decimal.TryParse(donGia, out decimal gia))
                    thanhTien = sl * gia;

                // Vẽ tên hàng trong ô (tự xuống dòng)
                RectangleF rectTenHang = new RectangleF(50, y, 140, 100); // width=140, height tạm để đo
                StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.Word
                };
                g.DrawString(tenHang, font, brush, rectTenHang, format);

                // Đo chiều cao thực tế của tên hàng
                SizeF textSize = g.MeasureString(tenHang, font, 140);
                float rowHeight = Math.Max(25, textSize.Height);

                // In các cột còn lại
                g.DrawString(kichThuoc, font, brush, 200, y);
                g.DrawString(soLuong, font, brush, 350, y);
                g.DrawString(donGia, font, brush, 450, y);
                g.DrawString(thanhTien.ToString("N0"), font, brush, 550, y);

                // Xuống dòng theo chiều cao lớn nhất
                y += rowHeight;
            }

            // ======== TỔNG TIỀN ========
            y += 20;
            decimal tongTien = TinhTongTienTuGrid();
            g.DrawString("Tổng tiền: " + tongTien.ToString("N0") + " VND", fontBold, Brushes.Black, 450, y);
        }

        private decimal TinhTongTienTuGrid()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvPhieu.Rows)
            {
                if (row.IsNewRow) continue;

                object soLuongObj = row.Cells["SoLuong"].Value;
                object donGiaObj = row.Cells["DonGiaNhap"].Value;

                if (soLuongObj != null && donGiaObj != null &&
                    decimal.TryParse(soLuongObj.ToString(), out decimal soLuong) &&
                    decimal.TryParse(donGiaObj.ToString(), out decimal donGia))
                {
                    tongTien += soLuong * donGia;
                }
            }

            return tongTien;
        }

        private void txtTimKiemMatHang_TextChanged(object sender, EventArgs e)
        {
            if (dtMatHang == null) return;

            string filter = txtTimKiemMatHang.Text.Trim().Replace("'", "''"); // Escape single quotes

            if (string.IsNullOrEmpty(filter))
            {
                cbomatHang.DataSource = dtMatHang;
            }
            else
            {
                DataView dv = dtMatHang.DefaultView;
                dv.RowFilter = $"TenHang LIKE '%{filter}%'";
                cbomatHang.DataSource = dv.ToTable();
            }
            cbomatHang.DroppedDown = true;
            cbomatHang.SelectionStart = cbomatHang.Text.Length;
            cbomatHang.SelectionLength = 0;
        }

        private void txtMaHang_TextChanged(object sender, EventArgs e)
{
    if (dtMatHang == null) return;

    string filter = txtMaHang.Text.Trim().Replace("'", "''"); // Escape single quotes

    if (string.IsNullOrEmpty(filter))
    {
        cbomatHang.DataSource = dtMatHang;
    }
    else
    {
        DataView dv = dtMatHang.DefaultView;
        dv.RowFilter = $"Convert(MaHang, 'System.String') LIKE '%{filter}%'";
        cbomatHang.DataSource = dv.ToTable();
    }
    cbomatHang.DroppedDown = true;
    cbomatHang.SelectionStart = cbomatHang.Text.Length;
    cbomatHang.SelectionLength = 0;
}
    }

}
