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
using BTLonLTTQ_1.Properties;
using System.Globalization;

namespace BTLonLTTQ_1
{
    public partial class frmDMHang : Form
    {

        public frmDMHang()
        {
            InitializeComponent();
        }

        private void frmDMHang_Load(object sender, EventArgs e)
        {
            txtMaHang.Enabled = false;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            LoadData();

            txtMaHang.KeyDown += new KeyEventHandler(txtMaHang_KeyDown);
            txtTenHang.KeyDown += new KeyEventHandler(txtTenHang_KeyDown);
            txtSoLuong.KeyDown += new KeyEventHandler(txtSoLuong_KeyDown);
            txtDonGiaNhap.KeyDown += new KeyEventHandler(txtDonGiaBan_KeyDown);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        DataTable tblH;
        private void LoadData()
        {

            string sql;
            sql = "SELECT * from tblHang";
            tblH = DataAccess.GetDataToTable(sql);
            dgvHang.DataSource = tblH;
            dgvHang.Columns[0].HeaderText = "Mã sản phẩm";
            dgvHang.Columns[1].HeaderText = "Tên sản phẩm";
            dgvHang.Columns[2].HeaderText = "Số lượng";
            dgvHang.Columns[3].HeaderText = "Đơn giá nhập";
			dgvHang.Columns[6].HeaderText = "Đơn giá bán";  

			dgvHang.Columns["Anh"].Visible = false;
			dgvHang.Columns["ThanhTien"].Visible = false;


			dgvHang.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvHang.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvHang.Columns[6].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;


			dgvHang.Columns[0].Width = 140;
            dgvHang.Columns[1].Width = 150;
            dgvHang.Columns[2].Width = 170;
            dgvHang.Columns[3].Width = 185;
			dgvHang.Columns[6].Width = 160;  




			dgvHang.AllowUserToAddRows = false;
            dgvHang.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picAnh.Image = Image.FromFile(openFileDialog.FileName);
                txtAnh.Text = openFileDialog.FileName;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;

            // Kiểm tra các ô bắt buộc phải nhập
            if (txtMaHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }
            if (txtTenHang.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenHang.Focus();
                return;
            }
            if (txtSoLuong.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập số lượng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoLuong.Focus();
                return;
            }
            if (txtDonGiaNhap.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đơn giá nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDonGiaNhap.Focus();
                return;
            }
            if (txtDonGiaBan.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đơn giá bán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDonGiaBan.Focus();
                return;
            }
            if (txtAnh.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn ảnh minh họa cho hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnOpen.Focus();
                return;
            }

            // Kiểm tra số lượng hợp lệ
            if (!decimal.TryParse(txtSoLuong.Text.Trim(), out decimal soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là một số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            // Kiểm tra đơn giá nhập hợp lệ
            if (!decimal.TryParse(txtDonGiaNhap.Text.Trim(), out decimal donGiaNhap) || donGiaNhap <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải là một số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGiaNhap.Focus();
                return;
            }

            // Kiểm tra đơn giá bán hợp lệ
            if (!decimal.TryParse(txtDonGiaBan.Text.Trim(), out decimal donGiaBan) || donGiaBan <= 0)
            {
                MessageBox.Show("Đơn giá bán phải là một số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGiaBan.Focus();
                return;
            }

            // Kiểm tra xem sản phẩm đã tồn tại chưa
            sql = "SELECT * FROM tblHang WHERE MaHang = N'" + txtMaHang.Text.Trim() + "' OR TenHang = N'" + txtTenHang.Text.Trim() + "'";
            DataTable existingProduct = DataAccess.GetDataToTable(sql);

            if (existingProduct.Rows.Count > 0)
            {
                MessageBox.Show("Sản phẩm này đã có trong kho! Bạn có thể sửa thông tin và lưu lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                DataRow row = existingProduct.Rows[0];
                txtMaHang.Text = row["MaHang"].ToString();
                txtTenHang.Text = row["TenHang"].ToString();
                txtSoLuong.Text = row["SoLuong"].ToString();
                txtDonGiaNhap.Text = row["DonGiaNhap"].ToString();
                txtDonGiaBan.Text = row["DonGiaBan"].ToString();
                txtAnh.Text = row["Anh"].ToString();

                // Hiển thị ảnh nếu có
                if (!string.IsNullOrEmpty(txtAnh.Text))
                {
                    picAnh.Image = Image.FromFile(txtAnh.Text);
                }
                else
                {
                    picAnh.Image = null;
                }

                txtTenHang.Enabled = true;
                txtSoLuong.Enabled = true;
                txtDonGiaNhap.Enabled = true;
                txtDonGiaBan.Enabled = true;
                txtAnh.Enabled = true;
                btnOpen.Enabled = true;
                btnLuu.Enabled = true;
                return;
            }

            // Thêm mới sản phẩm vào cơ sở dữ liệu
            sql = "INSERT INTO tblHang(MaHang, TenHang, SoLuong, DonGiaNhap, DonGiaBan, Anh) VALUES(N'" +
                  txtMaHang.Text.Trim() + "', N'" + txtTenHang.Text.Trim() + "', " + soLuong + ", " +
                  donGiaNhap + ", " + donGiaBan + ", '" + txtAnh.Text + "')";

            DataAccess.ExecuteQuery(sql);
            LoadData();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnBoQua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaHang.Enabled = false;
            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearInputFields();
        }

        private void dgvHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvHang.Rows[e.RowIndex];
				txtMaHang.Text = row.Cells["MaHang"].Value.ToString();
				txtTenHang.Text = row.Cells["TenHang"].Value.ToString();
				txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
				decimal donGianhap;
				if (decimal.TryParse(row.Cells["DonGiaNhap"].Value?.ToString(), out donGianhap))
				{
					txtDonGiaNhap.Text = donGianhap.ToString("N0"); 
				}
				else
				{
					txtDonGiaNhap.Text = "0";
				}
				decimal donGiaBan;
				if (decimal.TryParse(row.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					txtDonGiaBan.Text = donGiaBan.ToString("N0");
				}
				else
				{
					txtDonGiaBan.Text = "0"; 
				}
				txtAnh.Text = row.Cells["Anh"].Value.ToString(); 
				if (!string.IsNullOrEmpty(txtAnh.Text))
				{
					picAnh.Image = Image.FromFile(txtAnh.Text); 
				}
				else
				{
					picAnh.Image = null;
				}
			}
		}
        private void ClearInputFields()
        {
			txtMaHang.Text = "";
			txtTenHang.Text = "";
			txtSoLuong.Text = "0";
			txtDonGiaNhap.Text = "0";
			txtDonGiaBan.Text= "0";
			txtSoLuong.Enabled = true;
			txtDonGiaNhap.Enabled = true;
			txtAnh.Text = "";
			picAnh.Image = null;
		}
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaHang.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
			if (MessageBox.Show("Bạn có muốn xoá bản ghi này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				try
				{
					string sqlDeleteRelated = "DELETE FROM tblDatHang WHERE MaHang = N'" + txtMaHang.Text + "'";
					DataAccess.ExecuteNonQuery(sqlDeleteRelated);
					string sqlDeleteRelate = "DELETE FROM tblGioHang WHERE MaHang = N'" + txtMaHang.Text + "'";
					DataAccess.ExecuteNonQuery(sqlDeleteRelate);
					string sqlDeleteRe = "DELETE FROM tblNhanHang WHERE MaHang = N'" + txtMaHang.Text + "'";
					DataAccess.ExecuteNonQuery(sqlDeleteRe);

					string sqlDelete = "DELETE FROM tblHang WHERE MaHang = N'" + txtMaHang.Text + "'";
					DataAccess.ExecuteNonQuery(sqlDelete);

					LoadData();
					ClearInputFields();
					MessageBox.Show("Xóa bản ghi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}

		}

		private void txtMaHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
                txtTenHang.Focus();      
            }
        }

        private void txtTenHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtSoLuong.Focus();
            }
        }

        private void txtSoLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtDonGiaNhap.Focus();
            }
        }

        private void txtAnh_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDonGiaBan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDonGiaBan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtDonGiaBan.Focus();
            }
        }

        private void txtAnh_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;

            // Kiểm tra danh sách dữ liệu có trống không
            if (tblH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Kiểm tra xem mã hàng đã được chọn chưa
            if (string.IsNullOrEmpty(txtMaHang.Text))
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHang.Focus();
                return;
            }

            // Kiểm tra tên hàng không được để trống
            if (string.IsNullOrEmpty(txtTenHang.Text.Trim()))
            {
                MessageBox.Show("Bạn phải nhập tên hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenHang.Focus();
                return;
            }

            // Kiểm tra số lượng không được để trống và phải là số dương
            if (string.IsNullOrEmpty(txtSoLuong.Text.Trim()) || !decimal.TryParse(txtSoLuong.Text.Trim(), out decimal soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là một số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            // Kiểm tra đơn giá nhập không được để trống và phải là số dương
            if (string.IsNullOrEmpty(txtDonGiaNhap.Text.Trim()) || !decimal.TryParse(txtDonGiaNhap.Text.Trim(), out decimal donGiaNhap) || donGiaNhap <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải là một số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGiaNhap.Focus();
                return;
            }

            // Kiểm tra đơn giá bán không được để trống và phải là số dương
            if (string.IsNullOrEmpty(txtDonGiaBan.Text.Trim()) || !decimal.TryParse(txtDonGiaBan.Text.Trim(), out decimal donGiaBan) || donGiaBan <= 0)
            {
                MessageBox.Show("Đơn giá bán phải là một số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGiaBan.Focus();
                return;
            }

            // Kiểm tra ảnh không được để trống
            if (string.IsNullOrEmpty(txtAnh.Text.Trim()))
            {
                MessageBox.Show("Bạn phải thêm ảnh minh họa cho hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAnh.Focus();
                return;
            }

            // Cập nhật dữ liệu vào cơ sở dữ liệu
            sql = "UPDATE tblHang SET TenHang = N'" + txtTenHang.Text.Trim() +
                  "', SoLuong = " + soLuong +
                  ", DonGiaNhap = " + donGiaNhap +
                  ", DonGiaBan = " + donGiaBan +
                  ", Anh = '" + txtAnh.Text + "' WHERE MaHang = N'" + txtMaHang.Text + "'";

            DataAccess.GetDataToTable(sql);
            LoadData();
            MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Xóa các trường nhập liệu sau khi cập nhật
            ClearInputFields();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
           
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ClearInputFields();
            txtMaHang.Enabled = true;
            txtMaHang.Focus();
            txtSoLuong.Enabled = true;   
            txtDonGiaNhap.Enabled = true; 
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnThem.Enabled = true;
            btnBoQua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaHang.Enabled = false;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql;

            if (txtTenHang.Text == "")
            {
                MessageBox.Show("Bạn hãy nhập điều kiện tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            sql = "SELECT * from tblHang WHERE 1=1";
            if (txtTenHang.Text != "")
            {
                sql += " AND TenHang COLLATE Vietnamese_CI_AI LIKE N'%" + txtTenHang.Text + "%'"; 
            }

            tblH = DataAccess.GetDataToTable(sql);

            if (tblH.Rows.Count == 0)
                MessageBox.Show("Không có bản ghi thoả mãn điều kiện tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Có " + tblH.Rows.Count + " bản ghi thoả mãn điều kiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dgvHang.DataSource = tblH;
            ClearInputFields();


        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            string sql;
            sql = "SELECT MaHang,TenHang,SoLuong,DonGiaNhap,Anh FROM tblHang";
            tblH = DataAccess.GetDataToTable(sql);
            dgvHang.DataSource = tblH;
            LoadData();
            btnThem.Enabled = true; 
            btnSua.Enabled = true;  
            btnXoa.Enabled = true;
        }


        private void ResetButtonColors(Button[] buttons)
        {
            foreach (var btn in buttons)
            {
                btn.BackColor = SystemColors.ButtonFace; 
            }
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormMain mainForm = (FormMain)this.Owner;
            mainForm.ResetForm();
        }

		private void picAnh_Click(object sender, EventArgs e)
		{

		}

		private void txtDonGiaNhap_Leave(object sender, EventArgs e)
		{

		}

		private void txtDonGiaBan_KeyDown_1(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				btnOpen.Focus();
			}
		}
	}
}
