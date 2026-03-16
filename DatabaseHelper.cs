using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep
{
    public static class DatabaseHelper
    {
        // 🔹 Lấy chuỗi kết nối từ file App.config / Web.config
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["connStr"]?.ConnectionString
            ?? throw new Exception("Không tìm thấy chuỗi kết nối 'connStr' trong file cấu hình.");

        // 🔹 Trả về connection CHƯA mở (chuẩn nhất khi dùng trong 'using')
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }

        // 🔹 Nếu muốn connection mở sẵn (chỉ dùng khi thật cần thiết)
        public static SqlConnection GetOpenConnection()
        {
            try
            {
                var conn = new SqlConnection(connStr);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở kết nối đến cơ sở dữ liệu!\n" + ex.Message,
                    "Lỗi kết nối SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // 🔹 Kiểm tra trạng thái kết nối
        public static bool IsConnectionAvailable()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
