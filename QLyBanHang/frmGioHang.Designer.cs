namespace BTLonLTTQ_1
{
	partial class frmGioHang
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGioHang));
			this.dataGridViewGioHang = new System.Windows.Forms.DataGridView();
			this.picAnh = new System.Windows.Forms.PictureBox();
			this.txtDonGiaBan = new System.Windows.Forms.TextBox();
			this.txtTenHang = new System.Windows.Forms.TextBox();
			this.txtMaHang = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.btnDecrease = new System.Windows.Forms.Button();
			this.btnIncrease = new System.Windows.Forms.Button();
			this.lblThanhTien = new System.Windows.Forms.Label();
			this.btnDatHang = new System.Windows.Forms.Button();
			this.btnXoa = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewGioHang)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
			this.SuspendLayout();
			// 
			// dataGridViewGioHang
			// 
			this.dataGridViewGioHang.BackgroundColor = System.Drawing.Color.WhiteSmoke;
			this.dataGridViewGioHang.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.dataGridViewGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridViewGioHang.Location = new System.Drawing.Point(102, 387);
			this.dataGridViewGioHang.Name = "dataGridViewGioHang";
			this.dataGridViewGioHang.RowHeadersWidth = 62;
			this.dataGridViewGioHang.RowTemplate.Height = 28;
			this.dataGridViewGioHang.Size = new System.Drawing.Size(1009, 336);
			this.dataGridViewGioHang.TabIndex = 11;
			this.dataGridViewGioHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewGioHang_CellClick);
			// 
			// picAnh
			// 
			this.picAnh.BackColor = System.Drawing.Color.Transparent;
			this.picAnh.Location = new System.Drawing.Point(1164, 126);
			this.picAnh.Name = "picAnh";
			this.picAnh.Size = new System.Drawing.Size(433, 527);
			this.picAnh.TabIndex = 10;
			this.picAnh.TabStop = false;
			// 
			// txtDonGiaBan
			// 
			this.txtDonGiaBan.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtDonGiaBan.Location = new System.Drawing.Point(383, 228);
			this.txtDonGiaBan.Name = "txtDonGiaBan";
			this.txtDonGiaBan.Size = new System.Drawing.Size(154, 34);
			this.txtDonGiaBan.TabIndex = 7;
			// 
			// txtTenHang
			// 
			this.txtTenHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtTenHang.Location = new System.Drawing.Point(883, 146);
			this.txtTenHang.Name = "txtTenHang";
			this.txtTenHang.Size = new System.Drawing.Size(154, 34);
			this.txtTenHang.TabIndex = 8;
			// 
			// txtMaHang
			// 
			this.txtMaHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtMaHang.Location = new System.Drawing.Point(383, 146);
			this.txtMaHang.Name = "txtMaHang";
			this.txtMaHang.Size = new System.Drawing.Size(154, 34);
			this.txtMaHang.TabIndex = 9;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(243, 228);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(85, 27);
			this.label3.TabIndex = 4;
			this.label3.Text = "Đơn giá";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(674, 149);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(140, 27);
			this.label2.TabIndex = 5;
			this.label2.Text = "Tên sản phẩm";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(193, 149);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(135, 27);
			this.label1.TabIndex = 6;
			this.label1.Text = "Mã sản phẩm";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(679, 228);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(94, 27);
			this.label4.TabIndex = 12;
			this.label4.Text = "Số lượng";
			// 
			// txtQuantity
			// 
			this.txtQuantity.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtQuantity.Location = new System.Drawing.Point(924, 221);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(48, 34);
			this.txtQuantity.TabIndex = 13;
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnDecrease
			// 
			this.btnDecrease.BackColor = System.Drawing.Color.Transparent;
			this.btnDecrease.FlatAppearance.BorderSize = 0;
			this.btnDecrease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDecrease.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDecrease.Location = new System.Drawing.Point(860, 205);
			this.btnDecrease.Name = "btnDecrease";
			this.btnDecrease.Size = new System.Drawing.Size(58, 60);
			this.btnDecrease.TabIndex = 14;
			this.btnDecrease.Text = "-";
			this.btnDecrease.UseVisualStyleBackColor = false;
			this.btnDecrease.Click += new System.EventHandler(this.btnDecrease_Click);
			// 
			// btnIncrease
			// 
			this.btnIncrease.BackColor = System.Drawing.Color.Transparent;
			this.btnIncrease.FlatAppearance.BorderSize = 0;
			this.btnIncrease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnIncrease.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnIncrease.Location = new System.Drawing.Point(978, 210);
			this.btnIncrease.Name = "btnIncrease";
			this.btnIncrease.Size = new System.Drawing.Size(64, 56);
			this.btnIncrease.TabIndex = 14;
			this.btnIncrease.Text = "+";
			this.btnIncrease.UseVisualStyleBackColor = false;
			this.btnIncrease.Click += new System.EventHandler(this.btnIncrease_Click);
			// 
			// lblThanhTien
			// 
			this.lblThanhTien.AutoSize = true;
			this.lblThanhTien.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblThanhTien.Location = new System.Drawing.Point(561, 306);
			this.lblThanhTien.Name = "lblThanhTien";
			this.lblThanhTien.Size = new System.Drawing.Size(0, 32);
			this.lblThanhTien.TabIndex = 15;
			// 
			// btnDatHang
			// 
			this.btnDatHang.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDatHang.Image = ((System.Drawing.Image)(resources.GetObject("btnDatHang.Image")));
			this.btnDatHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnDatHang.Location = new System.Drawing.Point(655, 766);
			this.btnDatHang.Name = "btnDatHang";
			this.btnDatHang.Size = new System.Drawing.Size(159, 52);
			this.btnDatHang.TabIndex = 16;
			this.btnDatHang.Text = "Đặt hàng";
			this.btnDatHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnDatHang.UseVisualStyleBackColor = true;
			this.btnDatHang.Click += new System.EventHandler(this.btnDatHang_Click);
			// 
			// btnXoa
			// 
			this.btnXoa.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
			this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnXoa.Location = new System.Drawing.Point(848, 766);
			this.btnXoa.Name = "btnXoa";
			this.btnXoa.Size = new System.Drawing.Size(108, 52);
			this.btnXoa.TabIndex = 17;
			this.btnXoa.Text = "Xóa";
			this.btnXoa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnXoa.UseVisualStyleBackColor = true;
			this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
			// 
			// frmGioHang
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.ClientSize = new System.Drawing.Size(1698, 849);
			this.Controls.Add(this.btnXoa);
			this.Controls.Add(this.btnDatHang);
			this.Controls.Add(this.lblThanhTien);
			this.Controls.Add(this.btnIncrease);
			this.Controls.Add(this.btnDecrease);
			this.Controls.Add(this.txtQuantity);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.dataGridViewGioHang);
			this.Controls.Add(this.picAnh);
			this.Controls.Add(this.txtDonGiaBan);
			this.Controls.Add(this.txtTenHang);
			this.Controls.Add(this.txtMaHang);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "frmGioHang";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmGioHang";
			this.Load += new System.EventHandler(this.frmGioHang_Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewGioHang)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dataGridViewGioHang;
		private System.Windows.Forms.PictureBox picAnh;
		private System.Windows.Forms.TextBox txtDonGiaBan;
		private System.Windows.Forms.TextBox txtTenHang;
		private System.Windows.Forms.TextBox txtMaHang;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtQuantity;
		private System.Windows.Forms.Button btnDecrease;
		private System.Windows.Forms.Button btnIncrease;
		private System.Windows.Forms.Label lblThanhTien;
		private System.Windows.Forms.Button btnDatHang;
		private System.Windows.Forms.Button btnXoa;
	}
}