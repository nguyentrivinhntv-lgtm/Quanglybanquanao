namespace quanlybanhang
{
    partial class Danhsachcho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Danhsachcho));
            this.lb_chothanhtoan = new System.Windows.Forms.Label();
            this.dgvdanhsachcho = new System.Windows.Forms.DataGridView();
            this.btnthanhtoanlai = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.btnxoatatca = new System.Windows.Forms.Button();
            this.lb_timkiem = new System.Windows.Forms.Label();
            this.txttimkiemdanhsachcho = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdanhsachcho)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_chothanhtoan
            // 
            this.lb_chothanhtoan.AutoSize = true;
            this.lb_chothanhtoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_chothanhtoan.Location = new System.Drawing.Point(331, 34);
            this.lb_chothanhtoan.Name = "lb_chothanhtoan";
            this.lb_chothanhtoan.Size = new System.Drawing.Size(127, 20);
            this.lb_chothanhtoan.TabIndex = 0;
            this.lb_chothanhtoan.Text = "Chờ Thanh Toán";
            // 
            // dgvdanhsachcho
            // 
            this.dgvdanhsachcho.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvdanhsachcho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdanhsachcho.Location = new System.Drawing.Point(24, 97);
            this.dgvdanhsachcho.Name = "dgvdanhsachcho";
            this.dgvdanhsachcho.RowHeadersWidth = 51;
            this.dgvdanhsachcho.Size = new System.Drawing.Size(751, 263);
            this.dgvdanhsachcho.TabIndex = 1;
            // 
            // btnthanhtoanlai
            // 
            this.btnthanhtoanlai.Location = new System.Drawing.Point(187, 399);
            this.btnthanhtoanlai.Name = "btnthanhtoanlai";
            this.btnthanhtoanlai.Size = new System.Drawing.Size(113, 23);
            this.btnthanhtoanlai.TabIndex = 2;
            this.btnthanhtoanlai.Text = "Thanh toán lại";
            this.btnthanhtoanlai.UseVisualStyleBackColor = true;
            this.btnthanhtoanlai.Click += new System.EventHandler(this.btnthanhtoanlai_Click);
            // 
            // btnxoa
            // 
            this.btnxoa.Location = new System.Drawing.Point(369, 399);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(96, 23);
            this.btnxoa.TabIndex = 3;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = true;
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            // 
            // btnxoatatca
            // 
            this.btnxoatatca.Location = new System.Drawing.Point(528, 399);
            this.btnxoatatca.Name = "btnxoatatca";
            this.btnxoatatca.Size = new System.Drawing.Size(109, 23);
            this.btnxoatatca.TabIndex = 4;
            this.btnxoatatca.Text = "Xóa tất cả";
            this.btnxoatatca.UseVisualStyleBackColor = true;
            this.btnxoatatca.Click += new System.EventHandler(this.btnxoatatca_Click);
            // 
            // lb_timkiem
            // 
            this.lb_timkiem.AutoSize = true;
            this.lb_timkiem.Location = new System.Drawing.Point(525, 39);
            this.lb_timkiem.Name = "lb_timkiem";
            this.lb_timkiem.Size = new System.Drawing.Size(49, 13);
            this.lb_timkiem.TabIndex = 5;
            this.lb_timkiem.Text = "Tìm kiếm";
            // 
            // txttimkiemdanhsachcho
            // 
            this.txttimkiemdanhsachcho.Location = new System.Drawing.Point(580, 34);
            this.txttimkiemdanhsachcho.Name = "txttimkiemdanhsachcho";
            this.txttimkiemdanhsachcho.Size = new System.Drawing.Size(195, 20);
            this.txttimkiemdanhsachcho.TabIndex = 6;
            // 
            // Danhsachcho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txttimkiemdanhsachcho);
            this.Controls.Add(this.lb_timkiem);
            this.Controls.Add(this.btnxoatatca);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btnthanhtoanlai);
            this.Controls.Add(this.dgvdanhsachcho);
            this.Controls.Add(this.lb_chothanhtoan);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Danhsachcho";
            this.Text = "Danhsachcho";
            ((System.ComponentModel.ISupportInitialize)(this.dgvdanhsachcho)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_chothanhtoan;
        private System.Windows.Forms.DataGridView dgvdanhsachcho;
        private System.Windows.Forms.Button btnthanhtoanlai;
        private System.Windows.Forms.Button btnxoa;
        private System.Windows.Forms.Button btnxoatatca;
        private System.Windows.Forms.Label lb_timkiem;
        private System.Windows.Forms.TextBox txttimkiemdanhsachcho;
    }
}