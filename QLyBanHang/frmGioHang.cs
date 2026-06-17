using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace BTLonLTTQ_1
{
	public partial class frmGioHang : Form
	{
		private frmMainClient mainClientForm;
		private int UserID;
		public frmGioHang(frmMainClient parent , int UserID)
		{
			InitializeComponent();
			txtQuantity.Text = "1";
			this.mainClientForm = parent;
			this.UserID = UserID;
		}

		public frmGioHang()
		{
		}

		private void frmGioHang_Load(object sender, EventArgs e)
		{
			LoadDataGioHang();
		}
        private void LoadDataGioHang()
        {
            if (this.UserID <= 0)
            {
                MessageBox.Show("UserID không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sql = @"
        SELECT dh.MaHang, dh.TenHang, dh.DonGiaBan, dh.SoLuong, dh.ImagePath
        FROM tblGioHang dh
        INNER JOIN tblHang h ON dh.MaHang = h.MaHang
        WHERE dh.UserID = @UserID"; 

            var parameters = new Dictionary<string, object>
    {
        { "@UserID", this.UserID } 
    };

            try
            {
                DataTable tblGioHang = DataAccess.ExecuteQuery(sql, parameters);
                dataGridViewGioHang.DataSource = tblGioHang;

                dataGridViewGioHang.Columns["MaHang"].HeaderText = "Mã sản phẩm";
                dataGridViewGioHang.Columns["TenHang"].HeaderText = "Tên sản phẩm";
                dataGridViewGioHang.Columns["DonGiaBan"].HeaderText = "Đơn giá bán";
                dataGridViewGioHang.Columns["SoLuong"].HeaderText = "Số lượng";
                dataGridViewGioHang.Columns["ImagePath"].Visible = false;

                dataGridViewGioHang.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewGioHang.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewGioHang.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewGioHang.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dataGridViewGioHang.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewGioHang.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewGioHang.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridViewGioHang.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dataGridViewGioHang.Columns[0].Width = 150;
                dataGridViewGioHang.Columns[1].Width = 170;
                dataGridViewGioHang.Columns[2].Width = 162;
                dataGridViewGioHang.Columns[3].Width = 110;

                dataGridViewGioHang.AllowUserToAddRows = false;
                dataGridViewGioHang.EditMode = DataGridViewEditMode.EditProgrammatically;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu giỏ hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIncrease_Click(object sender, EventArgs e)
		{
			int quantity = int.Parse(txtQuantity.Text); 
			quantity++; 
			txtQuantity.Text = quantity.ToString();
		}

		private void btnDecrease_Click(object sender, EventArgs e)
		{
			int quantity = int.Parse(txtQuantity.Text); 
			if (quantity > 1) 
			{
				quantity--; 
				txtQuantity.Text = quantity.ToString();
			}
		}

		private void dataGridViewGioHang_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow selectedRow = dataGridViewGioHang.Rows[e.RowIndex];

				string maHang = selectedRow.Cells["MaHang"].Value.ToString();
				string tenHang = selectedRow.Cells["TenHang"].Value.ToString();
				decimal donGiaBan = Convert.ToDecimal(selectedRow.Cells["DonGiaBan"].Value);
				int soLuong = Convert.ToInt32(selectedRow.Cells["SoLuong"].Value);
				string imagePath = selectedRow.Cells["ImagePath"].Value.ToString();

				decimal thanhTien = donGiaBan * soLuong;

				txtMaHang.Text = maHang;
				txtTenHang.Text = tenHang;
				txtDonGiaBan.Text = donGiaBan.ToString("N0");
				txtQuantity.Text = soLuong.ToString();
				lblThanhTien.Text = "Thành tiền: " + thanhTien.ToString("N0") + " (VNĐ)";

				if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
				{
					picAnh.Image = Image.FromFile(imagePath);
					picAnh.SizeMode = PictureBoxSizeMode.Zoom;
				}
				else
				{
					picAnh.Image = null;
				}
			}
		}
		private void Clear()
		{
			txtMaHang.Text = "";
			txtTenHang.Text = "";
			txtDonGiaBan.Text = "";
			txtQuantity.Text = "";
			picAnh.Image = null;
		}
		private void btnDatHang_Click(object sender, EventArgs e)
		{
			if (dataGridViewGioHang.SelectedRows.Count > 0)
			{
				var selectedRow = dataGridViewGioHang.SelectedRows[0];

				string maHang = selectedRow.Cells["MaHang"].Value?.ToString();
				string tenHang = selectedRow.Cells["TenHang"].Value?.ToString();
				decimal donGiaBan = 0;
				int soLuong = 0;

				if (!decimal.TryParse(selectedRow.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					MessageBox.Show("Giá bán không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!int.TryParse(selectedRow.Cells["SoLuong"].Value?.ToString(), out soLuong))
				{
					MessageBox.Show("Số lượng không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrEmpty(maHang) || string.IsNullOrEmpty(tenHang))
				{
					MessageBox.Show("Dữ liệu mặt hàng không đầy đủ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string imagePath = selectedRow.Cells["imagePath"].Value?.ToString();

				frmDatHang formDatHang = new frmDatHang(maHang, tenHang, donGiaBan, imagePath,UserID);
				mainClientForm.OpenChildForm(formDatHang);
			}
			else
			{
				MessageBox.Show("Vui lòng chọn một mặt hàng để đặt hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dataGridViewGioHang.SelectedRows.Count > 0)
			{
				DataGridViewRow selectedRow = dataGridViewGioHang.SelectedRows[0];

				string maHang = selectedRow.Cells["MaHang"].Value.ToString();

				DialogResult confirmResult = MessageBox.Show(
					"Bạn có chắc chắn muốn xóa sản phẩm này khỏi giỏ hàng?",
					"Xác nhận xóa",
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Question);

				if (confirmResult == DialogResult.Yes)
				{
					try
					{
						string sqlDelete = "DELETE FROM tblGioHang WHERE MaHang = @MaHang";

						Dictionary<string, object> parameters = new Dictionary<string, object>
				{
					{ "@MaHang", maHang }
				};

						DataAccess.ExecuteNonQuery(sqlDelete, parameters);

						dataGridViewGioHang.Rows.Remove(selectedRow);

						MessageBox.Show("Sản phẩm đã được xóa khỏi giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						Clear();
					}
					catch (Exception ex)
					{
						MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
