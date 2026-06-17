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
    public partial class frmDMKhachHang : Form
    {
		DataTable tblUsers;
		public frmDMKhachHang()
        {
            InitializeComponent();
        }


        private void frmDMKhachHang_Load(object sender, EventArgs e)
        {
			LoadUserData();
		}
		private void LoadUserData()
		{
			string sql = "SELECT * FROM Users";
			tblUsers = DataAccess.GetDataToTable(sql); 
			dgvKhachHang.DataSource = tblUsers;

			dgvKhachHang.Columns["Username"].HeaderText = "Tên đăng nhập";
			dgvKhachHang.Columns["Password"].HeaderText = "Mật khẩu";
			dgvKhachHang.Columns["Ten"].HeaderText = "Tên khách hàng";
			dgvKhachHang.Columns["Email"].HeaderText = "Email";
			dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
			dgvKhachHang.Columns["Password"].Visible = true;

			dgvKhachHang.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;



			dgvKhachHang.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvKhachHang.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvKhachHang.Columns[0].Width = 80;
			dgvKhachHang.Columns[1].Width = 100;
			dgvKhachHang.Columns[2].Width = 120;
			dgvKhachHang.Columns[3].Width = 160;
			dgvKhachHang.Columns[4].Width = 150;
			dgvKhachHang.Columns[5].Width = 100;

		}
		private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0) 
			{
				DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

				txtUsername.Text = row.Cells["Username"].Value.ToString();
				txtPassword.Text = row.Cells["Password"].Value.ToString(); 
				txtTen.Text = row.Cells["Ten"].Value.ToString();
				txtEmail.Text = row.Cells["Email"].Value.ToString();
				txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string username = txtUsername.Text;
			if (string.IsNullOrEmpty(username))
			{
				MessageBox.Show("Vui lòng chọn người dùng cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			DialogResult result = MessageBox.Show("Bạn chắc chắn muốn xóa người dùng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				string sql = "DELETE FROM Users WHERE Username = @Username";
				var parameters = new Dictionary<string, object>
		{
			{ "@Username", username }
		};

				try
				{
					DataAccess.ExecuteNonQuery(sql, parameters);
					MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					
					LoadUserData(); 
					ClearTextBoxes(); 
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				return;
			}
		}
		private void ClearTextBoxes()
		{
			txtUsername.Clear();
			txtPassword.Clear();
			txtTen.Clear();
			txtEmail.Clear();
			txtSoDienThoai.Clear();
		}

		private void btnDong_Click(object sender, EventArgs e)
		{
			this.Hide();
			FormMain mainForm = (FormMain)this.Owner;
			mainForm.ResetForm();
		}
	}
}
