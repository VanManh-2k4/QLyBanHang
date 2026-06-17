namespace BTLonLTTQ_1
{
	partial class frmSanPham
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSanPham));
			this.panel_body = new System.Windows.Forms.Panel();
			this.btnTroLai = new System.Windows.Forms.Button();
			this.btnBoQua = new System.Windows.Forms.Button();
			this.btnTimKiem = new System.Windows.Forms.Button();
			this.btnDatHang = new System.Windows.Forms.Button();
			this.btnGioHang = new System.Windows.Forms.Button();
			this.dgvSanPham = new System.Windows.Forms.DataGridView();
			this.picAnh = new System.Windows.Forms.PictureBox();
			this.txtGia = new System.Windows.Forms.TextBox();
			this.txtTenHang = new System.Windows.Forms.TextBox();
			this.txtMa = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.panel_body.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
			this.SuspendLayout();
			// 
			// panel_body
			// 
			this.panel_body.Controls.Add(this.btnTroLai);
			this.panel_body.Controls.Add(this.btnBoQua);
			this.panel_body.Controls.Add(this.btnTimKiem);
			this.panel_body.Controls.Add(this.btnDatHang);
			this.panel_body.Controls.Add(this.btnGioHang);
			this.panel_body.Controls.Add(this.dgvSanPham);
			this.panel_body.Controls.Add(this.picAnh);
			this.panel_body.Controls.Add(this.txtGia);
			this.panel_body.Controls.Add(this.txtTenHang);
			this.panel_body.Controls.Add(this.txtMa);
			this.panel_body.Controls.Add(this.label3);
			this.panel_body.Controls.Add(this.label2);
			this.panel_body.Controls.Add(this.label1);
			this.panel_body.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel_body.Location = new System.Drawing.Point(0, 0);
			this.panel_body.Name = "panel_body";
			this.panel_body.Size = new System.Drawing.Size(1698, 849);
			this.panel_body.TabIndex = 0;
			this.panel_body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_body_Paint);
			// 
			// btnTroLai
			// 
			this.btnTroLai.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTroLai.Image = ((System.Drawing.Image)(resources.GetObject("btnTroLai.Image")));
			this.btnTroLai.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnTroLai.Location = new System.Drawing.Point(1046, 770);
			this.btnTroLai.Name = "btnTroLai";
			this.btnTroLai.Size = new System.Drawing.Size(124, 55);
			this.btnTroLai.TabIndex = 5;
			this.btnTroLai.Text = "Trở lại";
			this.btnTroLai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnTroLai.UseVisualStyleBackColor = true;
			this.btnTroLai.Click += new System.EventHandler(this.btnTroLai_Click);
			// 
			// btnBoQua
			// 
			this.btnBoQua.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBoQua.Image = ((System.Drawing.Image)(resources.GetObject("btnBoQua.Image")));
			this.btnBoQua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnBoQua.Location = new System.Drawing.Point(845, 770);
			this.btnBoQua.Name = "btnBoQua";
			this.btnBoQua.Size = new System.Drawing.Size(129, 55);
			this.btnBoQua.TabIndex = 5;
			this.btnBoQua.Text = "Bỏ qua";
			this.btnBoQua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnBoQua.UseVisualStyleBackColor = true;
			this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
			// 
			// btnTimKiem
			// 
			this.btnTimKiem.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTimKiem.Image = ((System.Drawing.Image)(resources.GetObject("btnTimKiem.Image")));
			this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnTimKiem.Location = new System.Drawing.Point(657, 770);
			this.btnTimKiem.Name = "btnTimKiem";
			this.btnTimKiem.Size = new System.Drawing.Size(152, 55);
			this.btnTimKiem.TabIndex = 5;
			this.btnTimKiem.Text = "Tìm kiếm";
			this.btnTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnTimKiem.UseVisualStyleBackColor = true;
			this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
			// 
			// btnDatHang
			// 
			this.btnDatHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDatHang.Image = ((System.Drawing.Image)(resources.GetObject("btnDatHang.Image")));
			this.btnDatHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnDatHang.Location = new System.Drawing.Point(458, 770);
			this.btnDatHang.Name = "btnDatHang";
			this.btnDatHang.Size = new System.Drawing.Size(154, 55);
			this.btnDatHang.TabIndex = 5;
			this.btnDatHang.Text = "Đặt hàng";
			this.btnDatHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnDatHang.UseVisualStyleBackColor = true;
			this.btnDatHang.Click += new System.EventHandler(this.btnDatHang_Click);
			// 
			// btnGioHang
			// 
			this.btnGioHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGioHang.Image = ((System.Drawing.Image)(resources.GetObject("btnGioHang.Image")));
			this.btnGioHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnGioHang.Location = new System.Drawing.Point(157, 770);
			this.btnGioHang.Name = "btnGioHang";
			this.btnGioHang.Size = new System.Drawing.Size(246, 55);
			this.btnGioHang.TabIndex = 4;
			this.btnGioHang.Text = "Thêm vào giỏ hàng";
			this.btnGioHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnGioHang.UseVisualStyleBackColor = true;
			this.btnGioHang.Click += new System.EventHandler(this.btnGioHang_Click);
			// 
			// dgvSanPham
			// 
			this.dgvSanPham.BackgroundColor = System.Drawing.Color.WhiteSmoke;
			this.dgvSanPham.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvSanPham.Location = new System.Drawing.Point(177, 375);
			this.dgvSanPham.Name = "dgvSanPham";
			this.dgvSanPham.RowHeadersWidth = 62;
			this.dgvSanPham.RowTemplate.Height = 28;
			this.dgvSanPham.Size = new System.Drawing.Size(1009, 336);
			this.dgvSanPham.TabIndex = 3;
			this.dgvSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellClick);
			// 
			// picAnh
			// 
			this.picAnh.BackColor = System.Drawing.Color.Transparent;
			this.picAnh.Location = new System.Drawing.Point(1239, 114);
			this.picAnh.Name = "picAnh";
			this.picAnh.Size = new System.Drawing.Size(433, 527);
			this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picAnh.TabIndex = 2;
			this.picAnh.TabStop = false;
			// 
			// txtGia
			// 
			this.txtGia.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtGia.Location = new System.Drawing.Point(458, 216);
			this.txtGia.Name = "txtGia";
			this.txtGia.Size = new System.Drawing.Size(154, 34);
			this.txtGia.TabIndex = 1;
			// 
			// txtTenHang
			// 
			this.txtTenHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtTenHang.Location = new System.Drawing.Point(958, 134);
			this.txtTenHang.Name = "txtTenHang";
			this.txtTenHang.Size = new System.Drawing.Size(154, 34);
			this.txtTenHang.TabIndex = 1;
			// 
			// txtMa
			// 
			this.txtMa.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtMa.Location = new System.Drawing.Point(458, 134);
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new System.Drawing.Size(154, 34);
			this.txtMa.TabIndex = 1;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(318, 216);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(85, 27);
			this.label3.TabIndex = 0;
			this.label3.Text = "Đơn giá";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(749, 137);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(140, 27);
			this.label2.TabIndex = 0;
			this.label2.Text = "Tên sản phẩm";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(268, 137);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(135, 27);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã sản phẩm";
			// 
			// frmSanPham
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.ClientSize = new System.Drawing.Size(1698, 849);
			this.Controls.Add(this.panel_body);
			this.Name = "frmSanPham";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmSanPham";
			this.Load += new System.EventHandler(this.frmSanPham_Load);
			this.panel_body.ResumeLayout(false);
			this.panel_body.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel_body;
		private System.Windows.Forms.DataGridView dgvSanPham;
		private System.Windows.Forms.PictureBox picAnh;
		private System.Windows.Forms.TextBox txtGia;
		private System.Windows.Forms.TextBox txtTenHang;
		private System.Windows.Forms.TextBox txtMa;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnGioHang;
		private System.Windows.Forms.Button btnTroLai;
		private System.Windows.Forms.Button btnBoQua;
		private System.Windows.Forms.Button btnTimKiem;
		private System.Windows.Forms.Button btnDatHang;
	}
}