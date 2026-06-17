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
	public partial class FormLoginKhach : Form
	{
		public FormLoginKhach()
		{
			InitializeComponent();
		}

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim(); 

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin (Tên người dùng, Mật khẩu).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            string sql = "SELECT COUNT(1) FROM Users WHERE Username = @Username AND Password = @Password";

            var parameters = new Dictionary<string, object>
    {
        { "@Username", username },
        { "@Password", password }
    };

            try
            {
                object result = DataAccess.ExecuteScalar(sql, parameters);

                if (Convert.ToInt32(result) == 1) 
                {
                    string userIdQuery = "SELECT UserID FROM Users WHERE Username = @Username AND Password = @Password";
                    var userId = DataAccess.ExecuteScalar(userIdQuery, parameters);

                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide(); 
                    frmMainClient mainForm = new frmMainClient(Convert.ToInt32(userId)); 
                    mainForm.ShowDialog(); 
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnRegister_Click(object sender, EventArgs e)
		{
			this.Hide();
			FormRegister registerForm = new FormRegister();
			registerForm.ShowDialog();
			this.Show();
		}

		private void btnQuen_Click(object sender, EventArgs e)
		{
			this.Hide();
			ForgotPasswordForm forgotPasswordForm = new ForgotPasswordForm();
			forgotPasswordForm.ShowDialog();
			this.Show();
		}

		private void FormLoginKhach_Activated(object sender, EventArgs e)
		{
			txtUserName.Focus();
		}

		private void txtUser_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				txtPassword.Focus();
				e.Handled = true;
			}
		}

		private void txtPass_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				btnLogin.PerformClick();
			}
		}

		private void FormLoginKhach_Load(object sender, EventArgs e)
		{

		}

		private void txtPassword_TextChanged(object sender, EventArgs e)
		{
			txtPassword.UseSystemPasswordChar = true;
			btnTogglePassword.Image = Properties.Resources.eye_open;
		}

		private void btnTogglePassword_Click(object sender, EventArgs e)
		{
			if (txtPassword.UseSystemPasswordChar)
			{
				txtPassword.UseSystemPasswordChar = false;
				btnTogglePassword.Image = Properties.Resources.eye_closed; 
			}
			else
			{
				txtPassword.UseSystemPasswordChar = true;
				btnTogglePassword.Image = Properties.Resources.eye_open; 
			}
		}
	}
}
