using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    partial class PlantImagesForm
    {
        private ComboBox cboPlant;
        private DataGridView dgv;
        private PictureBox pic;
        private Button btnUpload, btnDelete;
        private Label lblTitle, lblPlant;

        private void InitializeComponent()
        {
            // === FORM CHUNG ===
            this.Text = "📷 Hình ảnh phát triển cây trồng";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(1000, 600);
            this.BackColor = Color.White;

            // === TIÊU ĐỀ CHÍNH ===
            lblTitle = new Label
            {
                Text = "📷 HÌNH ẢNH PHÁT TRIỂN CÂY TRỒNG",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White
            };
            this.Controls.Add(lblTitle);

            // === LABEL "Chọn cây" ===
            lblPlant = new Label
            {
                Text = "Chọn cây trồng:",
                Left = 30,
                Top = 75,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true
            };
            this.Controls.Add(lblPlant);

            // === COMBOBOX CHỌN CÂY ===
            cboPlant = new ComboBox
            {
                Left = 140,
                Top = 70,
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11)
            };
            cboPlant.SelectedIndexChanged += cboPlant_SelectedIndexChanged;
            this.Controls.Add(cboPlant);

            // === DATAGRIDVIEW DANH SÁCH ẢNH ===
            dgv = new DataGridView
            {
                Left = 30,
                Top = 120,
                Width = 430,
                Height = 400,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            dgv.CellClick += dgv_CellClick;
            this.Controls.Add(dgv);

            // === PICTUREBOX HIỂN THỊ ẢNH ===
            pic = new PictureBox
            {
                Left = 490,
                Top = 120,
                Width = 470,
                Height = 400,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            this.Controls.Add(pic);

            // === NÚT TẢI ẢNH LÊN ===
            btnUpload = new Button
            {
                Text = "⬆️ Tải ảnh lên",
                Width = 160,
                Height = 40,
                Left = 540,
                Top = 540,
                BackColor = Color.FromArgb(56, 142, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnUpload.FlatAppearance.BorderSize = 0;
            btnUpload.Click += btnUpload_Click;
            this.Controls.Add(btnUpload);

            // === NÚT XÓA ẢNH ===
            btnDelete = new Button
            {
                Text = "🗑️ Xóa ảnh",
                Width = 160,
                Height = 40,
                Left = 740,
                Top = 540,
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += btnDelete_Click;
            this.Controls.Add(btnDelete);
        }
    }
}
