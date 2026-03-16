using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    public partial class MainForm : Form
    {
        Panel pnlMenu, pnlMain;
        Button btnHome, btnPlant, btnCareLog, btnImages, btnCost, btnExit;
        Label lblTitle;

        public MainForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            // ⚙️ Cấu hình form chính
            this.Text = "🌾 Quản lý cây trồng nông nghiệp";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // 🟩 Panel menu bên trái
            pnlMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(46, 125, 50)
            };
            this.Controls.Add(pnlMenu);

            // 🟨 Panel nội dung chính
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(15),
                AutoScroll = true
            };
            this.Controls.Add(pnlMain);
            pnlMain.BringToFront();

            // 🌿 Tiêu đề MENU
            lblTitle = new Label
            {
                Text = "🌿 MENU",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMenu.Controls.Add(lblTitle);

            // 🏡 Các nút menu
            btnHome = CreateMenuButton("🏡 Trang chủ");
            btnHome.Click += BtnHome_Click;

            btnPlant = CreateMenuButton("🌱 Quản lý cây trồng");
            btnPlant.Click += BtnPlant_Click;

            btnCareLog = CreateMenuButton("🧾 Nhật ký chăm sóc");
            btnCareLog.Click += BtnCareLog_Click;

            btnImages = CreateMenuButton("🖼️ Hình ảnh phát triển");
            btnImages.Click += BtnImages_Click;

            btnCost = CreateMenuButton("💰 Phân tích giá thành");
            btnCost.Click += BtnCost_Click;

            btnExit = CreateMenuButton("🚪 Đăng xuất");
            btnExit.Dock = DockStyle.Bottom;
            btnExit.Height = 55;
            btnExit.Click += BtnExit_Click;

            // 🧩 Thêm các nút vào menu
            pnlMenu.Controls.Add(btnCost);
            pnlMenu.Controls.Add(btnImages);
            pnlMenu.Controls.Add(btnCareLog);
            pnlMenu.Controls.Add(btnPlant);
            pnlMenu.Controls.Add(btnHome);
            pnlMenu.Controls.Add(lblTitle);
            pnlMenu.Controls.Add(btnExit);

            // Mở trang chủ mặc định
            ShowHomeScreen();
        }

        // 🟢 Hàm tạo nút menu
        private Button CreateMenuButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 55,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                BackColor = Color.FromArgb(46, 125, 50),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(56, 142, 60);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(46, 125, 50);
            return btn;
        }


        // 🌾 Trang chủ có ảnh nền + logo ĐẠT + chữ bên dưới logo
        private void ShowHomeScreen()
        {
            pnlMain.Controls.Clear();

            // Ảnh nền
            string bg = @"C:\Users\tuila\Documents\Nam_4_2526\QLDA\QuanLyCayTrongNongNghiep\QuanLyCayTrongNongNghiep\Resources\Images\farm_background.jpg";
            if (System.IO.File.Exists(bg))
            {
                pnlMain.BackgroundImage = Image.FromFile(bg);
                pnlMain.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                pnlMain.BackgroundImage = null;
                pnlMain.BackColor = Color.WhiteSmoke;
            }

            // Bố cục dọc: Hàng 0 = logo (AutoSize), Hàng 1 = label (Fill)
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,               // thêm 1 hàng spacer trên cùng để đẩy cụm logo+chữ xuống nhẹ
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 0, 20)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));  // spacer nhỏ trên cùng (đẩy cụm nội dung lên cao)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // logo
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // phần chữ chiếm còn lại
            pnlMain.Controls.Add(layout);

            // Logo ĐẠT (nằm giữa, trên dòng chữ)
            string logo = @"C:\Users\tuila\Documents\Nam_4_2526\QLDA\QuanLyCayTrongNongNghiep\QuanLyCayTrongNongNghiep\Resources\Images\logo.png";
            if (System.IO.File.Exists(logo))
            {
                var picLogo = new PictureBox
                {
                    Image = Image.FromFile(logo),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Anchor = AnchorStyles.None,
                    Margin = new Padding(0, 0, 0, 20),
                    Width = 180,
                    Height = 180
                };
                // Thêm vào hàng 1 (vì hàng 0 là spacer)
                layout.Controls.Add(picLogo, 0, 1);
            }

            // Dòng chữ (hàng 2)
            var lbl = new Label
            {
                Text =
                    "🌾 HỆ THỐNG QUẢN LÝ CÂY TRỒNG NÔNG NGHIỆP\n\n" +
                    "👉 Quản lý cây trồng, nhật ký chăm sóc, hình ảnh và phân tích chi phí.\n" +
                    "💡 Chọn chức năng ở menu bên trái để bắt đầu.",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 0, 10, 10)
            };
            layout.Controls.Add(lbl, 0, 2);
        }



        // 🌱 Quản lý cây trồng
        private void BtnPlant_Click(object sender, EventArgs e) => OpenChildForm(new PlantForm());

        // 🧾 Nhật ký chăm sóc
        private void BtnCareLog_Click(object sender, EventArgs e) => OpenChildForm(new CareLogForm());

        // 🖼️ Hình ảnh phát triển
        private void BtnImages_Click(object sender, EventArgs e) => OpenChildForm(new PlantImagesForm());

        // 💰 Phân tích giá thành
        private void BtnCost_Click(object sender, EventArgs e) => OpenChildForm(new CostAnalysisForm());

        // 🏡 Trang chủ
        private void BtnHome_Click(object sender, EventArgs e) => ShowHomeScreen();

        // 🚪 Đăng xuất
        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        // 🔹 Hàm mở form con
        private void OpenChildForm(Form childForm)
        {
            pnlMain.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
