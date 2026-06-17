namespace BTLonLTTQ_1
{
    partial class ForgotPasswordForm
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
			this.txtUser = new System.Windows.Forms.TextBox();
			this.btnQuen = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(48, 139);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(158, 27);
			this.label1.TabIndex = 0;
			this.label1.Text = "Tên người dùng";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// txtUser
			// 
			this.txtUser.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtUser.Location = new System.Drawing.Point(249, 141);
			this.txtUser.Name = "txtUser";
			this.txtUser.Size = new System.Drawing.Size(214, 34);
			this.txtUser.TabIndex = 1;
			this.txtUser.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUser_KeyDown);
			// 
			// btnQuen
			// 
			this.btnQuen.Font = new System.Drawing.Font("Palatino Linotype", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnQuen.Location = new System.Drawing.Point(155, 231);
			this.btnQuen.Name = "btnQuen";
			this.btnQuen.Size = new System.Drawing.Size(202, 42);
			this.btnQuen.TabIndex = 2;
			this.btnQuen.Text = "Quên mật khẩu";
			this.btnQuen.UseVisualStyleBackColor = true;
			this.btnQuen.Click += new System.EventHandler(this.btnQuen_Click);
			// 
			// ForgotPasswordForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.InactiveCaption;
			this.ClientSize = new System.Drawing.Size(550, 423);
			this.Controls.Add(this.btnQuen);
			this.Controls.Add(this.txtUser);
			this.Controls.Add(this.label1);
			this.Name = "ForgotPasswordForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quên mật khẩu";
			this.Load += new System.EventHandler(this.ForgotPasswordForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Button btnQuen;
    }
}