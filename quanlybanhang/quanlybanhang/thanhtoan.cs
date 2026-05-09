using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using static quanlybanhang.Form1;

namespace quanlybanhang
{
    
    public partial class thanhtoan : Form
    {
        

        private string maHD;
        private string ngayLap;
        private string maKH;
        private string tenKH;
        private decimal tongTien;
        private decimal tienGiam;
        private decimal tienThua;
     
        private decimal tongTienSauGiam => tongTien - tienGiam; // => Tính động
        private string maNV;
        private PrintDocument printDoc = new PrintDocument(); // ✅ Khai báo printDoc
        public DataGridView DgvHoaDon { get; set; }
        private bool daThanhToan = false;

        public thanhtoan(string maHD, string ngayLap, string maKH,
                     string tenKH, string tongTien, string tienGiam,
                     string maNV)
        {
            InitializeComponent();
     
            this.maHD = maHD;
            this.ngayLap = ngayLap;
            this.maKH = maKH;
            this.tenKH = tenKH;
            this.maNV = maNV;
            decimal.TryParse(tienGiam, out this.tienGiam);
            decimal.TryParse(tongTien, out this.tongTien);
            


            lb_mahoadon.Text = maHD;
            lb_ngaylaphd.Text = ngayLap;
            lb_Makh.Text = maKH;
            lb_hotenkh.Text = tenKH;
            lb_tongsotien.Text = this.tongTien.ToString("N0");
            lb_tienthua.Text = "0";
            lb_tiengiam.Text = this.tienGiam.ToString("N0");
            lb_manv.Text = maNV;
            printDoc.PrintPage += PrintDoc_PrintPage;

            printDocument.PrintPage += new PrintPageEventHandler(PrintDoc_PrintPage);
            printPreviewDialog.Document = printDocument;
        }
        
        private void txttienkhachdua_TextChanged(object sender, EventArgs e)
        {
            decimal tienKhachDua = 0;
            if (!decimal.TryParse(txttienkhachdua.Text, out tienKhachDua))
            {
                tienKhachDua = 0;
            }

             tienThua = tienKhachDua - tongTien;


            if (tienThua < 0)
            {
                tienThua = 0;
            }

            lb_tienthua.Text = tienThua.ToString("N0");
        }

        private void btnthanhoanhd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txttienkhachdua.Text, out decimal tienKhachDua))
            {
                MessageBox.Show("Vui lòng nhập số tiền khách đưa hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tienKhachDua < tongTienSauGiam)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ thanh toán.");
                return;
            }


            if (!DateTime.TryParse(ngayLap, out DateTime ngayLapHD))
            {
                MessageBox.Show("Ngày lập hóa đơn không hợp lệ.");
                return;
            }

            string hinhThucThanhToan = "Tiền mặt";

            // Dùng đúng property DgvHoaDon (đã được gán từ uc_BanHang)
            bool ketqua = LuuDonDatHang(maHD, ngayLapHD, maKH, tongTien, hinhThucThanhToan, tienThua,maNV,DgvHoaDon);

            if(ketqua)
{
                MessageBox.Show("Thanh toán thành công và lưu đơn hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Disable nút thanh toán để tránh nhấn lại
                btnthanhoanhd.Enabled = false;
                daThanhToan = true; // ✅ Đã thanh toán => Cho phép in


                return;  // Cho chắc chắn
            }
            else
            {
                MessageBox.Show("Lưu đơn hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool LuuDonDatHang(
        string maHD,
        DateTime ngayLap,
        string maKH,          // có thể rỗng
        decimal tongTien,
        string hinhThucThanhToan,
        decimal tienThua,
        string maNV,             // ←  int
        DataGridView dgv)
        {
            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    /*-------- 1. Xác định MaKhachHang --------*/
                    int maKhachHangInt;
                    if (!int.TryParse(maKH, out maKhachHangInt))
                    {
                        // Không có / sai định dạng → dùng khách lẻ
                        maKhachHangInt = GetOrCreateDefaultCustomerId(conn, tran);
                    }

                    /*-------- 2. Insert DonDatHang --------*/
                    string sqlDon = @"
INSERT INTO DonDatHang (MaDonHang, NgayDat, MaKhachHang, TongTien, TienThua, MaNhanVien)
VALUES (@MaDonHang,@NgayDat,@MaKhachHang,@TongTien,@TienThua,@MaNhanVien)";

                    using (SqlCommand cmd = new SqlCommand(sqlDon, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaDonHang", maHD);
                        cmd.Parameters.AddWithValue("@NgayDat", ngayLap.Date);
                        cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHangInt);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien); // ✔ Đúng tên biến truyền vào

                        cmd.Parameters.AddWithValue("@TienThua", tienThua);
                        cmd.Parameters.AddWithValue("@MaNhanVien", maNV);
                        cmd.ExecuteNonQuery();
                    }

                    /*-------- 3. Insert ChiTietDonHang --------*/
                    foreach (DataGridViewRow r in dgv.Rows)
                    {
                        if (r.IsNewRow) continue;

                        string tenHang = r.Cells["TenHang"]?.Value?.ToString() ?? "Không rõ";

                        if (!int.TryParse(r.Cells["MaHang"]?.Value?.ToString(), out int maHang))
                        {
                            MessageBox.Show($"Mã hàng không hợp lệ ở dòng sản phẩm: {tenHang}");
                            return false;
                        }

                        if (!int.TryParse(r.Cells["MaKichThuoc"]?.Value?.ToString(), out int maKichThuoc))
                        {
                            MessageBox.Show($"Mã kích thước không hợp lệ ở dòng sản phẩm: {tenHang}");
                            return false;
                        }

                        if (!int.TryParse(r.Cells["SoLuong"]?.Value?.ToString(), out int soLuong))
                        {
                            MessageBox.Show($"Số lượng không hợp lệ ở dòng sản phẩm: {tenHang}");
                            return false;
                        }

                        if (!decimal.TryParse(r.Cells["DonGia"]?.Value?.ToString(), out decimal donGia))
                        {
                            MessageBox.Show($"Đơn giá không hợp lệ ở dòng sản phẩm: {tenHang}");
                            return false;
                        }

                        if (!decimal.TryParse(r.Cells["VAT"]?.Value?.ToString(), out decimal vAT))
                        {
                            vAT = 0;
                        }

                        if (!decimal.TryParse(r.Cells["GiaNhapHang"]?.Value?.ToString(), out decimal giaNhapHang))
                        {
                            giaNhapHang = 0;
                        }

                        // 🔧 Tính thanh tiền sau khi đã parse đủ
                        decimal thanhTien = soLuong * donGia * (1 + vAT / 100);

                        // Thêm vào DB như cũ
                        string sqlCT = @"
    INSERT INTO ChiTietDonHang (MaDonHang, MaHang, MaKichThuoc, SoLuong, DonGia, ThanhTien, VAT, GiaNhapHang)
    VALUES (@MaDonHang,@MaHang,@MaKichThuoc,@SoLuong,@DonGia,@ThanhTien,@VAT,@GiaNhapHang)";
                        using (SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@MaDonHang", maHD);
                            cmdCT.Parameters.AddWithValue("@MaHang", maHang);
                            cmdCT.Parameters.AddWithValue("@MaKichThuoc", maKichThuoc);
                            cmdCT.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdCT.Parameters.AddWithValue("@DonGia", donGia);
                            cmdCT.Parameters.AddWithValue("@ThanhTien", thanhTien);
                            cmdCT.Parameters.AddWithValue("@VAT", vAT);
                            cmdCT.Parameters.AddWithValue("@GiaNhapHang", giaNhapHang);
                            cmdCT.ExecuteNonQuery();
                        }
                    }


                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi lưu đơn hàng: " + ex.Message,
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        private int GetOrCreateDefaultCustomerId(SqlConnection cnn, SqlTransaction tran)
        {
            const string phoneDefault = "0000000000";
            // 1. Thử lấy ID đã có
            var cmdGet = new SqlCommand(
                "SELECT MaKhachHang FROM KhachHang WHERE SoDienThoai = @phone", cnn, tran);
            cmdGet.Parameters.AddWithValue("@phone", phoneDefault);
            object idObj = cmdGet.ExecuteScalar();
            if (idObj != null) return Convert.ToInt32(idObj);

            // 2. Chưa có -> chèn mới (sử dụng DEFAULT cho cột khác)
            var cmdIns = new SqlCommand(
                @"INSERT INTO KhachHang (TenKhachHang, SoDienThoai)
          VALUES (N'Khách lẻ', @phone);
          SELECT SCOPE_IDENTITY();", cnn, tran);
            cmdIns.Parameters.AddWithValue("@phone", phoneDefault);
            return Convert.ToInt32(cmdIns.ExecuteScalar());
        }


        private void btnDong_Click(object sender, EventArgs e)
        {
            btnthanhoanhd.Enabled = false;

            lb_mahoadon.Text = string.Empty;
            lb_ngaylaphd.Text = string.Empty;
            lb_Makh.Text = string.Empty;
            lb_hotenkh.Text = string.Empty;
            lb_tongsotien.Text = string.Empty;
            txttienkhachdua.Clear();
            lb_tienthua.Text = string.Empty;

           
            this.Close(); // Đóng form
        }
        private PrintDocument printDocument = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();

        private void btninhoadon_Click(object sender, EventArgs e)
        {
            PrintDialog pd = new PrintDialog();
            pd.Document = printDoc;
            printPreviewDialog.Width = 800;
            printPreviewDialog.Height = 600;
            printPreviewDialog.ShowDialog();
            if (pd.ShowDialog() == DialogResult.OK)
                printDoc.Print();
        }
        public class ChiTietHoaDon
        {
            public string TenSP { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal VAT { get; set; }
         
            public decimal ThanhTien
            {
                get
                {
                    return SoLuong * DonGia * (1 + VAT / 100);
                }
            }
        }
        private List<ChiTietHoaDon> LayChiTietHoaDonTuCSDL(string maDonHang)
        {
            List<ChiTietHoaDon> danhSach = new List<ChiTietHoaDon>();
            string query = @"
SELECT sp.TenHang, ctdh.SoLuong, ctdh.DonGia, ctdh.VAT
FROM ChiTietDonHang ctdh
JOIN MatHang sp ON ctdh.MaHang = sp.MaHang
WHERE ctdh.MaDonHang = @MaDonHang";



            using (SqlConnection conn = new SqlConnection(session.connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaDonHang", maDonHang);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ChiTietHoaDon ct = new ChiTietHoaDon
                        {
                            TenSP = reader["TenHang"].ToString(),
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            VAT = reader["VAT"] != DBNull.Value ? Convert.ToDecimal(reader["VAT"]) : 0
                        };

                        danhSach.Add(ct);
                    }
                }
            }

            return danhSach;
        }
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font font = new Font("Arial", 11);
            Font boldFont = new Font("Arial", 11, FontStyle.Bold);
            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font italicFont = new Font("Arial", 11, FontStyle.Italic);
            float yPos = 20;
            float leftMargin = e.MarginBounds.Left;
            float pageWidth = e.MarginBounds.Width;

            // ==== Căn giữa tiêu đề ====
            string title = "HÓA ĐƠN BÁN HÀNG";
            SizeF titleSize = g.MeasureString(title, titleFont);
            g.DrawString(title, titleFont, Brushes.Black, leftMargin + (pageWidth - titleSize.Width) / 2, yPos);
            yPos += 50;

            // ==== Thông tin hóa đơn ====
            g.DrawString($"Mã HD: {maHD}", font, Brushes.Black, leftMargin, yPos);
            g.DrawString($"Ngày: {ngayLap}", font, Brushes.Black, leftMargin + 300, yPos);
            yPos += 25;
            g.DrawString($"Khách hàng: {tenKH} (Mã: {maKH})", font, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // ==== Tiêu đề bảng ====
            float col1 = leftMargin;        // Tên SP
            float col2 = col1 + 230;        // SL
            float col3 = col2 + 60;         // Đơn giá
            float col4 = col3 + 100;        // Thành tiền

            g.DrawString("Tên SP", boldFont, Brushes.Black, col1, yPos);
            g.DrawString("SL", boldFont, Brushes.Black, col2, yPos);
            g.DrawString("Đơn giá", boldFont, Brushes.Black, col3, yPos);
            g.DrawString("Thành tiền", boldFont, Brushes.Black, col4, yPos);
            yPos += 20;
            g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + pageWidth, yPos);
            yPos += 10;

            // ==== Chi tiết hóa đơn ====
            List<ChiTietHoaDon> danhSach = LayChiTietHoaDonTuCSDL(maHD);
            foreach (var item in danhSach)
            {
                decimal thanhTien = item.ThanhTien;

                // Ô chứa tên sản phẩm (wrap text)
                RectangleF rectTenSP = new RectangleF(col1, yPos, 220, 100); // width=220px
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.Word
                };
                g.DrawString(item.TenSP, font, Brushes.Black, rectTenSP, sf);

                // Đo chiều cao thực tế của tên sản phẩm
                SizeF tenSize = g.MeasureString(item.TenSP, font, 220);
                float rowHeight = Math.Max(22, tenSize.Height);

                // Các cột còn lại
                g.DrawString(item.SoLuong.ToString(), font, Brushes.Black, col2, yPos);
                g.DrawString(item.DonGia.ToString("N0"), font, Brushes.Black, col3, yPos);
                g.DrawString(thanhTien.ToString("N0"), font, Brushes.Black, col4, yPos);

                yPos += rowHeight;

                // VAT nếu có
                if (item.VAT > 0)
                {
                    g.DrawString($"(VAT: {item.VAT}%)", italicFont, Brushes.Gray, col2 + 10, yPos);
                    yPos += 18;
                }
            }

            yPos += 10;
            g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + pageWidth, yPos);
            yPos += 20;

            // ==== Tổng tiền ====
            g.DrawString($"Tiền giảm: {tienGiam:N0} đ", font, Brushes.Black, col3, yPos); yPos += 20;
            g.DrawString($"Tổng tiền: {tongTien:N0} đ", boldFont, Brushes.Black, col3, yPos); yPos += 25;

            // ==== Tiền khách đưa và tiền thừa ====
            if (decimal.TryParse(txttienkhachdua.Text, out decimal tienKhachDua))
            {
                g.DrawString($"Khách đưa: {tienKhachDua:N0} đ", font, Brushes.Black, col3, yPos); yPos += 20;
                decimal tienThua = tienKhachDua - tongTienSauGiam;
                if (tienThua < 0) tienThua = 0;
                g.DrawString($"Tiền thừa: {tienThua:N0} đ", font, Brushes.Black, col3, yPos); yPos += 25;
            }

            // ==== Lời cảm ơn ====
            g.DrawString("Cảm ơn quý khách đã mua hàng!", italicFont, Brushes.Black, leftMargin + (pageWidth / 3), yPos + 10);
        }


        private void thanhtoan_Load(object sender, EventArgs e)
        {

        }

        private void txttienkhachdua_KeyPress(object sender, KeyPressEventArgs e)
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
