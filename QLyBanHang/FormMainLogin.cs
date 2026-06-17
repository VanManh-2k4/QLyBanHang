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
	public partial class FormMainLogin : Form
	{
		public FormMainLogin()
		{
			InitializeComponent();
		}

		private void btnAdmin_Click(object sender, EventArgs e)
		{
			FormLogin formLogin = new FormLogin();
			this.Hide(); 
			formLogin.ShowDialog(); 
			this.Show();
		}

		private void btnKhach_Click(object sender, EventArgs e)
		{
			FormLoginKhach khach = new FormLoginKhach();
			this.Hide();  
			khach.ShowDialog();
			this.Show();
		}

        private void FormMainLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
