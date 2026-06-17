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
	public partial class frmSanPham : Form
	{
		private int UserID;
		private frmMainClient mainClientForm;
		public frmSanPham(frmMainClient parent ,int UserID)
		{
			InitializeComponent();
			this.mainClientForm = parent;
			this.UserID = UserID;
		}
		private void LoadData()
		{
			string sql = "SELECT MaHang, TenHang, DonGiaBan, Anh FROM tblHang";

			DataTable tblHang = DataAccess.GetDataToTable(sql);

			dgvSanPham.DataSource = tblHang;

			dgvSanPham.Columns[0].HeaderText = "Mã sản phẩm";
			dgvSanPham.Columns[1].HeaderText = "Tên sản phẩm";
			dgvSanPham.Columns[2].HeaderText = "Đơn giá bán";
			dgvSanPham.Columns[3].Visible = false;
			dgvSanPham.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvSanPham.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvSanPham.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvSanPham.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvSanPham.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvSanPham.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			// Tùy chỉnh chiều rộng cột cho hợp lý
			dgvSanPham.Columns[0].Width = 170;
			dgvSanPham.Columns[1].Width = 240;
			dgvSanPham.Columns[2].Width = 180;
			dgvSanPham.Columns[3].Width = 0;

			// Tắt chế độ thêm dòng mới trong DataGridView
			dgvSanPham.AllowUserToAddRows = false;
			dgvSanPham.EditMode = DataGridViewEditMode.EditProgrammatically;
		}

		private void frmSanPham_Load(object sender, EventArgs e)
		{
			LoadData();
		}
		
		
		private void btnGioHang_Click(object sender, EventArgs e)
		{
			if (dgvSanPham.SelectedRows.Count > 0)
			{
				var selectedRow = dgvSanPham.SelectedRows[0];

				string maHang = selectedRow.Cells["MaHang"].Value?.ToString();
				string tenHang = selectedRow.Cells["TenHang"].Value?.ToString();
				decimal donGiaBan = 0;

				if (!decimal.TryParse(selectedRow.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					MessageBox.Show("Giá bán không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrEmpty(maHang) || string.IsNullOrEmpty(tenHang))
				{
					MessageBox.Show("Dữ liệu mặt hàng không đầy đủ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
                string maGioHang = Guid.NewGuid().ToString();
                string imagePath = selectedRow.Cells["Anh"].Value?.ToString();

				frmThemGioHang themGioHangForm = new frmThemGioHang(maGioHang,maHang,UserID, tenHang, donGiaBan, imagePath);
				mainClientForm.OpenChildForm(themGioHangForm);
			}
			else
			{
				MessageBox.Show("Vui lòng chọn một mặt hàng để đặt hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			
		}

		private void btnDatHang_Click(object sender, EventArgs e)
		{
			if (dgvSanPham.SelectedRows.Count > 0)
			{
				var selectedRow = dgvSanPham.SelectedRows[0];

				string maHang = selectedRow.Cells["MaHang"].Value?.ToString();
				string tenHang = selectedRow.Cells["TenHang"].Value?.ToString();
				decimal donGiaBan = 0;

				if (!decimal.TryParse(selectedRow.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					MessageBox.Show("Giá bán không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (string.IsNullOrEmpty(maHang) || string.IsNullOrEmpty(tenHang))
				{
					MessageBox.Show("Dữ liệu mặt hàng không đầy đủ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string imagePath = selectedRow.Cells["Anh"].Value?.ToString();

				frmDatHang formDatHang = new frmDatHang(maHang, tenHang, donGiaBan, imagePath,UserID);
				mainClientForm.OpenChildForm(formDatHang);
			}
			else
			{
				MessageBox.Show("Vui lòng chọn một mặt hàng để đặt hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnTroLai_Click(object sender, EventArgs e)
		{
			this.Hide();
			frmMainClient mainForm = (frmMainClient)this.Owner;
		}

		private void panel_body_Paint(object sender, PaintEventArgs e)
		{

		}

		private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				var row = dgvSanPham.Rows[e.RowIndex];

				txtMa.Text = row.Cells["MaHang"].Value?.ToString();
				txtTenHang.Text = row.Cells["TenHang"].Value?.ToString();
				decimal donGiaBan;
				if (decimal.TryParse(row.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					txtGia.Text = donGiaBan.ToString("N0");
				}
				else
				{
					txtGia.Text = "0"; 
				}

				string imagePath = row.Cells["Anh"].Value?.ToString();
				if (!string.IsNullOrEmpty(imagePath))
				{
					try
					{
						picAnh.Image = Image.FromFile(imagePath);
						picAnh.SizeMode = PictureBoxSizeMode.Zoom; // Giữ tỷ lệ ảnh và vừa với PictureBox
					}
					catch (Exception ex)
					{
						MessageBox.Show("Không thể tải ảnh: " + ex.Message);
						picAnh.Image = null;
					}
				}
				else
				{
					picAnh.Image = null; 
				}
			}
		}

		private void btnTimKiem_Click(object sender, EventArgs e)
		{
			string sql;

			// Kiểm tra điều kiện tìm kiếm
			if (txtTenHang.Text == "")
			{
				MessageBox.Show("Bạn hãy nhập điều kiện tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			sql = "SELECT MaHang, TenHang, DonGiaBan, Anh FROM tblHang WHERE 1=1";

			if (txtTenHang.Text != "")
			{
				sql += " AND TenHang COLLATE Vietnamese_CI_AI LIKE N'%" + txtTenHang.Text + "%'"; // Không phân biệt hoa thường và không có dấu
			}

			DataTable tblHang = DataAccess.GetDataToTable(sql);

			if (tblHang.Rows.Count == 0)
				MessageBox.Show("Không có bản ghi thoả mãn điều kiện tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			else
				MessageBox.Show("Có " + tblHang.Rows.Count + " bản ghi thoả mãn điều kiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

			dgvSanPham.DataSource = tblHang;

			dgvSanPham.Columns[0].HeaderText = "Mã hàng";
			dgvSanPham.Columns[1].HeaderText = "Tên hàng";
			dgvSanPham.Columns[2].HeaderText = "Đơn giá bán";
			dgvSanPham.Columns[3].HeaderText = null;

			dgvSanPham.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvSanPham.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvSanPham.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvSanPham.Columns[0].Width = 170;
			dgvSanPham.Columns[1].Width = 240;
			dgvSanPham.Columns[2].Width = 180;
			dgvSanPham.Columns[3].Width = 0;

			dgvSanPham.AllowUserToAddRows = false;
			dgvSanPham.EditMode = DataGridViewEditMode.EditProgrammatically;
		}
		private void ClearInputFields()
		{
			txtMa.Text = "";
			txtTenHang.Text = "";
			txtGia.Text = "0";
			txtGia.Enabled = true;
			picAnh.Image = null;

			LoadData();
		}
		private void btnBoQua_Click(object sender, EventArgs e)
		{
			ClearInputFields();
		}
	}
}
