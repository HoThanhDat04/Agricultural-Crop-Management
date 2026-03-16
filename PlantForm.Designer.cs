namespace QuanLyCayTrongNongNghiep
{
    partial class PlantForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvPlants;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.PictureBox picPlant;
        private System.Windows.Forms.Button btnAdd, btnEdit, btnDelete, btnRefresh, btnBrowseImage;
        private System.Windows.Forms.TextBox txtName, txtStatus, txtCost;
        private System.Windows.Forms.Label lblName, lblStatus, lblCost, lblDate, lblImage;
        private System.Windows.Forms.DateTimePicker dtpDate;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvPlants = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblImage = new System.Windows.Forms.Label();
            this.picPlant = new System.Windows.Forms.PictureBox();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlants)).BeginInit();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPlant)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🌿 QUẢN LÝ CÂY TRỒNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvPlants
            // 
            this.dgvPlants.AllowUserToAddRows = false;
            this.dgvPlants.AllowUserToDeleteRows = false;
            this.dgvPlants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlants.BackgroundColor = System.Drawing.Color.White;
            this.dgvPlants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlants.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvPlants.Location = new System.Drawing.Point(0, 60);
            this.dgvPlants.Name = "dgvPlants";
            this.dgvPlants.ReadOnly = true;
            this.dgvPlants.RowHeadersWidth = 51;
            this.dgvPlants.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlants.Size = new System.Drawing.Size(700, 540);
            this.dgvPlants.TabIndex = 1;
            this.dgvPlants.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlants_CellClick);
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.lblName);
            this.panelRight.Controls.Add(this.txtName);
            this.panelRight.Controls.Add(this.lblStatus);
            this.panelRight.Controls.Add(this.txtStatus);
            this.panelRight.Controls.Add(this.lblCost);
            this.panelRight.Controls.Add(this.txtCost);
            this.panelRight.Controls.Add(this.lblDate);
            this.panelRight.Controls.Add(this.dtpDate);
            this.panelRight.Controls.Add(this.lblImage);
            this.panelRight.Controls.Add(this.picPlant);
            this.panelRight.Controls.Add(this.btnBrowseImage);
            this.panelRight.Controls.Add(this.btnAdd);
            this.panelRight.Controls.Add(this.btnEdit);
            this.panelRight.Controls.Add(this.btnDelete);
            this.panelRight.Controls.Add(this.btnRefresh);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Padding = new System.Windows.Forms.Padding(15);
            this.panelRight.Location = new System.Drawing.Point(700, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(300, 540);
            this.panelRight.TabIndex = 2;
            // 
            // Controls (labels + textbox)
            // 
            int y = 15;
            int spacing = 40;

            // --- Tên cây ---
            this.lblName.Text = "Tên cây:";
            this.lblName.Location = new System.Drawing.Point(20, y);
            this.txtName.Location = new System.Drawing.Point(20, y + 20);
            this.txtName.Width = 250;
            y += spacing;

            // --- Trạng thái ---
            this.lblStatus.Text = "Trạng thái:";
            this.lblStatus.Location = new System.Drawing.Point(20, y + 10);
            this.txtStatus.Location = new System.Drawing.Point(20, y + 30);
            this.txtStatus.Width = 250;
            y += spacing + 10;

            // --- Chi phí ---
            this.lblCost.Text = "Chi phí (VNĐ):";
            this.lblCost.Location = new System.Drawing.Point(20, y + 10);
            this.txtCost.Location = new System.Drawing.Point(20, y + 30);
            this.txtCost.Width = 250;
            y += spacing + 10;

            // --- Ngày trồng ---
            this.lblDate.Text = "Ngày trồng:";
            this.lblDate.Location = new System.Drawing.Point(20, y + 10);
            this.dtpDate.Location = new System.Drawing.Point(20, y + 30);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Width = 250;
            y += spacing + 10;

            // --- Ảnh ---
            this.lblImage.Text = "Hình ảnh:";
            this.lblImage.Location = new System.Drawing.Point(20, y + 10);
            this.picPlant.Location = new System.Drawing.Point(20, y + 30);
            this.picPlant.Size = new System.Drawing.Size(250, 160);
            this.picPlant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPlant.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.btnBrowseImage.Text = "📁 Chọn ảnh";
            this.btnBrowseImage.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBrowseImage.ForeColor = System.Drawing.Color.White;
            this.btnBrowseImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseImage.Location = new System.Drawing.Point(20, y + 200);
            this.btnBrowseImage.Size = new System.Drawing.Size(250, 35);
            this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);

            // --- Buttons CRUD ---
            int buttonTop = 470;
            int buttonWidth = 125;

            this.btnAdd.Text = "➕ Thêm";
            this.btnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(20, buttonTop);
            this.btnAdd.Size = new System.Drawing.Size(buttonWidth, 35);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.Text = "✏️ Sửa";
            this.btnEdit.BackColor = System.Drawing.Color.DarkOrange;
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Location = new System.Drawing.Point(155, buttonTop);
            this.btnEdit.Size = new System.Drawing.Size(buttonWidth, 35);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.Text = "🗑️ Xóa";
            this.btnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(20, buttonTop + 45);
            this.btnDelete.Size = new System.Drawing.Size(buttonWidth, 35);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(155, buttonTop + 45);
            this.btnRefresh.Size = new System.Drawing.Size(buttonWidth, 35);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // PlantForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.dgvPlants);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PlantForm";
            this.Text = "PlantForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlants)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPlant)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
