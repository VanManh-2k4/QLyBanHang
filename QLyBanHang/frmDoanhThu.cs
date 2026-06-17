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
using Excel = Microsoft.Office.Interop.Excel;


namespace BTLonLTTQ_1
{
    public partial class frmDoanhThu : Form
    {
		
		public frmDoanhThu()
        {
            InitializeComponent();
        }

		private void btnDong_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormMain mainForm = (FormMain)this.Owner;
            mainForm.ResetForm();
        }

		private void frmDoanhThu_Load(object sender, EventArgs e)
		{
			LoadData();

		}

		private void LoadData()
		{
			string sql = @"
        SELECT MaHang, TenHang, DonGiaBan, SoLuong, NgayDatHang, 
               TenNguoiNhan, SoDienThoai, DiaChi, Anh, ThanhTien
        FROM tblNhanHang";

			DataTable tblNhanHang = DataAccess.ExecuteQuery(sql);

			dataGridViewDonHang.DataSource = tblNhanHang;
			dataGridViewDonHang.Columns[0].HeaderText = "Mã Sản Phẩm";
			dataGridViewDonHang.Columns[1].HeaderText = "Tên Sản Phẩm";
			dataGridViewDonHang.Columns[2].HeaderText = "Đơn Giá Bán";
			dataGridViewDonHang.Columns[3].HeaderText = "Số Lượng";
			dataGridViewDonHang.Columns[4].HeaderText = "Ngày Đặt Hàng";
			dataGridViewDonHang.Columns[5].HeaderText = "Tên Người Nhận";
			dataGridViewDonHang.Columns[6].HeaderText = "Số Điện Thoại";
			dataGridViewDonHang.Columns[7].HeaderText = "Địa Chỉ";
			dataGridViewDonHang.Columns[8].HeaderText = "Ảnh";
			dataGridViewDonHang.Columns[9].HeaderText = "Thành Tiền";

			for (int i = 0; i < dataGridViewDonHang.Columns.Count; i++)
			{
				dataGridViewDonHang.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridViewDonHang.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}

			dataGridViewDonHang.Columns[0].Width = 100;
			dataGridViewDonHang.Columns[1].Width = 150;
			dataGridViewDonHang.Columns[2].Width = 120;
			dataGridViewDonHang.Columns[3].Width = 90;
			dataGridViewDonHang.Columns[4].Width = 120;
			dataGridViewDonHang.Columns[5].Width = 150;
			dataGridViewDonHang.Columns[6].Width = 120;
			dataGridViewDonHang.Columns[7].Width = 200;
			dataGridViewDonHang.Columns[8].Width = 100;
			dataGridViewDonHang.Columns[9].Width = 120;

			dataGridViewDonHang.Columns[8].Visible = false;
			dataGridViewDonHang.AllowUserToAddRows = false;
			dataGridViewDonHang.EditMode = DataGridViewEditMode.EditProgrammatically;

			decimal tongDoanhThu = 0;
			foreach (DataGridViewRow row in dataGridViewDonHang.Rows)
			{
				if (row.Cells[9].Value != null && decimal.TryParse(row.Cells[9].Value.ToString(), out decimal thanhTien))
				{
					tongDoanhThu += thanhTien;
				}
			}

			lblTongDoanhThu.Text = "Tổng Doanh Thu: " + tongDoanhThu.ToString("#,0.##") + " VNĐ";
		}


		private void btnXuatExcel_Click(object sender, EventArgs e)
		{
			Excel.Application excelApp = new Excel.Application();
			excelApp.Visible = false;
			Excel.Workbook workbook = excelApp.Workbooks.Add();
			Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

			int colIndex = 1; 
			for (int i = 0; i < dataGridViewDonHang.Columns.Count; i++)
			{
				if (dataGridViewDonHang.Columns[i].HeaderText == "Ảnh")
					continue;

				worksheet.Cells[1, colIndex] = dataGridViewDonHang.Columns[i].HeaderText;
				colIndex++;
			}

			for (int i = 0; i < dataGridViewDonHang.Rows.Count; i++)
			{
				colIndex = 1; 
				for (int j = 0; j < dataGridViewDonHang.Columns.Count; j++)
				{
					if (dataGridViewDonHang.Columns[j].HeaderText == "Ảnh")
						continue;

					worksheet.Cells[i + 2, colIndex] = dataGridViewDonHang.Rows[i].Cells[j].Value;
					colIndex++;
				}
			}

			decimal tongDoanhThu = 0;
			foreach (DataGridViewRow row in dataGridViewDonHang.Rows)
			{
				if (row.Cells[9].Value != null && decimal.TryParse(row.Cells[9].Value.ToString(), out decimal thanhTien))
				{
					tongDoanhThu += thanhTien;
				}
			}

			int totalRowIndex = dataGridViewDonHang.Rows.Count + 2;
			worksheet.Cells[totalRowIndex, 4] = "Tổng doanh thu:";
			worksheet.Cells[totalRowIndex, 5] = tongDoanhThu;

			Excel.Range totalRange = worksheet.Range[$"D{totalRowIndex}", $"E{totalRowIndex}"];
			totalRange.Font.Bold = true;
			totalRange.Interior.Color = Excel.XlRgbColor.rgbLightYellow;
			totalRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

			worksheet.Cells[totalRowIndex, 5].NumberFormat = "#,##0 ₫";

			worksheet.Columns.AutoFit();

			string filePath = @"D:\DoanhThu.xlsx";

			try
			{
				workbook.SaveAs(filePath);
				MessageBox.Show("Dữ liệu đã được xuất ra file Excel thành công tại: " + filePath, "Thông báo");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xuất file Excel: " + ex.Message);
			}
			finally
			{
				workbook.Close(false);
				excelApp.Quit();

				System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
				System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
				System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
			}
		}


		private void dataGridViewDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow selectedRow = dataGridViewDonHang.Rows[e.RowIndex];

				txtMaHang.Text = selectedRow.Cells["MaHang"].Value.ToString();
				txtTenHang.Text = selectedRow.Cells["TenHang"].Value.ToString();
				decimal donGiaBan;
				if (decimal.TryParse(selectedRow.Cells["DonGiaBan"].Value?.ToString(), out donGiaBan))
				{
					txtDonGiaBan.Text = donGiaBan.ToString("N0"); 
				}
				else
				{
					txtDonGiaBan.Text = "0";
				}
				txtSoLuong.Text = selectedRow.Cells["SoLuong"].Value.ToString();

				DateTime ngayDatHang = Convert.ToDateTime(selectedRow.Cells["NgayDatHang"].Value);
				dateTimePickerNgayDatHang.Value = ngayDatHang;

				txtTenNguoiNhan.Text = selectedRow.Cells["TenNguoiNhan"].Value.ToString();
				txtSoDienThoai.Text = selectedRow.Cells["SoDienThoai"].Value.ToString();
				txtDiaChi.Text = selectedRow.Cells["DiaChi"].Value.ToString();

				string imagePath = selectedRow.Cells["Anh"].Value.ToString();

				if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
				{
					picAnh.Image = Image.FromFile(imagePath); 
				}
				else
				{
					picAnh.Image = null; 
				}

				donGiaBan = Convert.ToDecimal(selectedRow.Cells["DonGiaBan"].Value);
				int soLuong = Convert.ToInt32(selectedRow.Cells["SoLuong"].Value);
				decimal thanhTien = donGiaBan * soLuong;

				lblThanhTien.Text = "Thành Tiền: " + thanhTien.ToString("#,0.##") + " VNĐ";
			}
		}
	}
}
