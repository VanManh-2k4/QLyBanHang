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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmDMNhanvien productForm = new frmDMNhanvien();
            productForm.Owner = this; 
            OpenChildForm(productForm);
            txtText.Text = "NHÂN VIÊN";
            SetButtonColor(btnNhanVien);
            ResetButtonColors(new Button[] { btnSanpham, btnKhachHang,   btnDoanhthu, btnOut, btnThoat });
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

           

        }

        private void btnSanpham_Click(object sender, EventArgs e)
        {
            frmDMHang productForm = new frmDMHang();
            productForm.Owner = this; 
            OpenChildForm(productForm);
            txtText.Text = "NHÀ KHO";
            SetButtonColor(btnSanpham);
            ResetButtonColors(new Button[] { btnNhanVien, btnKhachHang,   btnDoanhthu, btnOut, btnThoat });
        }

        private void btnHoadon_Click(object sender, EventArgs e)
        {
            
        }

        private void btnDoanhthu_Click(object sender, EventArgs e)
        {
            frmDoanhThu productForm = new frmDoanhThu();
            productForm.Owner = this;
            OpenChildForm(productForm);
            txtText.Text = "DOANH THU";
            SetButtonColor(btnDoanhthu);
            ResetButtonColors(new Button[] { btnNhanVien, btnKhachHang,   btnSanpham, btnOut, btnThoat });
        }


        private void btnOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                FormMainLogin formLogin = new FormMainLogin();
                formLogin.ShowDialog();
                this.Hide();
            }
            SetButtonColor(btnOut);
            ResetButtonColors(new Button[] { btnNhanVien,btnKhachHang,    btnDoanhthu, btnSanpham, btnThoat });
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
			DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				Application.Exit();
			}
			SetButtonColor(btnThoat);
		}

        private void SetButtonColor(Button button)
        {
            button.BackColor = Color.LightBlue; 
        }

        private void ResetButtonColors(Button[] buttons)
        {
            foreach (var btn in buttons)
            {
                btn.BackColor = SystemColors.ButtonFace; 
            }
        }

        public void ResetForm()
        {
            txtText.Text = "QUẢN LÝ KINH DOANH"; 
            ResetButtonColors(new Button[] { btnSanpham, btnNhanVien, btnKhachHang,   btnDoanhthu, btnOut, btnThoat });
        }

		private void panel_Body_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btnKhachHang_Click(object sender, EventArgs e)
		{
			frmDMKhachHang productForm = new frmDMKhachHang();
			productForm.Owner = this;
			OpenChildForm(productForm);
			txtText.Text = "KHÁCH HÀNG";
			SetButtonColor(btnKhachHang);
			ResetButtonColors(new Button[] { btnSanpham, btnNhanVien, btnDoanhthu, btnOut, btnThoat });
		}
	}
}
