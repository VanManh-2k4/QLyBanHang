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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
           
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
			string username = txtUser.Text;
			string password = txtPass.Text;

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin (Tên người dùng, Mật khẩu).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUser.Focus();
				return;
			}

			if (username == "admin" && password == "123")
			{
				MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				this.Hide();
				FormMain mainForm = new FormMain(); 
				mainForm.ShowDialog();
				this.Close();
			}
			else
			{
				MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}

		}
		
		

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormLogin_Activated(object sender, EventArgs e)
        {
            txtUser.Focus();
        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                txtPass.Focus(); 
                e.Handled = true; 
            }
        }

		private void btnTogglePassword_Click(object sender, EventArgs e)
		{
			if (txtPass.UseSystemPasswordChar)
			{
				txtPass.UseSystemPasswordChar = false;
				btnTogglePassword.Image = Properties.Resources.eye_closed; 
			}
			else
			{
				txtPass.UseSystemPasswordChar = true;
				btnTogglePassword.Image = Properties.Resources.eye_open; 
			}
		}

		private void txtPass_TextChanged(object sender, EventArgs e)
		{
			txtPass.UseSystemPasswordChar = true;
			btnTogglePassword.Image = Properties.Resources.eye_open;
		}
	}
}
