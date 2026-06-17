using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BTLonLTTQ_1
{
	public partial class frmMainClient : Form
	{
		private int UserID;
		public frmMainClient(int userId)
		{
			InitializeComponent();
			this.WindowState = FormWindowState.Maximized;
			this.UserID = userId;
			
		}
		private Form currentFormChild;
		public void OpenChildForm(Form childForm)
		{
			if (currentFormChild != null)
			{
				currentFormChild.Close();
			}
			currentFormChild = childForm;
			childForm.TopLevel = false;
			childForm.FormBorderStyle = FormBorderStyle.None;
			childForm.Dock = DockStyle.Fill;
			panel_Body.Controls.Add(childForm);
			panel_Body.Tag = childForm;
			childForm.BringToFront();
			childForm.Show();
		}

		private void frmMainClient_Load(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Maximized;
		}

		private void btnSanPham_Click(object sender, EventArgs e)
		{
			frmSanPham productForm = new frmSanPham(this, UserID);
			productForm.Owner = this; // Thiết lập form cha
			OpenChildForm(productForm);
			txtText.Text = "SẢN PHẨM";
			SetButtonColor(btnSanPham);
			ResetButtonColors(new Button[] { btnGioHang, btnDonHang, btnOut, btnThoat });
		}
		private void SetButtonColor(Button button)
		{
			button.BackColor = Color.LightBlue; // Hoặc màu bạn muốn
		}

		private void ResetButtonColors(Button[] buttons)
		{
			foreach (var btn in buttons)
			{
				btn.BackColor = SystemColors.ButtonFace; // Màu mặc định
			}
		}

		public void ResetForm()
		{
			ResetButtonColors(new Button[] { btnSanPham, btnGioHang, btnDonHang, btnOut, btnThoat });
		}

		private void btnGioHang_Click(object sender, EventArgs e)
		{
			frmGioHang productForm = new frmGioHang(this , UserID);
			productForm.Owner = this; // Thiết lập form cha
			OpenChildForm(productForm);
			txtText.Text = "GIỎ HÀNG";
			SetButtonColor(btnGioHang);
			ResetButtonColors(new Button[] {btnSanPham, btnDonHang, btnOut, btnThoat });
		}

		private void btnDonHang_Click(object sender, EventArgs e)
		{
			frmDonHang productForm = new frmDonHang(UserID);
			productForm.Owner = this; // Thiết lập form cha
			OpenChildForm(productForm);
			txtText.Text = "ĐƠN HÀNG";
			SetButtonColor(btnDonHang);
			ResetButtonColors(new Button[] { btnSanPham, btnGioHang, btnOut, btnThoat });
		}

		private void btnOut_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			// Nếu người dùng chọn "Yes", chuyển về form đăng nhập
			if (result == DialogResult.Yes)
			{
				this.Close();
				FormMainLogin formLogin = new FormMainLogin();
				formLogin.ShowDialog();
				this.Hide();
			}
			SetButtonColor(btnOut);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				// Đóng toàn bộ ứng dụng nếu người dùng chọn "Yes"
				Application.Exit();
			}
			SetButtonColor(btnThoat);
		}
	}
}
