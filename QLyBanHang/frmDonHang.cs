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
	public partial class frmDonHang : Form
	{
		private int UserID;
		public frmDonHang(int userId)
		{
			InitializeComponent();
			this.UserID = userId;
		}

		private void frmDonHang_Load(object sender, EventArgs e)
		{
			LoadData();
		}

		private void dataGridViewDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow selectedRow = dataGridViewDonHang.Rows[e.RowIndex];

				txtMaHang.Text = selectedRow.Cells["MaHang"].Value.ToString();
				txtTenHang.Text = selectedRow.Cells["TenHang"].Value.ToString();
				decimal donGiaBan;
				if (decimal.TryParse(selectedRow.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					txtDonGiaBan.Text = donGiaBan.ToString("N0");
				}
				else
				{
					txtDonGiaBan.Text = "0";
				}
				txtSoLuong.Text = selectedRow.Cells["SoLuong"].Value.ToString();

				DateTime ngayDatHang = Convert.ToDateTime(selectedRow.Cells["NgayDatHang"].Value);
				dateTimePickerNgayDatHang.Value = ngayDatHang;

				txtTenNguoiNhan.Text = selectedRow.Cells["TenNguoiNhan"].Value.ToString();
				txtSoDienThoai.Text = selectedRow.Cells["SoDienThoai"].Value.ToString();
				txtDiaChi.Text = selectedRow.Cells["DiaChi"].Value.ToString();

				string imagePath = selectedRow.Cells["Anh"].Value.ToString();

				if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
				{
					picAnh.Image = Image.FromFile(imagePath); 
				}
				else
				{
					picAnh.Image = null; 
				}

				donGiaBan = Convert.ToDecimal(selectedRow.Cells["DonGiaBan"].Value);
				int soLuong = Convert.ToInt32(selectedRow.Cells["SoLuong"].Value);
				decimal thanhTien = donGiaBan * soLuong;

				lblThanhTien.Text = "Thành Tiền: " + thanhTien.ToString("#,0.##") + " VNĐ";
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			if (dataGridViewDonHang.SelectedRows.Count > 0)
			{
				string maHang = dataGridViewDonHang.SelectedRows[0].Cells["MaHang"].Value.ToString();

				DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy đơn hàng này?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

				if (result == DialogResult.Yes)
				{
					string sqlDelete = "DELETE FROM tblDatHang WHERE MaHang = @MaHang";
					Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@MaHang", maHang }
			};

					try
					{
						DataAccess.ExecuteNonQuery(sqlDelete, parameters);

						LoadData();
						MessageBox.Show("Đơn hàng đã được hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Lỗi khi hủy đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Vui lòng chọn một đơn hàng để hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}

		private void ClearInputFields()
		{
            txtMaHang.Text = "";
            txtTenHang.Text = "";
            txtDonGiaBan.Text = "";
            txtSoLuong.Text = "";
            dateTimePickerNgayDatHang.Text = "";
            txtTenNguoiNhan.Text = "";
            txtSoDienThoai.Text = "";
            txtDiaChi.Text = "";
		}
		private void LoadData()
        {
            string sql = @"
SELECT dh.MaHang, dh.TenHang, dh.DonGiaBan, dh.SoLuong, 
       dh.NgayDatHang, dh.TenNguoiNhan, dh.SoDienThoai, dh.DiaChi, h.Anh
FROM tblDatHang dh
INNER JOIN tblHang h ON dh.MaHang = h.MaHang
WHERE dh.UserID = @UserID"; 

            var parameters = new Dictionary<string, object>
    {
        { "@UserID", this.UserID } 
    };

			DataTable tblDatHang = DataAccess.ExecuteQuery(sql,parameters);

            DataColumn columnThanhTien = new DataColumn("ThanhTien", typeof(decimal));
            tblDatHang.Columns.Add(columnThanhTien);

            foreach (DataRow row in tblDatHang.Rows)
            {
                decimal donGiaBan = Convert.ToDecimal(row["DonGiaBan"]);
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                row["ThanhTien"] = donGiaBan * soLuong;
            }

            dataGridViewDonHang.DataSource = tblDatHang;

            dataGridViewDonHang.Columns[0].HeaderText = "Mã Sản Phẩm";
            dataGridViewDonHang.Columns[1].HeaderText = "Tên Sản Phẩm";
            dataGridViewDonHang.Columns[2].HeaderText = "Đơn Giá";
            dataGridViewDonHang.Columns[3].HeaderText = "Số Lượng";
            dataGridViewDonHang.Columns[4].HeaderText = "Ngày Đặt Hàng";
            dataGridViewDonHang.Columns[5].HeaderText = "Tên Người Nhận";
            dataGridViewDonHang.Columns[6].HeaderText = "Số Điện Thoại";
            dataGridViewDonHang.Columns[7].HeaderText = "Địa Chỉ";
            dataGridViewDonHang.Columns[8].Visible = false; // Ẩn cột ảnh
            dataGridViewDonHang.Columns[9].HeaderText = "Thành Tiền";

            for (int i = 0; i < dataGridViewDonHang.Columns.Count; i++)
            {
                dataGridViewDonHang.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewDonHang.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dataGridViewDonHang.Columns[0].Width = 100;
            dataGridViewDonHang.Columns[1].Width = 120;
            dataGridViewDonHang.Columns[2].Width = 100;
            dataGridViewDonHang.Columns[3].Width = 80;
            dataGridViewDonHang.Columns[4].Width = 120;
            dataGridViewDonHang.Columns[5].Width = 150;
            dataGridViewDonHang.Columns[6].Width = 120;
            dataGridViewDonHang.Columns[7].Width = 160;
            dataGridViewDonHang.Columns[8].Width = 100; // Cột ảnh không cần hiển thị trực tiếp

            dataGridViewDonHang.AllowUserToAddRows = false;
            dataGridViewDonHang.EditMode = DataGridViewEditMode.EditProgrammatically;
        }


        private void btnNhan_Click(object sender, EventArgs e)
        {
            if (dataGridViewDonHang.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewDonHang.SelectedRows[0];

                string maHang = selectedRow.Cells["MaHang"].Value.ToString();
                string tenHang = selectedRow.Cells["TenHang"].Value.ToString();
                decimal donGiaBan = Convert.ToDecimal(selectedRow.Cells["DonGiaBan"].Value);
                int soLuong = Convert.ToInt32(selectedRow.Cells["SoLuong"].Value);
                DateTime ngayDatHang = Convert.ToDateTime(selectedRow.Cells["NgayDatHang"].Value);
                string tenNguoiNhan = selectedRow.Cells["TenNguoiNhan"].Value.ToString();
                string soDienThoai = selectedRow.Cells["SoDienThoai"].Value.ToString();
                string diaChi = selectedRow.Cells["DiaChi"].Value.ToString();
                string anh = selectedRow.Cells["Anh"].Value.ToString();
                int userId = UserID; 

                string maNhanHang = "NH" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

                decimal thanhTien = donGiaBan * soLuong;

                string sqlInsert = @"
        INSERT INTO tblNhanHang (MaNhanHang, MaHang, UserID, TenHang, DonGiaBan, SoLuong, NgayDatHang, TenNguoiNhan, SoDienThoai, DiaChi, Anh, ThanhTien)
        VALUES (@MaNhanHang, @MaHang, @UserID, @TenHang, @DonGiaBan, @SoLuong, @NgayDatHang, @TenNguoiNhan, @SoDienThoai, @DiaChi, @Anh, @ThanhTien)";

                Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "@MaNhanHang", maNhanHang },
            { "@MaHang", maHang },
            { "@UserID", userId },
            { "@TenHang", tenHang },
            { "@DonGiaBan", donGiaBan },
            { "@SoLuong", soLuong },
            { "@NgayDatHang", ngayDatHang },
            { "@TenNguoiNhan", tenNguoiNhan },
            { "@SoDienThoai", soDienThoai },
            { "@DiaChi", diaChi },
            { "@Anh", anh },
            { "@ThanhTien", thanhTien }
        };

                try
                {
                    int rowsAffected = DataAccess.ExecuteNonQuery(sqlInsert, parameters);
                    if (rowsAffected > 0)
                    {
                        string sqlUpdate = "UPDATE tblHang SET SoLuong = SoLuong - @SoLuong WHERE MaHang = @MaHang";
                        Dictionary<string, object> parametersUpdate = new Dictionary<string, object>
                {
                    { "@SoLuong", soLuong },
                    { "@MaHang", maHang }
                };
                        DataAccess.ExecuteNonQuery(sqlUpdate, parametersUpdate);

                        string sqlDelete = "DELETE FROM tblDatHang WHERE MaHang = @MaHang";
                        Dictionary<string, object> parametersDelete = new Dictionary<string, object>
{
                        { "@MaHang", maHang }
};
                        DataAccess.ExecuteNonQuery(sqlDelete, parametersDelete);

                        MessageBox.Show("Đơn hàng đã được nhận thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputFields();
                    }
                    else
                    {
                        MessageBox.Show("Không thể lưu đơn hàng vào tblNhanHang.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để xử lý.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void dataGridViewDonHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
