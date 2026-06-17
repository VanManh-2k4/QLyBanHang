namespace BTLonLTTQ_1
{
	partial class FormMainLogin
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
			this.btnAdmin = new System.Windows.Forms.Button();
			this.btnKhach = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.White;
			this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(178, 72);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(195, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Loại người dùng";
			// 
			// btnAdmin
			// 
			this.btnAdmin.BackColor = System.Drawing.Color.White;
			this.btnAdmin.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAdmin.Location = new System.Drawing.Point(66, 162);
			this.btnAdmin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnAdmin.Name = "btnAdmin";
			this.btnAdmin.Size = new System.Drawing.Size(153, 51);
			this.btnAdmin.TabIndex = 1;
			this.btnAdmin.Text = "Admin";
			this.btnAdmin.UseVisualStyleBackColor = false;
			this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
			// 
			// btnKhach
			// 
			this.btnKhach.BackColor = System.Drawing.Color.White;
			this.btnKhach.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnKhach.Location = new System.Drawing.Point(290, 162);
			this.btnKhach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnKhach.Name = "btnKhach";
			this.btnKhach.Size = new System.Drawing.Size(204, 51);
			this.btnKhach.TabIndex = 1;
			this.btnKhach.Text = "Khách hàng";
			this.btnKhach.UseVisualStyleBackColor = false;
			this.btnKhach.Click += new System.EventHandler(this.btnKhach_Click);
			// 
			// FormMainLogin
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.ClientSize = new System.Drawing.Size(562, 394);
			this.Controls.Add(this.btnKhach);
			this.Controls.Add(this.btnAdmin);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "FormMainLogin";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "FormMainLogin";
			this.Load += new System.EventHandler(this.FormMainLogin_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnAdmin;
		private System.Windows.Forms.Button btnKhach;
	}
}