using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent(); // PHẢI gọi đầu tiên
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo");
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    // ✅ Mở kết nối trước khi thực hiện lệnh
                    if (conn.State != System.Data.ConnectionState.Open)
                        conn.Open();

                    string sql = "INSERT INTO Users (Username, Password, FullName) VALUES (@u, @p, @n)";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("@n", txtFullName.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message, "Không thể đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
    
