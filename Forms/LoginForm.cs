using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent(); // Gọi đầu tiên để load giao diện
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 🔹 Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open(); // ✅ BẮT BUỘC: mở kết nối trước khi ExecuteScalar

                    string sql = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());

                        int count = Convert.ToInt32(cmd.ExecuteScalar()); // ✅ không còn lỗi connection

                        if (count > 0)
                        {
                            MessageBox.Show("Đăng nhập thành công!", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.Hide();
                            new MainForm().Show();
                        }
                        else
                        {
                            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi đăng nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu!\n" + sqlEx.Message,
                    "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi!\n" + ex.Message,
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var f = new RegisterForm())
            {
                f.ShowDialog();
            }
        }
    }
}
