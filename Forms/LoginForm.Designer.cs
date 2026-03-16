using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    partial class LoginForm
    {
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel lnkRegister;

        private void InitializeComponent()
        {
            this.lblUser = new Label();
            this.lblPass = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lnkRegister = new LinkLabel();

            // LoginForm
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(420, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "🌿 Đăng nhập hệ thống";

            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new Point(40, 40);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "Tên đăng nhập:";

            // lblPass
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new Point(40, 90);
            this.lblPass.Name = "lblPass";
            this.lblPass.Text = "Mật khẩu:";

            // txtUsername
            this.txtUsername.Location = new Point(160, 37);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(200, 22);

            // txtPassword
            this.txtPassword.Location = new Point(160, 87);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(200, 22);
            this.txtPassword.PasswordChar = '•';

            // btnLogin
            this.btnLogin.Location = new Point(160, 135);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(200, 32);
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.BackColor = Color.FromArgb(46, 125, 50);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // lnkRegister
            this.lnkRegister.AutoSize = true;
            this.lnkRegister.Location = new Point(140, 185);
            this.lnkRegister.Name = "lnkRegister";
            this.lnkRegister.Text = "Chưa có tài khoản? Đăng ký tại đây";
            this.lnkRegister.LinkColor = Color.ForestGreen;
            this.lnkRegister.LinkClicked += new LinkLabelLinkClickedEventHandler(this.lnkRegister_LinkClicked);

            // Add controls
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lnkRegister);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
