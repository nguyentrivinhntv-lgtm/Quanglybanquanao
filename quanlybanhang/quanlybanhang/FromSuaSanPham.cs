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
    public partial class FromSuaSanPham : Form
    {
       
        private int maHangSua;
        private int maNCCDuocChon = -1;

        // BỔ SUNG: Khai báo các user control kích thước
        private uckichthuocaosua uckichthuocaosua;
        private uckichthuocquansua uckichthuocquansua;
        public FromSuaSanPham(int maHang)
        {
            InitializeComponent();
            this.Text = "GALAXYSHOP - Sửa sản phẩm";
       
            maHangSua = maHang;
            LoadLoaiHang();
            LoadNhaCungCap();
            LoadThongTinSanPham();

            cboLoaiHang.SelectedIndexChanged += cboLoaiHang_SelectedIndexChanged;
        }
        private void LoadThongTinSanPham()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(session.connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM MatHang WHERE MaHang = @MaHang", conn);
                    cmd.Parameters.AddWithValue("@MaHang", maHangSua);
                    SqlDataReader rd = cmd.ExecuteReader();
                    if (rd.Read())
                    {
                        txtTenHang.Text = rd["TenHang"].ToString();
                        cmbdongia.Text = rd["DonViTinh"].ToString();
                        txtGiaNhap.Text = rd["GiaNhapHang"].ToString();
                        txtGiaBan.Text = rd["DonGia"].ToString();
                        numVAT.Value = Convert.ToDecimal(rd["VAT"]);
                        maNCCDuocChon = Convert.ToInt32(rd["MaNCC"]);
                        int maLoaiHang = Convert.ToInt32(rd["MaLoai"]);

                        cboLoaiHang.SelectedValue = maLoaiHang;

                        txtHinhAnh.Text = "Ảnh lưu trong CSDL";

                        if (rd["HinhAnh"] != DBNull.Value)
                        {
                            hinhAnhBytes = (byte[])rd["HinhAnh"];
                            using (MemoryStream ms = new MemoryStream(hinhAnhBytes))
                            {
                                picHinhAnh.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picHinhAnh.Image = null;
                            hinhAnhBytes = null;
                        }
                    }
                }

                LoadNhaCungCap();
            }
              catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đặt lại mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
        }



        private byte[] hinhAnhBytes = null;

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tenHang = txtTenHang.Text;
            string dvt = cmbdongia.Text;
            string giaNhap = txtGiaNhap.Text;
            decimal vat = numVAT.Value;
            decimal giaBan = decimal.Parse(txtGiaBan.Text);
            int maNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue);
            int maLoai = Convert.ToInt32(cboLoaiHang.SelectedValue);

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand(@"UPDATE MatHang SET TenHang = @Ten, DonViTinh = @DVT,
                GiaNhapHang = @GiaNhap, VAT = @VAT, DonGia = @GiaBan, HinhAnh = @Anh,
                MaNCC = @NCC, MaLoai = @MaLoai
                WHERE MaHang = @MaMH", conn, tran);

                    cmd.Parameters.AddWithValue("@Ten", tenHang);
                    cmd.Parameters.AddWithValue("@DVT", dvt);
                    cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                    cmd.Parameters.AddWithValue("@VAT", vat);
                    cmd.Parameters.AddWithValue("@GiaBan", giaBan);

                    // Nếu ảnh chưa chọn, vẫn giữ ảnh cũ trong DB (hoặc bạn có thể xử lý khác)
                    if (hinhAnhBytes != null)
                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = hinhAnhBytes;
                    else
                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = DBNull.Value;

                    cmd.Parameters.AddWithValue("@NCC", maNCC);
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                    cmd.Parameters.AddWithValue("@MaMH", maHangSua);
                    cmd.ExecuteNonQuery();

                    // Xóa kích thước cũ
                    SqlCommand cmdDel = new SqlCommand("DELETE FROM MatHang_KichThuoc WHERE MaHang = @MaMH", conn, tran);
                    cmdDel.Parameters.AddWithValue("@MaMH", maHangSua);
                    cmdDel.ExecuteNonQuery();

                    Dictionary<string, int> dsKichThuoc;
                    if (maLoai == 1 && uckichthuocaosua != null)
                        dsKichThuoc = uckichthuocaosua.LaySoLuongKichThuoc();
                    else if (maLoai == 2 && uckichthuocquansua != null)
                        dsKichThuoc = uckichthuocquansua.LaySoLuongKichThuoc();
                    else
                        dsKichThuoc = new Dictionary<string, int>();

                    foreach (var item in dsKichThuoc)
                    {
                        int maKT = LayMaKichThuocTuTen(item.Key);
                        SqlCommand cmdKT = new SqlCommand(@"INSERT INTO MatHang_KichThuoc(MaHang, MaKichThuoc, SoLuong)
                               VALUES (@MaMH, @MaKT, @SL)", conn, tran);
                        cmdKT.Parameters.AddWithValue("@MaMH", maHangSua);
                        cmdKT.Parameters.AddWithValue("@MaKT", maKT);
                        cmdKT.Parameters.AddWithValue("@SL", item.Value);
                        cmdKT.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Sửa sản phẩm thành công!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi sửa sản phẩm: " + ex.Message);
                }
            }
        }
        private void LoadNhaCungCap()
        {
            try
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

                    if (maNCCDuocChon != -1)
                        cboNhaCungCap.SelectedValue = maNCCDuocChon;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load nhà cung cấp: " + ex.Message);
            }
        }



       private int LayMaKichThuocTuTen(string tenKT)
{
    Dictionary<string, int> map = new Dictionary<string, int>()
    {
        // Kích thước áo
        {"S", 1}, {"M", 2}, {"L", 3}, {"XL", 4}, {"XXL", 5}, {"XXXL", 6},

        // Kích thước quần / giày (ví dụ mã: 7–16)
        {"36", 7}, {"37", 8}, {"38", 9}, {"39", 10}, {"40", 11},
        {"41", 12}, {"42", 13}, {"43", 14}, {"44", 15}, {"45", 16}
    };

    return map.ContainsKey(tenKT) ? map[tenKT] : 0;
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

            // Sau khi load xong loại hàng mới load sản phẩm
            LoadThongTinSanPham();
        }

        

        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiHang.SelectedItem is DataRowView row)
            {
                int maLoaiHang = Convert.ToInt32(row["MaLoai"]);

                flowPanelKichThuoc.Controls.Clear(); // Xóa user control cũ

                if (maLoaiHang == 1) // Áo
                {
                    uckichthuocaosua = new uckichthuocaosua(maHangSua);
                    flowPanelKichThuoc.Controls.Add(uckichthuocaosua);
                }
                else if (maLoaiHang == 2) // Quần
                {
                    uckichthuocquansua = new uckichthuocquansua(maHangSua);
                    flowPanelKichThuoc.Controls.Add(uckichthuocquansua);
                }
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh sản phẩm";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string filePath = ofd.FileName;
                txtHinhAnh.Text = Path.GetFileName(filePath);

                try
                {
                    picHinhAnh.Image = Image.FromFile(filePath);
                    // Đọc file ảnh thành byte[]
                    hinhAnhBytes = File.ReadAllBytes(filePath);
                }
                catch
                {
                    MessageBox.Show("Không thể tải ảnh đã chọn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    hinhAnhBytes = null;
                }
            }
        }

        private void txtGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtGiaBan_KeyPress(object sender, KeyPressEventArgs e)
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
