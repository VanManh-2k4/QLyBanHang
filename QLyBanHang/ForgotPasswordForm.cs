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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BTLonLTTQ_1
{
    public partial class ForgotPasswordForm : Form
    {
        public ForgotPasswordForm()
        {
            InitializeComponent();
        }

        private void btnQuen_Click(object sender, EventArgs e)
        {
			string username = txtUser.Text.Trim(); 

			if (string.IsNullOrEmpty(username))
			{
				MessageBox.Show("Vui lòng nhập Tên người dùng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			string sql = "SELECT Password FROM Users WHERE Username = @Username";

			var parameters = new Dictionary<string, object>
			{
				{ "@Username", username }
			};

			try
			{
				object result = DataAccess.ExecuteScalar(sql, parameters);

				if (result != null)
				{
					string password = result.ToString();
					MessageBox.Show("Mật khẩu của bạn là: " + password, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					this.Close(); 
				}
				else
				{
					MessageBox.Show("Tên người dùng không tồn tại trong hệ thống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}


		}

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnQuen.PerformClick();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {

        }
    }
}
