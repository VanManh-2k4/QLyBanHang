namespace BTLonLTTQ_1
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtUser = new System.Windows.Forms.TextBox();
			this.txtPass = new System.Windows.Forms.TextBox();
			this.btnLogin = new System.Windows.Forms.Button();
			this.btnTogglePassword = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(42, 95);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(158, 27);
			this.label1.TabIndex = 0;
			this.label1.Text = "Tên người dùng";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(42, 163);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 27);
			this.label2.TabIndex = 0;
			this.label2.Text = "Mật khẩu";
			// 
			// txtUser
			// 
			this.txtUser.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtUser.Location = new System.Drawing.Point(245, 90);
			this.txtUser.Name = "txtUser";
			this.txtUser.Size = new System.Drawing.Size(200, 34);
			this.txtUser.TabIndex = 1;
			this.txtUser.TextChanged += new System.EventHandler(this.txtUser_TextChanged);
			this.txtUser.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUser_KeyDown);
			// 
			// txtPass
			// 
			this.txtPass.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtPass.Location = new System.Drawing.Point(245, 158);
			this.txtPass.Name = "txtPass";
			this.txtPass.Size = new System.Drawing.Size(200, 34);
			this.txtPass.TabIndex = 1;
			this.txtPass.UseSystemPasswordChar = true;
			this.txtPass.TextChanged += new System.EventHandler(this.txtPass_TextChanged);
			this.txtPass.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPass_KeyDown);
			// 
			// btnLogin
			// 
			this.btnLogin.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLogin.Location = new System.Drawing.Point(202, 251);
			this.btnLogin.Name = "btnLogin";
			this.btnLogin.Size = new System.Drawing.Size(144, 40);
			this.btnLogin.TabIndex = 2;
			this.btnLogin.Text = "Đăng nhập";
			this.btnLogin.UseVisualStyleBackColor = true;
			this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
			// 
			// btnTogglePassword
			// 
			this.btnTogglePassword.BackColor = System.Drawing.SystemColors.Window;
			this.btnTogglePassword.FlatAppearance.BorderSize = 0;
			this.btnTogglePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnTogglePassword.Location = new System.Drawing.Point(404, 163);
			this.btnTogglePassword.Name = "btnTogglePassword";
			this.btnTogglePassword.Size = new System.Drawing.Size(31, 25);
			this.btnTogglePassword.TabIndex = 3;
			this.btnTogglePassword.UseVisualStyleBackColor = false;
			this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
			// 
			// FormLogin
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.InactiveCaption;
			this.ClientSize = new System.Drawing.Size(563, 394);
			this.Controls.Add(this.btnTogglePassword);
			this.Controls.Add(this.btnLogin);
			this.Controls.Add(this.txtPass);
			this.Controls.Add(this.txtUser);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FormLogin";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Admin";
			this.Activated += new System.EventHandler(this.FormLogin_Activated);
			this.Load += new System.EventHandler(this.FormLogin_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
		private System.Windows.Forms.Button btnTogglePassword;
	}
}

