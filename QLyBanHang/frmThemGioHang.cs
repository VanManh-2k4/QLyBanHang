using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTLonLTTQ_1
{
	public partial class frmThemGioHang : Form
	{
        public string MaGioHang { get; set; }
        public string MaHang { get; set; }
		public string TenHang { get; set; }
		public decimal DonGiaBan { get; set; }
		public string ImagePath { get; set; }

		private int UserID;
		public frmThemGioHang(string MaGioHang ,string maHang,int UserID, string tenHang, decimal donGiaBan, string imagePath)
		{
			InitializeComponent();
			MaHang = maHang;
			TenHang = tenHang;
			DonGiaBan = donGiaBan;
			ImagePath = imagePath;
			this.MaGioHang = MaGioHang;
			this.UserID = UserID;
			txtQuantity.Text = "1";
			TinhThanhTien();
		}
		public decimal GetThanhTien()
		{
			return Convert.ToDecimal(lblThanhTien.Text); 
		}
		private void frmThemGioHang_Load(object sender, EventArgs e)
		{
			txtMaHang.Text = MaHang;
			txtTenHang.Text = TenHang;
			txtDonGiaBan.Text = DonGiaBan.ToString("N0");

			if (!string.IsNullOrEmpty(ImagePath))
			{
				try
				{
					picAnh.Image = Image.FromFile(ImagePath);
					picAnh.SizeMode = PictureBoxSizeMode.Zoom;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Không thể tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					picAnh.Image = null;
				}
			}
		}
		private void TinhThanhTien()
		{
			if (int.TryParse(txtQuantity.Text, out int soLuong))
			{
				decimal thanhTien = soLuong * DonGiaBan;
				lblThanhTien.Text = "Thành tiền: " + thanhTien.ToString("N0") + " (VNĐ)"; 
			}
			else
			{
				lblThanhTien.Text = "Thành tiền: 0 VNĐ"; 
			}
		}

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maHang = txtMaHang.Text;
            string tenHang = txtTenHang.Text;

            decimal donGiaBan;
            if (!decimal.TryParse(txtDonGiaBan.Text, out donGiaBan) || donGiaBan <= 0)
            {
                MessageBox.Show("Giá bán không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong;
            if (!int.TryParse(txtQuantity.Text, out soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string imagePath = ImagePath; 

            decimal thanhTien = donGiaBan * soLuong;
            lblThanhTien.Text = "Thành tiền: " + thanhTien.ToString("N0") + " (VNĐ)"; 

            string maGioHang = Guid.NewGuid().ToString();

            int userID = UserID;

            string sqlInsert = @"
        INSERT INTO tblGioHang (MaGioHang, MaHang, UserID, TenHang, DonGiaBan, SoLuong, ImagePath)
        VALUES (@MaGioHang, @MaHang, @UserID, @TenHang, @DonGiaBan, @SoLuong, @ImagePath)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
    {
        { "@MaGioHang", maGioHang },
        { "@MaHang", maHang },
        { "@UserID", userID },
        { "@TenHang", tenHang },
        { "@DonGiaBan", donGiaBan },
        { "@SoLuong", soLuong },
        { "@ImagePath", imagePath }
    };

            try
            {
                int rowsAffected = DataAccess.ExecuteNonQuery(sqlInsert, parameters);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Sản phẩm đã được thêm vào giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("Không thể thêm sản phẩm vào giỏ hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm vào giỏ hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnIncrease_Click(object sender, EventArgs e)
		{
			int quantity = int.Parse(txtQuantity.Text);
			quantity++;
			txtQuantity.Text = quantity.ToString();
			TinhThanhTien();
		}

		private void btnDecrease_Click(object sender, EventArgs e)
		{
			int quantity = int.Parse(txtQuantity.Text);
			if (quantity > 1)
			{
				quantity--;
				txtQuantity.Text = quantity.ToString();
				TinhThanhTien(); 
			}
		}

		private void txtQuantity_TextChanged(object sender, EventArgs e)
		{
			TinhThanhTien();
		}
	}
}
