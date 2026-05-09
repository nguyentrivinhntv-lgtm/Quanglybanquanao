namespace quanlybanhang
{
    partial class Formxacnhanhuyhd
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
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnxacnhan = new System.Windows.Forms.Button();
            this.lb_xacnhanhuy = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lb_tendn = new System.Windows.Forms.Label();
            this.lb_matkhau = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(159, 331);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 28);
            this.btnHuy.TabIndex = 0;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnxacnhan
            // 
            this.btnxacnhan.Location = new System.Drawing.Point(281, 331);
            this.btnxacnhan.Margin = new System.Windows.Forms.Padding(4);
            this.btnxacnhan.Name = "btnxacnhan";
            this.btnxacnhan.Size = new System.Drawing.Size(100, 28);
            this.btnxacnhan.TabIndex = 1;
            this.btnxacnhan.Text = "Xác nhận";
            this.btnxacnhan.UseVisualStyleBackColor = true;
            this.btnxacnhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // lb_xacnhanhuy
            // 
            this.lb_xacnhanhuy.AutoSize = true;
            this.lb_xacnhanhuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_xacnhanhuy.Location = new System.Drawing.Point(153, 60);
            this.lb_xacnhanhuy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_xacnhanhuy.Name = "lb_xacnhanhuy";
            this.lb_xacnhanhuy.Size = new System.Drawing.Size(139, 25);
            this.lb_xacnhanhuy.TabIndex = 2;
            this.lb_xacnhanhuy.Text = "Xác Nhận Hủy";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.Location = new System.Drawing.Point(159, 153);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(221, 22);
            this.txtTenDangNhap.TabIndex = 3;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(159, 213);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(4);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(221, 22);
            this.txtMatKhau.TabIndex = 4;
            // 
            // lb_tendn
            // 
            this.lb_tendn.AutoSize = true;
            this.lb_tendn.Location = new System.Drawing.Point(31, 156);
            this.lb_tendn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_tendn.Name = "lb_tendn";
            this.lb_tendn.Size = new System.Drawing.Size(102, 16);
            this.lb_tendn.TabIndex = 5;
            this.lb_tendn.Text = "Tên Đăng Nhập";
            // 
            // lb_matkhau
            // 
            this.lb_matkhau.AutoSize = true;
            this.lb_matkhau.Location = new System.Drawing.Point(31, 217);
            this.lb_matkhau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_matkhau.Name = "lb_matkhau";
            this.lb_matkhau.Size = new System.Drawing.Size(62, 16);
            this.lb_matkhau.TabIndex = 6;
            this.lb_matkhau.Text = "Mật Khẩu";
            // 
            // Formxacnhanhuyhd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(424, 450);
            this.Controls.Add(this.lb_matkhau);
            this.Controls.Add(this.lb_tendn);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.lb_xacnhanhuy);
            this.Controls.Add(this.btnxacnhan);
            this.Controls.Add(this.btnHuy);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Formxacnhanhuyhd";
            this.Text = "Formxacnhanhuyhd";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnxacnhan;
        private System.Windows.Forms.Label lb_xacnhanhuy;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lb_tendn;
        private System.Windows.Forms.Label lb_matkhau;
    }
}