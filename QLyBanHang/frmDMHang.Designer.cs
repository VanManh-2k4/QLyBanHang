namespace BTLonLTTQ_1
{
    partial class frmDMHang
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDMHang));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.txtMaHang = new System.Windows.Forms.TextBox();
			this.txtTenHang = new System.Windows.Forms.TextBox();
			this.txtDonGiaNhap = new System.Windows.Forms.TextBox();
			this.txtSoLuong = new System.Windows.Forms.TextBox();
			this.dgvHang = new System.Windows.Forms.DataGridView();
			this.btnXoa = new System.Windows.Forms.Button();
			this.btnSua = new System.Windows.Forms.Button();
			this.btnLuu = new System.Windows.Forms.Button();
			this.btnBoQua = new System.Windows.Forms.Button();
			this.btnTimKiem = new System.Windows.Forms.Button();
			this.btnHienThi = new System.Windows.Forms.Button();
			this.btnDong = new System.Windows.Forms.Button();
			this.btnOpen = new System.Windows.Forms.Button();
			this.btnThem = new System.Windows.Forms.Button();
			this.picAnh = new System.Windows.Forms.PictureBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtAnh = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.txtDonGiaBan = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvHang)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(279, 58);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(135, 27);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã sản phẩm";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(279, 129);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(140, 27);
			this.label2.TabIndex = 0;
			this.label2.Text = "Tên sản phẩm";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(279, 207);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(94, 27);
			this.label4.TabIndex = 0;
			this.label4.Text = "Số lượng";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(796, 54);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(136, 27);
			this.label5.TabIndex = 0;
			this.label5.Text = "Đơn giá nhập";
			// 
			// txtMaHang
			// 
			this.txtMaHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtMaHang.Location = new System.Drawing.Point(463, 51);
			this.txtMaHang.Name = "txtMaHang";
			this.txtMaHang.Size = new System.Drawing.Size(282, 34);
			this.txtMaHang.TabIndex = 1;
			this.txtMaHang.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMaHang_KeyDown);
			// 
			// txtTenHang
			// 
			this.txtTenHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtTenHang.Location = new System.Drawing.Point(463, 126);
			this.txtTenHang.Name = "txtTenHang";
			this.txtTenHang.Size = new System.Drawing.Size(282, 34);
			this.txtTenHang.TabIndex = 1;
			this.txtTenHang.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTenHang_KeyDown);
			// 
			// txtDonGiaNhap
			// 
			this.txtDonGiaNhap.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtDonGiaNhap.Location = new System.Drawing.Point(979, 51);
			this.txtDonGiaNhap.Name = "txtDonGiaNhap";
			this.txtDonGiaNhap.Size = new System.Drawing.Size(269, 34);
			this.txtDonGiaNhap.TabIndex = 1;
			this.txtDonGiaNhap.TextChanged += new System.EventHandler(this.txtDonGiaBan_TextChanged);
			this.txtDonGiaNhap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDonGiaBan_KeyDown);
			this.txtDonGiaNhap.Leave += new System.EventHandler(this.txtDonGiaNhap_Leave);
			// 
			// txtSoLuong
			// 
			this.txtSoLuong.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtSoLuong.Location = new System.Drawing.Point(463, 200);
			this.txtSoLuong.Name = "txtSoLuong";
			this.txtSoLuong.Size = new System.Drawing.Size(81, 34);
			this.txtSoLuong.TabIndex = 1;
			this.txtSoLuong.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSoLuong_KeyDown);
			// 
			// dgvHang
			// 
			this.dgvHang.BackgroundColor = System.Drawing.Color.WhiteSmoke;
			this.dgvHang.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.dgvHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvHang.GridColor = System.Drawing.SystemColors.ActiveCaption;
			this.dgvHang.Location = new System.Drawing.Point(165, 341);
			this.dgvHang.Name = "dgvHang";
			this.dgvHang.RowHeadersWidth = 62;
			this.dgvHang.RowTemplate.Height = 28;
			this.dgvHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvHang.Size = new System.Drawing.Size(1344, 342);
			this.dgvHang.TabIndex = 3;
			this.dgvHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHang_CellClick);
			// 
			// btnXoa
			// 
			this.btnXoa.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
			this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnXoa.Location = new System.Drawing.Point(240, 747);
			this.btnXoa.Name = "btnXoa";
			this.btnXoa.Size = new System.Drawing.Size(153, 57);
			this.btnXoa.TabIndex = 4;
			this.btnXoa.Text = "&Xóa";
			this.btnXoa.UseVisualStyleBackColor = true;
			this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
			// 
			// btnSua
			// 
			this.btnSua.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSua.Image = ((System.Drawing.Image)(resources.GetObject("btnSua.Image")));
			this.btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnSua.Location = new System.Drawing.Point(429, 747);
			this.btnSua.Name = "btnSua";
			this.btnSua.Size = new System.Drawing.Size(153, 57);
			this.btnSua.TabIndex = 4;
			this.btnSua.Text = "&Sửa";
			this.btnSua.UseVisualStyleBackColor = true;
			this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
			// 
			// btnLuu
			// 
			this.btnLuu.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLuu.Image = ((System.Drawing.Image)(resources.GetObject("btnLuu.Image")));
			this.btnLuu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnLuu.Location = new System.Drawing.Point(619, 747);
			this.btnLuu.Name = "btnLuu";
			this.btnLuu.Size = new System.Drawing.Size(153, 57);
			this.btnLuu.TabIndex = 4;
			this.btnLuu.Text = "&Lưu";
			this.btnLuu.UseVisualStyleBackColor = true;
			this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
			// 
			// btnBoQua
			// 
			this.btnBoQua.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBoQua.Image = ((System.Drawing.Image)(resources.GetObject("btnBoQua.Image")));
			this.btnBoQua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnBoQua.Location = new System.Drawing.Point(814, 747);
			this.btnBoQua.Name = "btnBoQua";
			this.btnBoQua.Size = new System.Drawing.Size(153, 57);
			this.btnBoQua.TabIndex = 4;
			this.btnBoQua.Text = "&Bỏ qua";
			this.btnBoQua.UseVisualStyleBackColor = true;
			this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
			// 
			// btnTimKiem
			// 
			this.btnTimKiem.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTimKiem.Image = ((System.Drawing.Image)(resources.GetObject("btnTimKiem.Image")));
			this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnTimKiem.Location = new System.Drawing.Point(1008, 747);
			this.btnTimKiem.Name = "btnTimKiem";
			this.btnTimKiem.Size = new System.Drawing.Size(153, 57);
			this.btnTimKiem.TabIndex = 4;
			this.btnTimKiem.Text = "Tìm &kiếm";
			this.btnTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnTimKiem.UseVisualStyleBackColor = true;
			this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
			// 
			// btnHienThi
			// 
			this.btnHienThi.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnHienThi.Image = ((System.Drawing.Image)(resources.GetObject("btnHienThi.Image")));
			this.btnHienThi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnHienThi.Location = new System.Drawing.Point(1202, 747);
			this.btnHienThi.Name = "btnHienThi";
			this.btnHienThi.Size = new System.Drawing.Size(181, 57);
			this.btnHienThi.TabIndex = 4;
			this.btnHienThi.Text = "&Hiển thị DS";
			this.btnHienThi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnHienThi.UseVisualStyleBackColor = true;
			this.btnHienThi.Click += new System.EventHandler(this.btnHienThi_Click);
			// 
			// btnDong
			// 
			this.btnDong.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDong.Image = ((System.Drawing.Image)(resources.GetObject("btnDong.Image")));
			this.btnDong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnDong.Location = new System.Drawing.Point(1431, 747);
			this.btnDong.Name = "btnDong";
			this.btnDong.Size = new System.Drawing.Size(153, 57);
			this.btnDong.TabIndex = 4;
			this.btnDong.Text = "Trở lại";
			this.btnDong.UseVisualStyleBackColor = true;
			this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
			// 
			// btnOpen
			// 
			this.btnOpen.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOpen.Location = new System.Drawing.Point(979, 275);
			this.btnOpen.Name = "btnOpen";
			this.btnOpen.Size = new System.Drawing.Size(63, 40);
			this.btnOpen.TabIndex = 4;
			this.btnOpen.Text = "Mở";
			this.btnOpen.UseVisualStyleBackColor = true;
			this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
			// 
			// btnThem
			// 
			this.btnThem.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThem.Image = ((System.Drawing.Image)(resources.GetObject("btnThem.Image")));
			this.btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnThem.Location = new System.Drawing.Point(40, 747);
			this.btnThem.Name = "btnThem";
			this.btnThem.Size = new System.Drawing.Size(175, 57);
			this.btnThem.TabIndex = 4;
			this.btnThem.Text = "&Nhập hàng";
			this.btnThem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnThem.UseVisualStyleBackColor = true;
			this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
			// 
			// picAnh
			// 
			this.picAnh.Location = new System.Drawing.Point(1287, 12);
			this.picAnh.Name = "picAnh";
			this.picAnh.Size = new System.Drawing.Size(297, 293);
			this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picAnh.TabIndex = 2;
			this.picAnh.TabStop = false;
			this.picAnh.Click += new System.EventHandler(this.picAnh_Click);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(880, 203);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(52, 27);
			this.label3.TabIndex = 0;
			this.label3.Text = "Ảnh";
			// 
			// txtAnh
			// 
			this.txtAnh.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtAnh.Location = new System.Drawing.Point(979, 188);
			this.txtAnh.Multiline = true;
			this.txtAnh.Name = "txtAnh";
			this.txtAnh.Size = new System.Drawing.Size(269, 70);
			this.txtAnh.TabIndex = 5;
			this.txtAnh.TextChanged += new System.EventHandler(this.txtAnh_TextChanged);
			this.txtAnh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAnh_KeyDown);
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(808, 122);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(124, 27);
			this.label6.TabIndex = 6;
			this.label6.Text = "Đơn giá bán";
			// 
			// txtDonGiaBan
			// 
			this.txtDonGiaBan.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtDonGiaBan.Location = new System.Drawing.Point(979, 126);
			this.txtDonGiaBan.Name = "txtDonGiaBan";
			this.txtDonGiaBan.Size = new System.Drawing.Size(269, 34);
			this.txtDonGiaBan.TabIndex = 7;
			this.txtDonGiaBan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDonGiaBan_KeyDown_1);
			// 
			// frmDMHang
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.ClientSize = new System.Drawing.Size(1698, 849);
			this.Controls.Add(this.txtDonGiaBan);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.txtAnh);
			this.Controls.Add(this.btnOpen);
			this.Controls.Add(this.btnDong);
			this.Controls.Add(this.btnHienThi);
			this.Controls.Add(this.btnTimKiem);
			this.Controls.Add(this.btnBoQua);
			this.Controls.Add(this.btnLuu);
			this.Controls.Add(this.btnSua);
			this.Controls.Add(this.btnXoa);
			this.Controls.Add(this.btnThem);
			this.Controls.Add(this.dgvHang);
			this.Controls.Add(this.picAnh);
			this.Controls.Add(this.txtSoLuong);
			this.Controls.Add(this.txtDonGiaNhap);
			this.Controls.Add(this.txtTenHang);
			this.Controls.Add(this.txtMaHang);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label1);
			this.Name = "frmDMHang";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmDMHang";
			this.Load += new System.EventHandler(this.frmDMHang_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvHang)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaHang;
        private System.Windows.Forms.TextBox txtTenHang;
        private System.Windows.Forms.TextBox txtDonGiaNhap;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.DataGridView dgvHang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienThi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnOpen;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtAnh;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox txtDonGiaBan;
	}
}