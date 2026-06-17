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

namespace BTLonLTTQ_1
{
	public partial class frmDatHang : Form
	{
		public string MaHang { get; set; }
		public string TenHang { get; set; }
		public decimal DonGiaBan { get; set; }
		public string ImagePath { get; set; }
		private int UserID;
		public frmDatHang(string maHang, string tenHang, decimal donGiaBan, string imagePath, int UserID)
		{
			InitializeComponent();
			MaHang = maHang;
			TenHang = tenHang;
			DonGiaBan = donGiaBan;
			ImagePath = imagePath;
			this.UserID = UserID;
			txtMaHang.Text = MaHang;
			txtTenHang.Text = TenHang;
			txtDonGiaBan.Text = DonGiaBan.ToString("N0");

			if (!string.IsNullOrEmpty(ImagePath) && System.IO.File.Exists(ImagePath))
			{
				picAnhDatHang.Image = Image.FromFile(ImagePath);
				picAnhDatHang.SizeMode = PictureBoxSizeMode.Zoom;
			}
			else
			{
				picAnhDatHang.Image = null; 
			}
			txtQuantity.Text = "1";
			TinhThanhTien();
		}

		public decimal GetThanhTien()
		{
			return Convert.ToDecimal(lblThanhTien.Text);
		}

		private void frmDatHang_Load(object sender, EventArgs e)
		{
			txtMaHang.Text = MaHang;
			txtTenHang.Text = TenHang;
			txtDonGiaBan.Text = DonGiaBan.ToString("N0");
			if (!string.IsNullOrEmpty(ImagePath))
			{
				try
				{
					picAnhDatHang.Image = Image.FromFile(ImagePath);
					picAnhDatHang.SizeMode = PictureBoxSizeMode.Zoom;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Không thể tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					picAnhDatHang.Image = null;
				}
			}
			dateTimePickerNgayDatHang.Value = DateTime.Now;
			
		}
        private void btnDatHang_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong;
            if (!int.TryParse(txtQuantity.Text, out soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là một số nguyên dương.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra các trường bắt buộc
            if (string.IsNullOrEmpty(txtTenNguoiNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập tên người nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNguoiNhan.Focus();
                return;
            }

            if (!txtSoDienThoai.MaskCompleted)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại đầy đủ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDienThoai.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return;
            }

            // Truy vấn số lượng trong kho
            string sqlCheckStock = "SELECT SoLuong FROM tblHang WHERE MaHang = @MaHang";
            float soLuongTrongKho;

            try
            {
                var stockParams = new Dictionary<string, object>
    {
        { "@MaHang", MaHang }
    };

                object result = DataAccess.ExecuteScalar(sqlCheckStock, stockParams);

                if (result == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm trong kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                soLuongTrongKho = Convert.ToSingle(result);

                if (soLuong > soLuongTrongKho)
                {
                    MessageBox.Show($"Số lượng mua vượt quá số lượng trong kho. Hiện tại chỉ còn {soLuongTrongKho} sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra số lượng kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Thực hiện đặt hàng
            string MaDatHang = "DH" + DateTime.Now.ToString("yyyyMMdd") + new Random().Next(1000, 9999);
            DateTime ngayDatHang = dateTimePickerNgayDatHang.Value;
            string tenNguoiNhan = txtTenNguoiNhan.Text;
            string soDienThoai = txtSoDienThoai.Text;
            string diaChi = txtDiaChi.Text;

            string sqlInsertOrder = "INSERT INTO tblDatHang (MaDatHang, MaHang, UserID, TenHang, DonGiaBan, SoLuong, NgayDatHang, TenNguoiNhan, SoDienThoai, DiaChi) " +
                                    "VALUES (@MaDatHang, @MaHang, @UserID, @TenHang, @DonGiaBan, @SoLuong, @NgayDatHang, @TenNguoiNhan, @SoDienThoai, @DiaChi)";

            try
            {
                var parameters = new List<SqlParameter>
        {
            new SqlParameter("@MaDatHang", SqlDbType.NVarChar) { Value = MaDatHang },
            new SqlParameter("@MaHang", SqlDbType.NVarChar) { Value = MaHang },
            new SqlParameter("@UserID", SqlDbType.Int) { Value = UserID },
            new SqlParameter("@TenHang", SqlDbType.NVarChar) { Value = TenHang },
            new SqlParameter("@DonGiaBan", SqlDbType.Decimal) { Value = DonGiaBan },
            new SqlParameter("@SoLuong", SqlDbType.Int) { Value = soLuong },
            new SqlParameter("@NgayDatHang", SqlDbType.DateTime) { Value = ngayDatHang },
            new SqlParameter("@TenNguoiNhan", SqlDbType.NVarChar) { Value = tenNguoiNhan },
            new SqlParameter("@SoDienThoai", SqlDbType.NVarChar) { Value = soDienThoai },
            new SqlParameter("@DiaChi", SqlDbType.NVarChar) { Value = diaChi }
        };

                DataAccess.ExecuteSQLWithParams(sqlInsertOrder, parameters);
                MessageBox.Show($"Đặt hàng thành công! Mã Đặt Hàng: {MaDatHang}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực hiện mua: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void groupBox1_Enter(object sender, EventArgs e)
		{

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

		private void cmbNguoiNhan_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void cmbNguoiNhan_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			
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

		private void txtQuantity_TextChanged(object sender, EventArgs e)
		{
			TinhThanhTien();
		}

		private void txtTenNguoiNhan_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				txtSoDienThoai.Focus();
				e.Handled = true;
			}
		}

		private void txtSoDienThoai_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				txtDiaChi.Focus();
				e.Handled = true;
			}
		}

		
	}
}
