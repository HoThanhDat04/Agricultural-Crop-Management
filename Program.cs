using System;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.LoginForm()); // Chạy vào Form đăng nhập
        }
    }
}
