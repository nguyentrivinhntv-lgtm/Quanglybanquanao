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
    public partial class themsanphammoi : Form
    {
        

        
        private ucKichThuocAo ucKichThuocAo;
        private ucKichThuocQuan ucKichThuocQuan;

        public themsanphammoi()
        {
            InitializeComponent();
            this.Text = "GALAXYSHOP - Thêm sản phẩm mới";

            LoadLoaiHang();
            LoadNhaCungCap();

            cboLoaiHang.SelectedIndexChanged += cboLoaiHang_SelectedIndexChanged;
            numgiaban.Maximum = 1000000000;



            // Nếu muốn hiển thị số thập phân (VD: 12.5)
            numgiaban.DecimalPlaces = 2;

            // Bước nhảy mỗi lần click (ví dụ +10 thay vì +1)
            numgiaban.Increment = 10;
            // Cho phép nhập đến 1 tỷ
            numgianhap.Maximum = 1000000000;

          


            // Nếu muốn hiển thị số thập phân (VD: 12.5)
            numgianhap.DecimalPlaces = 2;

            // Bước nhảy mỗi lần click (ví dụ +10 thay vì +1)
            numgianhap.Increment = 10;
            numVAT.DecimalPlaces = 2; 
        }

        private void themsanphammoi_Load(object sender, EventArgs e)
        {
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
        }

        private void LoadNhaCungCap()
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
            }
        }

        private void cboLoaiHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiHang.SelectedItem is DataRowView row)
            {
                int maLoaiHang = Convert.ToInt32(row["MaLoai"]);
              
            }

        }

        private void btnChonanh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtHinhAnh.Tag = ofd.FileName;
                txtHinhAnh.Text = Path.GetFileName(ofd.FileName);
                picHinhAnh.Image = Image.FromFile(ofd.FileName);
            }
        }
       

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tenHang = txtTenHang.Text.Trim();
            string dvt = cbodovitinh.Text.Trim();
            decimal giaNhap = decimal.Parse(numgianhap.Text);
            decimal giaBan = decimal.Parse(numgiaban.Text);
            decimal vat = numVAT.Value;
            int maLoai = Convert.ToInt32(cboLoaiHang.SelectedValue);
            int maNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue);
            // Cho phép nhập đến 1 tỷ
           

            // Lấy ảnh dưới dạng byte[]
            byte[] imageBytes = null;
            if (txtHinhAnh.Tag != null)
            {
                imageBytes = File.ReadAllBytes(txtHinhAnh.Tag.ToString());
            }

            using (SqlConnection conn = new SqlConnection(session.connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand(@"
                INSERT INTO MatHang (TenHang, DonViTinh, GiaNhapHang, VAT, DonGia, HinhAnh, MaNCC, MaLoai)
                OUTPUT INSERTED.MaHang
                VALUES (@Ten, @DVT, @GiaNhap, @VAT, @GiaBan, @Anh, @NCC, @MaLoai)
            ", conn, tran);

                    cmd.Parameters.AddWithValue("@Ten", tenHang);
                    cmd.Parameters.AddWithValue("@DVT", dvt);
                    cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                    cmd.Parameters.AddWithValue("@VAT", vat);
                    cmd.Parameters.AddWithValue("@GiaBan", giaBan);

                    // Thay vì lưu tên file, ta lưu byte[]
                    if (imageBytes != null)
                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = imageBytes;
                    else
                        cmd.Parameters.Add("@Anh", SqlDbType.VarBinary).Value = DBNull.Value;

                    cmd.Parameters.AddWithValue("@NCC", maNCC);
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);

                    int maHangMoi = (int)cmd.ExecuteScalar();

                    Dictionary<string, int> dsKichThuoc = new Dictionary<string, int>()
            {
                {"S", 0}, {"M", 0}, {"L", 0}, {"XL", 0}, {"XXL", 0}, {"XXXL", 0},
                {"36", 0}, {"37", 0}, {"38", 0}, {"39", 0}, {"40", 0},
                {"41", 0}, {"42", 0}, {"43", 0}, {"44", 0}, {"45", 0}
            };

                    foreach (var item in dsKichThuoc)
                    {
                        int maKT = LayMaKichThuocTuTen(item.Key);
                        SqlCommand cmdKT = new SqlCommand(@"
                    INSERT INTO MatHang_KichThuoc(MaHang, MaKichThuoc, SoLuong)
                    VALUES (@MaMH, @MaKT, @SL)", conn, tran);
                        cmdKT.Parameters.AddWithValue("@MaMH", maHangMoi);
                        cmdKT.Parameters.AddWithValue("@MaKT", maKT);
                        cmdKT.Parameters.AddWithValue("@SL", item.Value);
                        cmdKT.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Thêm sản phẩm thành công!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
                }
            }

        }
        private int LayMaKichThuocTuTen(string tenKT)
        {
            Dictionary<string, int> map = new Dictionary<string, int>()
            {
                {"S", 1}, {"M", 2}, {"L", 3}, {"XL", 4}, {"XXL", 5}, {"XXXL", 6},
                {"36", 7}, {"37", 8}, {"38", 9}, {"39", 10}, {"40", 11},
                {"41", 12}, {"42", 13}, {"43", 14}, {"44", 15}, {"45", 16}
            };
            return map.ContainsKey(tenKT) ? map[tenKT] : 0;
        }
    }

}
 
