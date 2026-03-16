using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    partial class RegisterForm
    {
        private Label lblUser;
        private Label lblPass;
        private Label lblName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFullName;
        private Button btnRegister;

        private void InitializeComponent()
        {
            this.lblUser = new Label();
            this.lblPass = new Label();
            this.lblName = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtFullName = new TextBox();
            this.btnRegister = new Button();

            // RegisterForm
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(420, 280);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "🌱 Đăng ký tài khoản mới";

            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new Point(40, 40);
            this.lblUser.Text = "Tên đăng nhập:";

            // lblPass
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new Point(40, 90);
            this.lblPass.Text = "Mật khẩu:";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(40, 140);
            this.lblName.Text = "Họ và tên:";

            // txtUsername
            this.txtUsername.Location = new Point(150, 37);
            this.txtUsername.Size = new Size(210, 22);

            // txtPassword
            this.txtPassword.Location = new Point(150, 87);
            this.txtPassword.Size = new Size(210, 22);
            this.txtPassword.PasswordChar = '•';

            // txtFullName
            this.txtFullName.Location = new Point(150, 137);
            this.txtFullName.Size = new Size(210, 22);

            // btnRegister
            this.btnRegister.Location = new Point(150, 190);
            this.btnRegister.Size = new Size(210, 32);
            this.btnRegister.Text = "Đăng ký";
            this.btnRegister.BackColor = Color.ForestGreen;
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);

            // Add controls
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.btnRegister);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
