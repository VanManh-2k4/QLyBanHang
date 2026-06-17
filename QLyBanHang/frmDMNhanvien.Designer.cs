namespace BTLonLTTQ_1
{
    partial class frmDMNhanvien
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDMNhanvien));
			this.btnDong = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtMaNhanVien = new System.Windows.Forms.TextBox();
			this.txtTenNhanVien = new System.Windows.Forms.TextBox();
			this.txtDiaChi = new System.Windows.Forms.TextBox();
			this.mtbDienThoai = new System.Windows.Forms.MaskedTextBox();
			this.dgvNhanVien = new System.Windows.Forms.DataGridView();
			this.btnThem = new System.Windows.Forms.Button();
			this.btnXoa = new System.Windows.Forms.Button();
			this.btnSua = new System.Windows.Forms.Button();
			this.btnLuu = new System.Windows.Forms.Button();
			this.btnBoQua = new System.Windows.Forms.Button();
			this.cbGioiTinh = new System.Windows.Forms.ComboBox();
			this.txtNgaySinh = new System.Windows.Forms.DateTimePicker();
			((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
			this.SuspendLayout();
			// 
			// btnDong
			// 
			this.btnDong.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDong.Image = ((System.Drawing.Image)(resources.GetObject("btnDong.Image")));
			this.btnDong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnDong.Location = new System.Drawing.Point(1310, 768);
			this.btnDong.Name = "btnDong";
			this.btnDong.Size = new System.Drawing.Size(153, 57);
			this.btnDong.TabIndex = 0;
			this.btnDong.Text = "Trở lạ&i";
			this.btnDong.UseVisualStyleBackColor = true;
			this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(335, 82);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(137, 27);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã nhân viên";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(335, 159);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(142, 27);
			this.label2.TabIndex = 1;
			this.label2.Text = "Tên nhân viên";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(335, 241);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(95, 27);
			this.label3.TabIndex = 1;
			this.label3.Text = "Giới tính";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(991, 79);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(77, 27);
			this.label4.TabIndex = 1;
			this.label4.Text = "Địa chỉ";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(991, 165);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(108, 27);
			this.label5.TabIndex = 1;
			this.label5.Text = "Điện thoại";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(991, 244);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(105, 27);
			this.label6.TabIndex = 1;
			this.label6.Text = "Ngày sinh";
			// 
			// txtMaNhanVien
			// 
			this.txtMaNhanVien.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtMaNhanVien.Location = new System.Drawing.Point(509, 76);
			this.txtMaNhanVien.Name = "txtMaNhanVien";
			this.txtMaNhanVien.Size = new System.Drawing.Size(231, 34);
			this.txtMaNhanVien.TabIndex = 2;
			this.txtMaNhanVien.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMaNhanVien_KeyDown);
			// 
			// txtTenNhanVien
			// 
			this.txtTenNhanVien.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtTenNhanVien.Location = new System.Drawing.Point(509, 153);
			this.txtTenNhanVien.Name = "txtTenNhanVien";
			this.txtTenNhanVien.Size = new System.Drawing.Size(231, 34);
			this.txtTenNhanVien.TabIndex = 2;
			this.txtTenNhanVien.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTenNhanVien_KeyDown);
			// 
			// txtDiaChi
			// 
			this.txtDiaChi.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtDiaChi.Location = new System.Drawing.Point(1148, 76);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.Size = new System.Drawing.Size(231, 34);
			this.txtDiaChi.TabIndex = 2;
			this.txtDiaChi.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiaChi_KeyDown);
			// 
			// mtbDienThoai
			// 
			this.mtbDienThoai.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.mtbDienThoai.Location = new System.Drawing.Point(1148, 159);
			this.mtbDienThoai.Mask = "(999) 000-0000";
			this.mtbDienThoai.Name = "mtbDienThoai";
			this.mtbDienThoai.Size = new System.Drawing.Size(231, 34);
			this.mtbDienThoai.TabIndex = 4;
			this.mtbDienThoai.KeyDown += new System.Windows.Forms.KeyEventHandler(this.mtbDienThoai_KeyDown);
			// 
			// dgvNhanVien
			// 
			this.dgvNhanVien.BackgroundColor = System.Drawing.Color.WhiteSmoke;
			this.dgvNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvNhanVien.Location = new System.Drawing.Point(183, 360);
			this.dgvNhanVien.Name = "dgvNhanVien";
			this.dgvNhanVien.RowHeadersWidth = 62;
			this.dgvNhanVien.RowTemplate.Height = 28;
			this.dgvNhanVien.Size = new System.Drawing.Size(1365, 342);
			this.dgvNhanVien.TabIndex = 5;
			this.dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);
			this.dgvNhanVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellContentClick);
			this.dgvNhanVien.Click += new System.EventHandler(this.dgvNhanVien_Click);
			// 
			// btnThem
			// 
			this.btnThem.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThem.Image = ((System.Drawing.Image)(resources.GetObject("btnThem.Image")));
			this.btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnThem.Location = new System.Drawing.Point(306, 768);
			this.btnThem.Name = "btnThem";
			this.btnThem.Size = new System.Drawing.Size(153, 57);
			this.btnThem.TabIndex = 7;
			this.btnThem.Text = "&Thêm";
			this.btnThem.UseVisualStyleBackColor = true;
			this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
			// 
			// btnXoa
			// 
			this.btnXoa.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
			this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnXoa.Location = new System.Drawing.Point(494, 768);
			this.btnXoa.Name = "btnXoa";
			this.btnXoa.Size = new System.Drawing.Size(153, 57);
			this.btnXoa.TabIndex = 7;
			this.btnXoa.Text = "&Xóa";
			this.btnXoa.UseVisualStyleBackColor = true;
			this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
			// 
			// btnSua
			// 
			this.btnSua.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSua.Image = ((System.Drawing.Image)(resources.GetObject("btnSua.Image")));
			this.btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnSua.Location = new System.Drawing.Point(696, 768);
			this.btnSua.Name = "btnSua";
			this.btnSua.Size = new System.Drawing.Size(153, 57);
			this.btnSua.TabIndex = 7;
			this.btnSua.Text = "&Sửa";
			this.btnSua.UseVisualStyleBackColor = true;
			this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
			// 
			// btnLuu
			// 
			this.btnLuu.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLuu.Image = ((System.Drawing.Image)(resources.GetObject("btnLuu.Image")));
			this.btnLuu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnLuu.Location = new System.Drawing.Point(893, 768);
			this.btnLuu.Name = "btnLuu";
			this.btnLuu.Size = new System.Drawing.Size(153, 57);
			this.btnLuu.TabIndex = 7;
			this.btnLuu.Text = "&Lưu";
			this.btnLuu.UseVisualStyleBackColor = true;
			this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
			// 
			// btnBoQua
			// 
			this.btnBoQua.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBoQua.Image = ((System.Drawing.Image)(resources.GetObject("btnBoQua.Image")));
			this.btnBoQua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnBoQua.Location = new System.Drawing.Point(1108, 768);
			this.btnBoQua.Name = "btnBoQua";
			this.btnBoQua.Size = new System.Drawing.Size(153, 57);
			this.btnBoQua.TabIndex = 7;
			this.btnBoQua.Text = "&Bỏ qua";
			this.btnBoQua.UseVisualStyleBackColor = true;
			this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
			// 
			// cbGioiTinh
			// 
			this.cbGioiTinh.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbGioiTinh.FormattingEnabled = true;
			this.cbGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
			this.cbGioiTinh.Location = new System.Drawing.Point(509, 232);
			this.cbGioiTinh.Name = "cbGioiTinh";
			this.cbGioiTinh.Size = new System.Drawing.Size(133, 35);
			this.cbGioiTinh.TabIndex = 8;
			this.cbGioiTinh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbGioiTinh_KeyDown);
			// 
			// txtNgaySinh
			// 
			this.txtNgaySinh.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.txtNgaySinh.Location = new System.Drawing.Point(1148, 244);
			this.txtNgaySinh.Name = "txtNgaySinh";
			this.txtNgaySinh.Size = new System.Drawing.Size(231, 34);
			this.txtNgaySinh.TabIndex = 9;
			// 
			// frmDMNhanvien
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.ClientSize = new System.Drawing.Size(1698, 849);
			this.Controls.Add(this.txtNgaySinh);
			this.Controls.Add(this.cbGioiTinh);
			this.Controls.Add(this.btnBoQua);
			this.Controls.Add(this.btnLuu);
			this.Controls.Add(this.btnSua);
			this.Controls.Add(this.btnXoa);
			this.Controls.Add(this.btnThem);
			this.Controls.Add(this.dgvNhanVien);
			this.Controls.Add(this.mtbDienThoai);
			this.Controls.Add(this.txtDiaChi);
			this.Controls.Add(this.txtTenNhanVien);
			this.Controls.Add(this.txtMaNhanVien);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnDong);
			this.Name = "frmDMNhanvien";
			this.Text = "frmDMNhanvien";
			this.Load += new System.EventHandler(this.frmDMNhanvien_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMaNhanVien;
        private System.Windows.Forms.TextBox txtTenNhanVien;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.MaskedTextBox mtbDienThoai;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.ComboBox cbGioiTinh;
		private System.Windows.Forms.DateTimePicker txtNgaySinh;
	}
}