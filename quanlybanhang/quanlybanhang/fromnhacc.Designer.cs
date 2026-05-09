namespace quanlybanhang
{
    partial class fromnhacc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fromnhacc));
            this.btnLuu = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_tenncc = new System.Windows.Forms.Label();
            this.lb_sdt = new System.Windows.Forms.Label();
            this.lb_diachi = new System.Windows.Forms.Label();
            this.txttenncc = new System.Windows.Forms.TextBox();
            this.txtsdt = new System.Windows.Forms.TextBox();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.btndong = new System.Windows.Forms.Button();
            this.lbmancc = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(259, 391);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 28);
            this.btnLuu.TabIndex = 0;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnluu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(97, 75);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã nhà CC";
            // 
            // lb_tenncc
            // 
            this.lb_tenncc.AutoSize = true;
            this.lb_tenncc.Location = new System.Drawing.Point(97, 132);
            this.lb_tenncc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_tenncc.Name = "lb_tenncc";
            this.lb_tenncc.Size = new System.Drawing.Size(77, 16);
            this.lb_tenncc.TabIndex = 3;
            this.lb_tenncc.Text = "Tên nhà CC";
            // 
            // lb_sdt
            // 
            this.lb_sdt.AutoSize = true;
            this.lb_sdt.Location = new System.Drawing.Point(97, 186);
            this.lb_sdt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_sdt.Name = "lb_sdt";
            this.lb_sdt.Size = new System.Drawing.Size(35, 16);
            this.lb_sdt.TabIndex = 4;
            this.lb_sdt.Text = "SDT";
            // 
            // lb_diachi
            // 
            this.lb_diachi.AutoSize = true;
            this.lb_diachi.Location = new System.Drawing.Point(97, 252);
            this.lb_diachi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_diachi.Name = "lb_diachi";
            this.lb_diachi.Size = new System.Drawing.Size(47, 16);
            this.lb_diachi.TabIndex = 5;
            this.lb_diachi.Text = "Địa chỉ";
            // 
            // txttenncc
            // 
            this.txttenncc.Location = new System.Drawing.Point(225, 132);
            this.txttenncc.Margin = new System.Windows.Forms.Padding(4);
            this.txttenncc.Name = "txttenncc";
            this.txttenncc.Size = new System.Drawing.Size(132, 22);
            this.txttenncc.TabIndex = 6;
            // 
            // txtsdt
            // 
            this.txtsdt.Location = new System.Drawing.Point(225, 182);
            this.txtsdt.Margin = new System.Windows.Forms.Padding(4);
            this.txtsdt.Name = "txtsdt";
            this.txtsdt.Size = new System.Drawing.Size(132, 22);
            this.txtsdt.TabIndex = 7;
            // 
            // txtDiachi
            // 
            this.txtDiachi.Location = new System.Drawing.Point(225, 244);
            this.txtDiachi.Margin = new System.Windows.Forms.Padding(4);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.Size = new System.Drawing.Size(132, 22);
            this.txtDiachi.TabIndex = 8;
            // 
            // btndong
            // 
            this.btndong.Location = new System.Drawing.Point(101, 391);
            this.btndong.Margin = new System.Windows.Forms.Padding(4);
            this.btndong.Name = "btndong";
            this.btndong.Size = new System.Drawing.Size(100, 28);
            this.btndong.TabIndex = 9;
            this.btndong.Text = "Đóng";
            this.btndong.UseVisualStyleBackColor = true;
            this.btndong.Click += new System.EventHandler(this.btndong_Click);
            // 
            // lbmancc
            // 
            this.lbmancc.AutoSize = true;
            this.lbmancc.Location = new System.Drawing.Point(221, 75);
            this.lbmancc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbmancc.Name = "lbmancc";
            this.lbmancc.Size = new System.Drawing.Size(72, 16);
            this.lbmancc.TabIndex = 10;
            this.lbmancc.Text = "Mã nhà CC";
            // 
            // fromnhacc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 480);
            this.Controls.Add(this.lbmancc);
            this.Controls.Add(this.btndong);
            this.Controls.Add(this.txtDiachi);
            this.Controls.Add(this.txtsdt);
            this.Controls.Add(this.txttenncc);
            this.Controls.Add(this.lb_diachi);
            this.Controls.Add(this.lb_sdt);
            this.Controls.Add(this.lb_tenncc);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLuu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "fromnhacc";
            this.Text = "fromnhacc";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lb_tenncc;
        private System.Windows.Forms.Label lb_sdt;
        private System.Windows.Forms.Label lb_diachi;
        private System.Windows.Forms.TextBox txttenncc;
        private System.Windows.Forms.TextBox txtsdt;
        private System.Windows.Forms.TextBox txtDiachi;
        private System.Windows.Forms.Button btndong;
        private System.Windows.Forms.Label lbmancc;
    }
}