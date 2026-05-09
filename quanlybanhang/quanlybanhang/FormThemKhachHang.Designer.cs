namespace quanlybanhang
{
    partial class FormThemKhachHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lb_themkh = new System.Windows.Forms.Label();
            this.lb_sdt = new System.Windows.Forms.Label();
            this.lb_hoten = new System.Windows.Forms.Label();
            this.lb_diachi = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lb_phantramgiam = new System.Windows.Forms.Label();
            this.lb_ngayBD = new System.Windows.Forms.Label();
            this.lb_ngayKT = new System.Windows.Forms.Label();
            this.dtpNgayBatDau = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayKetThuc = new System.Windows.Forms.DateTimePicker();
            this.nudPhanTramGiam = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhanTramGiam)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_themkh
            // 
            this.lb_themkh.AutoSize = true;
            this.lb_themkh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_themkh.Location = new System.Drawing.Point(113, 29);
            this.lb_themkh.Name = "lb_themkh";
            this.lb_themkh.Size = new System.Drawing.Size(141, 20);
            this.lb_themkh.TabIndex = 0;
            this.lb_themkh.Text = "Thêm Khách Hàng";
            // 
            // lb_sdt
            // 
            this.lb_sdt.AutoSize = true;
            this.lb_sdt.Location = new System.Drawing.Point(22, 65);
            this.lb_sdt.Name = "lb_sdt";
            this.lb_sdt.Size = new System.Drawing.Size(75, 13);
            this.lb_sdt.TabIndex = 1;
            this.lb_sdt.Text = "Số Điện Thoại";
            // 
            // lb_hoten
            // 
            this.lb_hoten.AutoSize = true;
            this.lb_hoten.Location = new System.Drawing.Point(22, 100);
            this.lb_hoten.Name = "lb_hoten";
            this.lb_hoten.Size = new System.Drawing.Size(43, 13);
            this.lb_hoten.TabIndex = 2;
            this.lb_hoten.Text = "Họ Tên";
            // 
            // lb_diachi
            // 
            this.lb_diachi.AutoSize = true;
            this.lb_diachi.Location = new System.Drawing.Point(22, 134);
            this.lb_diachi.Name = "lb_diachi";
            this.lb_diachi.Size = new System.Drawing.Size(41, 13);
            this.lb_diachi.TabIndex = 3;
            this.lb_diachi.Text = "Địa Chỉ";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(143, 62);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(176, 20);
            this.txtSDT.TabIndex = 4;
            this.txtSDT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSDT_KeyPress);
            // 
            // txtTenKH
            // 
            this.txtTenKH.Location = new System.Drawing.Point(143, 97);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.Size = new System.Drawing.Size(176, 20);
            this.txtTenKH.TabIndex = 5;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(143, 134);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(176, 20);
            this.txtDiaChi.TabIndex = 6;
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(52, 346);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(75, 23);
            this.btnHuy.TabIndex = 7;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(215, 346);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // lb_phantramgiam
            // 
            this.lb_phantramgiam.AutoSize = true;
            this.lb_phantramgiam.Location = new System.Drawing.Point(24, 178);
            this.lb_phantramgiam.Name = "lb_phantramgiam";
            this.lb_phantramgiam.Size = new System.Drawing.Size(80, 13);
            this.lb_phantramgiam.TabIndex = 9;
            this.lb_phantramgiam.Text = "Phần trăm giảm";
            // 
            // lb_ngayBD
            // 
            this.lb_ngayBD.AutoSize = true;
            this.lb_ngayBD.Location = new System.Drawing.Point(24, 215);
            this.lb_ngayBD.Name = "lb_ngayBD";
            this.lb_ngayBD.Size = new System.Drawing.Size(47, 13);
            this.lb_ngayBD.TabIndex = 10;
            this.lb_ngayBD.Text = "NgayBD";
            // 
            // lb_ngayKT
            // 
            this.lb_ngayKT.AutoSize = true;
            this.lb_ngayKT.Location = new System.Drawing.Point(24, 250);
            this.lb_ngayKT.Name = "lb_ngayKT";
            this.lb_ngayKT.Size = new System.Drawing.Size(46, 13);
            this.lb_ngayKT.TabIndex = 11;
            this.lb_ngayKT.Text = "NgayKT";
            // 
            // dtpNgayBatDau
            // 
            this.dtpNgayBatDau.Location = new System.Drawing.Point(143, 215);
            this.dtpNgayBatDau.Name = "dtpNgayBatDau";
            this.dtpNgayBatDau.Size = new System.Drawing.Size(176, 20);
            this.dtpNgayBatDau.TabIndex = 13;
            // 
            // dtpNgayKetThuc
            // 
            this.dtpNgayKetThuc.Location = new System.Drawing.Point(143, 244);
            this.dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            this.dtpNgayKetThuc.Size = new System.Drawing.Size(176, 20);
            this.dtpNgayKetThuc.TabIndex = 14;
            // 
            // nudPhanTramGiam
            // 
            this.nudPhanTramGiam.Location = new System.Drawing.Point(143, 178);
            this.nudPhanTramGiam.Name = "nudPhanTramGiam";
            this.nudPhanTramGiam.Size = new System.Drawing.Size(120, 20);
            this.nudPhanTramGiam.TabIndex = 15;
            // 
            // FormThemKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(346, 434);
            this.Controls.Add(this.nudPhanTramGiam);
            this.Controls.Add(this.dtpNgayKetThuc);
            this.Controls.Add(this.dtpNgayBatDau);
            this.Controls.Add(this.lb_ngayKT);
            this.Controls.Add(this.lb_ngayBD);
            this.Controls.Add(this.lb_phantramgiam);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.txtTenKH);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.lb_diachi);
            this.Controls.Add(this.lb_hoten);
            this.Controls.Add(this.lb_sdt);
            this.Controls.Add(this.lb_themkh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormThemKhachHang";
            this.Text = "FormThemKhachHang";
            this.Load += new System.EventHandler(this.FormThemKhachHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPhanTramGiam)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_themkh;
        private System.Windows.Forms.Label lb_sdt;
        private System.Windows.Forms.Label lb_hoten;
        private System.Windows.Forms.Label lb_diachi;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lb_phantramgiam;
        private System.Windows.Forms.Label lb_ngayBD;
        private System.Windows.Forms.Label lb_ngayKT;
        private System.Windows.Forms.DateTimePicker dtpNgayBatDau;
        private System.Windows.Forms.DateTimePicker dtpNgayKetThuc;
        private System.Windows.Forms.NumericUpDown nudPhanTramGiam;
    }
}