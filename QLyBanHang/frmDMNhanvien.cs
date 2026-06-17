using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static BTLonLTTQ_1.frmDMHang;

namespace BTLonLTTQ_1
{
    public partial class frmDMNhanvien : Form
    {
        DataTable tblNV;
        public frmDMNhanvien()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormMain mainForm = (FormMain)this.Owner;
            mainForm.ResetForm();
        }

        private void frmDMNhanvien_Load(object sender, EventArgs e)
        {
            txtMaNhanVien.Enabled = false;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            txtMaNhanVien.KeyDown += new KeyEventHandler(txtMaNhanVien_KeyDown);
            txtTenNhanVien.KeyDown += new KeyEventHandler(txtTenNhanVien_KeyDown);
            cbGioiTinh.KeyDown += new KeyEventHandler(cbGioiTinh_KeyDown);
            txtDiaChi.KeyDown += new KeyEventHandler(txtDiaChi_KeyDown);
            mtbDienThoai.KeyDown += new KeyEventHandler(mtbDienThoai_KeyDown);
            txtNgaySinh.KeyDown += new KeyEventHandler(txtNgaySinh_KeyDown);

            LoadDataGridView();
        }

        public void LoadDataGridView()
        {
            string sql = "SELECT MaNhanVien, TenNhanVien, GioiTinh, DiaChi, DienThoai, NgaySinh FROM tblNhanVien";
            tblNV = DataAccess.GetDataToTable(sql); 
            dgvNhanVien.DataSource = tblNV;
            dgvNhanVien.Columns[0].HeaderText = "Mã nhân viên";
            dgvNhanVien.Columns[1].HeaderText = "Tên nhân viên";
            dgvNhanVien.Columns[2].HeaderText = "Giới tính";
            dgvNhanVien.Columns[3].HeaderText = "Địa chỉ";
            dgvNhanVien.Columns[4].HeaderText = "Điện thoại";
            dgvNhanVien.Columns[5].HeaderText = "Ngày sinh";

			dgvNhanVien.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvNhanVien.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvNhanVien.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;


			dgvNhanVien.Columns[0].Width = 150;
            dgvNhanVien.Columns[1].Width = 160;
            dgvNhanVien.Columns[2].Width = 115;
            dgvNhanVien.Columns[3].Width = 181;
            dgvNhanVien.Columns[4].Width = 120;
            dgvNhanVien.Columns[5].Width = 120;

            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void ClearInputFields()
        {
            txtMaNhanVien.Text = "";
            txtTenNhanVien.Text = "";
            txtDiaChi.Text = "";
            cbGioiTinh.Text = "";
            txtNgaySinh.Text = "";
            mtbDienThoai.Text = "";
        }
        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvNhanVien_Click(object sender, EventArgs e)
        {
			if (btnThem.Enabled == false)
			{
				MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				txtMaNhanVien.Focus();
				return;
			}
			if (tblNV.Rows.Count == 0)
			{
				MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			txtMaNhanVien.Text = dgvNhanVien.CurrentRow.Cells["MaNhanVien"].Value.ToString();
			txtTenNhanVien.Text = dgvNhanVien.CurrentRow.Cells["TenNhanVien"].Value.ToString();
			cbGioiTinh.Text = dgvNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString();
			txtDiaChi.Text = dgvNhanVien.CurrentRow.Cells["DiaChi"].Value.ToString();
			mtbDienThoai.Text = dgvNhanVien.CurrentRow.Cells["DienThoai"].Value.ToString();

			txtNgaySinh.Value = Convert.ToDateTime(dgvNhanVien.CurrentRow.Cells["NgaySinh"].Value);

			btnSua.Enabled = true;
			btnXoa.Enabled = true;
		}

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ClearInputFields();
            txtMaNhanVien.Enabled = true;
            txtMaNhanVien.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
			string sql;
			if (string.IsNullOrEmpty(txtMaNhanVien.Text))
			{
				MessageBox.Show("Vui lòng nhập mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtMaNhanVien.Focus();
				return;
			}

			if (string.IsNullOrEmpty(txtTenNhanVien.Text))
			{
				MessageBox.Show("Vui lòng nhập tên nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtTenNhanVien.Focus();
				return;
			}

			if (string.IsNullOrEmpty(txtDiaChi.Text))
			{
				MessageBox.Show("Vui lòng nhập địa chỉ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtDiaChi.Focus();
				return;
			}

			if (cbGioiTinh.SelectedItem == null)
			{
				MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cbGioiTinh.Focus();
				return;
			}

			if (!mtbDienThoai.MaskFull)
			{
				MessageBox.Show("Vui lòng nhập đầy đủ số điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				mtbDienThoai.Focus();
				return;
			}

			// Kiểm tra ngày sinh
			if (txtNgaySinh.Value == null)
			{
				MessageBox.Show("Vui lòng nhập ngày sinh.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNgaySinh.Focus();
				return;
			}

			string ngaySinh = txtNgaySinh.Value.ToString("yyyy-MM-dd"); 

			string maNhanVien = txtMaNhanVien.Text.Trim();
			string tenNhanVien = txtTenNhanVien.Text.Trim();
			string diaChi = txtDiaChi.Text.Trim();
			string gioiTinh = cbGioiTinh.SelectedItem.ToString();
			string dienThoai = mtbDienThoai.Text;

			sql = "SELECT MaNhanVien FROM tblNhanVien WHERE MaNhanVien=N'" + txtMaNhanVien.Text.Trim() + "'";
			if (DataAccess.CheckKey(sql))
			{
				MessageBox.Show("Mã nhân viên này đã tồn tại, bạn phải chọn mã nhân viên khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				txtMaNhanVien.Focus();
				return;
			}

			sql = $"INSERT INTO tblNhanVien (MaNhanVien, TenNhanVien, DiaChi, GioiTinh, DienThoai, NgaySinh) " +
				  $"VALUES (N'{maNhanVien}', N'{tenNhanVien}', N'{diaChi}', N'{gioiTinh}', '{dienThoai}', '{ngaySinh}')";

			DataAccess.ExecuteSQL(sql);

			MessageBox.Show("Lưu thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

			LoadDataGridView(); 
			btnXoa.Enabled = true;
			btnThem.Enabled = true;
			btnSua.Enabled = true;
			btnBoQua.Enabled = false;
			btnLuu.Enabled = false;
			txtMaNhanVien.Enabled = false;

			ClearInputFields(); 

		}

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblNV.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaNhanVien.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE tblNhanVien WHERE MaNhanVien=N'" + txtMaNhanVien.Text + "'";
                DataAccess.ExecuteSQL(sql);
                LoadDataGridView();
                MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
			string sql;
			if (tblNV.Rows.Count == 0)
			{
				MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			if (string.IsNullOrEmpty(txtMaNhanVien.Text))
			{
				MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			if (string.IsNullOrEmpty(txtTenNhanVien.Text))
			{
				MessageBox.Show("Vui lòng nhập tên nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtTenNhanVien.Focus();
				return;
			}

			if (string.IsNullOrEmpty(txtDiaChi.Text))
			{
				MessageBox.Show("Vui lòng nhập địa chỉ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtDiaChi.Focus();
				return;
			}

			if (cbGioiTinh.SelectedItem == null)
			{
				MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cbGioiTinh.Focus();
				return;
			}

			if (!mtbDienThoai.MaskFull)
			{
				MessageBox.Show("Vui lòng nhập đầy đủ số điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				mtbDienThoai.Focus();
				return;
			}

			if (txtNgaySinh.Value == null)
			{
				MessageBox.Show("Vui lòng nhập ngày sinh.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNgaySinh.Focus();
				return;
			}

			sql = $"UPDATE tblNhanVien SET " +
				  $"TenNhanVien = N'{txtTenNhanVien.Text.Trim()}', " +
				  $"DiaChi = N'{txtDiaChi.Text.Trim()}', " +
				  $"DienThoai = '{mtbDienThoai.Text}', " +
				  $"GioiTinh = N'{cbGioiTinh.SelectedItem.ToString()}', " +
				  $"NgaySinh = N'{txtNgaySinh.Value.ToString("yyyy-MM-dd")}' " +
				  $"WHERE MaNhanVien = '{txtMaNhanVien.Text.Trim()}'";

			DataAccess.ExecuteSQL(sql); 

			MessageBox.Show("Đã sửa thông tin nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

			LoadDataGridView(); 
			ClearInputFields(); 
		}

        private void btnBoQua_Click(object sender, EventArgs e)
        {

            ClearInputFields();
            btnBoQua.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaNhanVien.Enabled = false;
        }

        private void txtMaNhanVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtTenNhanVien.Focus();       
            }
        }

        private void txtTenNhanVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                cbGioiTinh.Focus();        
            }
        }

        private void cbGioiTinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
                txtDiaChi.Focus();       
            }
        }

        private void txtDiaChi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                mtbDienThoai.Focus();       
            }
        }

        private void mtbDienThoai_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
                txtNgaySinh.Focus();        
            }
        }

        private void txtNgaySinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLuu.Focus();       
            }
        }
    }
}
