using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace BTLonLTTQ_1
{
	internal class DataAccess
	{
		private static string connectionString = "Data Source=DESKTOP-1B28F3R\\SQLEXPRESS;Initial Catalog=kinhdoanh;Integrated Security=True";

		public static DataTable GetDataToTable(string sql)
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
					adapter.Fill(dt);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			return dt;
		}

		public static void ExecuteSQL(string sql)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					SqlCommand command = new SqlCommand(sql, connection);
					command.ExecuteNonQuery();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi thực hiện câu lệnh SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		public static DataTable ExecuteQuery(string sql)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					SqlDataAdapter dataAdapter = new SqlDataAdapter(sql, connection);
					DataTable dataTable = new DataTable();
					dataAdapter.Fill(dataTable); // Lấy dữ liệu từ cơ sở dữ liệu và lưu vào DataTable
					return dataTable;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi thực thi truy vấn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return null; // Trả về null nếu có lỗi
				}
			}
		}
		public static void ExecuteSQLWithParams(string sql, List<SqlParameter> parameters)
		{
			using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-1B28F3R\\SQLEXPRESS;Initial Catalog=kinhdoanh;Integrated Security=True"))
			{
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.AddRange(parameters.ToArray());
					conn.Open();
					cmd.ExecuteNonQuery();
				}
			}
		}
		public static int ExecuteNonQuery(string sql, Dictionary<string, object> parameters = null)
		{
			int rowsAffected = 0;
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				try
				{
					conn.Open();

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						// Thêm các tham số nếu có
						if (parameters != null)
						{
							foreach (var param in parameters)
							{
								cmd.Parameters.AddWithValue(param.Key, param.Value);
							}
						}

						// Thực thi câu lệnh SQL (chẳng hạn INSERT, UPDATE, DELETE)
						rowsAffected = cmd.ExecuteNonQuery();
					}
				}
				catch (Exception ex)
				{
					throw new Exception("Lỗi khi thực thi câu lệnh SQL: " + ex.Message);
				}
			}

			return rowsAffected;
		}
		public static object ExecuteScalar(string query, Dictionary<string, object> parameters)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				SqlCommand cmd = new SqlCommand(query, conn);
				foreach (var param in parameters)
				{
					cmd.Parameters.AddWithValue(param.Key, param.Value);
				}

				conn.Open();
				return cmd.ExecuteScalar();
			}
		}

		public static bool CheckLogin(string username, string password)
		{
			// Câu truy vấn SQL để kiểm tra thông tin đăng nhập
			string sql = "SELECT COUNT(1) FROM tblUsers WHERE UserName = @UserName AND Password = @Password";

			// Thêm các tham số vào câu truy vấn SQL
			var parameters = new Dictionary<string, object>
	{
		{ "@UserName", username },
		{ "@Password", password }
	};

			try
			{
				// Gọi ExecuteScalar để thực thi truy vấn và trả về số lượng người dùng trùng khớp
				object result = ExecuteScalar(sql, parameters);
				return Convert.ToInt32(result) == 1; // Nếu có 1 dòng trùng khớp thì đăng nhập hợp lệ
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi kiểm tra đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false; // Trả về false nếu có lỗi trong quá trình kiểm tra
			}
		}

		public static bool CheckKey(string sql)
		{
			DataTable tbl = GetDataToTable(sql);
			return tbl.Rows.Count > 0;
		}
        public static DataTable ExecuteQuery(string query, Dictionary<string, object> parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Thêm các tham số vào câu lệnh SQL
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
