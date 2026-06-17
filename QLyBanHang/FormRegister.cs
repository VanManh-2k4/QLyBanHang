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
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }
		private bool IsValidEmail(string email)
		{
			try
			{
				var addr = new System.Net.Mail.MailAddress(email);
				return addr.Address == email;
			}
			catch
			{
				return false;
			}
		}

		private bool IsValidPassword(string password)
		{
			return password.Length >= 8 && password.Any(char.IsLetter) && password.Any(char.IsDigit);
		}


		private void button1_Click(object sender, EventArgs e)
        {
			string username = txtUsername.Text;
			string password = txtPassword.Text;
			string email = txtEmail.Text;
			string ten = txtTen.Text;
			string soDienThoai = txtSoDienThoai.Text;

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(soDienThoai))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin (Tên người dùng, Mật khẩu, Email, Tên, Số điện thoại).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUsername.Focus();
				return;
			}
			if (!IsValidEmail(email))
			{
				MessageBox.Show("Email không hợp lệ. Vui lòng nhập email đúng định dạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtEmail.Focus();
				return;
			}
			if (!IsValidPassword(password))
			{
				MessageBox.Show("Mật khẩu phải có ít nhất 8 ký tự và chứa cả chữ cái và số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtPassword.Focus();
				return;
			}
			string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @Username OR Email = @Email";
			var parameters = new Dictionary<string, object>
			{
				{ "@Username", username },
				{ "@Email", email }
			};
			int count = Convert.ToInt32(DataAccess.ExecuteScalar(checkSql, parameters));
			if (count > 0)
			{
				MessageBox.Show("Username hoặc Email đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUsername.Focus();
				return;
			}

			string insertSql = "INSERT INTO Users (Username, Password, Email, Ten, SoDienThoai) VALUES (@Username, @Password, @Email, @Ten, @SoDienThoai)";
			var insertParams = new Dictionary<string, object>
			{
				{ "@Username", username },
				{ "@Password", password }, 
                { "@Email", email },
				{ "@Ten", ten },
				{ "@SoDienThoai", soDienThoai }
			};

			int rowsAffected = DataAccess.ExecuteNonQuery(insertSql, insertParams);
			if (rowsAffected > 0)
			{
				MessageBox.Show("Đăng ký thành công!");
				FormLogin formLogin = new FormLogin();
				formLogin.Show(); 
				this.Close();
			}
			else
			{
				MessageBox.Show("Đăng ký thất bại. Vui lòng thử lại sau.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.Handled = true;
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
                e.Handled = true;
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        private void FormRegister_Activated(object sender, EventArgs e)
        {
            txtTen.Focus();
        }

        private void FormRegister_Resize(object sender, EventArgs e)
        {
            int originalX = this.Location.X;
            int originalY = this.Location.Y;
            this.Location = new Point(originalX, originalY);
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }

		private void txtTen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				txtSoDienThoai.Focus();
				e.Handled = true;
			}
		}

		private void txtSoDienThoai_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				txtUsername.Focus();
				e.Handled = true;
			}
		}
	}
}
