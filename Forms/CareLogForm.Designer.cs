namespace QuanLyCayTrongNongNghiep
{
    partial class CareLogForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.ComboBox cboPlant;
        private System.Windows.Forms.DataGridView dgvCareLog;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAction;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtAction;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DateTimePicker dtpActionDate;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // === FORM CHÍNH ===
            this.Text = "📘 Nhật ký chăm sóc cây trồng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.BackColor = System.Drawing.Color.White;

            // === TIÊU ĐỀ ===
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "📘 NHẬT KÝ CHĂM SÓC CÂY TRỒNG";
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Height = 50;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.Controls.Add(this.lblTitle);

            // === COMBOBOX CÂY TRỒNG ===
            this.cboPlant = new System.Windows.Forms.ComboBox();
            this.cboPlant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlant.Font = new System.Drawing.Font("Segoe UI", 11);
            this.cboPlant.Width = 280;
            this.cboPlant.Location = new System.Drawing.Point(30, 70);
            this.cboPlant.SelectedIndexChanged += new System.EventHandler(this.CboPlant_SelectedIndexChanged);
            this.Controls.Add(this.cboPlant);

            // === LABEL NGÀY THỰC HIỆN ===
            this.lblDate = new System.Windows.Forms.Label();
            this.lblDate.Text = "Ngày thực hiện:";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10);
            this.lblDate.Location = new System.Drawing.Point(30, 115);
            this.Controls.Add(this.lblDate);

            // === DATETIMEPICKER NGÀY ===
            this.dtpActionDate = new System.Windows.Forms.DateTimePicker();
            this.dtpActionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpActionDate.Font = new System.Drawing.Font("Segoe UI", 10);
            this.dtpActionDate.Location = new System.Drawing.Point(150, 110);
            this.dtpActionDate.Width = 160;
            this.Controls.Add(this.dtpActionDate);

            // === HOẠT ĐỘNG ===
            this.lblAction = new System.Windows.Forms.Label();
            this.lblAction.Text = "Hoạt động:";
            this.lblAction.Font = new System.Drawing.Font("Segoe UI", 10);
            this.lblAction.Location = new System.Drawing.Point(30, 155);
            this.Controls.Add(this.lblAction);

            this.txtAction = new System.Windows.Forms.TextBox();
            this.txtAction.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtAction.Location = new System.Drawing.Point(150, 152);
            this.txtAction.Width = 160;
            this.Controls.Add(this.txtAction);

            // === GHI CHÚ ===
            this.lblNote = new System.Windows.Forms.Label();
            this.lblNote.Text = "Ghi chú:";
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 10);
            this.lblNote.Location = new System.Drawing.Point(30, 195);
            this.Controls.Add(this.lblNote);

            this.txtNote = new System.Windows.Forms.TextBox();
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtNote.Location = new System.Drawing.Point(150, 192);
            this.txtNote.Width = 160;
            this.Controls.Add(this.txtNote);

            // === CHI PHÍ ===
            this.lblCost = new System.Windows.Forms.Label();
            this.lblCost.Text = "Chi phí (VNĐ):";
            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 10);
            this.lblCost.Location = new System.Drawing.Point(30, 235);
            this.Controls.Add(this.lblCost);

            this.txtCost = new System.Windows.Forms.TextBox();
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtCost.Location = new System.Drawing.Point(150, 232);
            this.txtCost.Width = 160;
            this.Controls.Add(this.txtCost);

            // === NÚT THÊM ===
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnAdd.Text = "➕ Thêm ";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.btnAdd.Location = new System.Drawing.Point(30, 280);
            this.btnAdd.Size = new System.Drawing.Size(130, 38);
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            this.Controls.Add(this.btnAdd);

            // === NÚT XÓA ===
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDelete.Text = "🗑️ Xóa dòng";
            this.btnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(180, 280);
            this.btnDelete.Size = new System.Drawing.Size(130, 38);
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            this.Controls.Add(this.btnDelete);

            // === NÚT CẬP NHẬT DANH SÁCH (ở giữa 2 nút, thấp hơn) ===
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnRefresh.Text = "🔄 Cập nhật danh sách";
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(90, 330);
            this.btnRefresh.Size = new System.Drawing.Size(160, 38);
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            this.Controls.Add(this.btnRefresh);

            // === DATAGRIDVIEW ===
            this.dgvCareLog = new System.Windows.Forms.DataGridView();
            this.dgvCareLog.Location = new System.Drawing.Point(340, 70);
            this.dgvCareLog.Size = new System.Drawing.Size(640, 400);
            this.dgvCareLog.ReadOnly = true;
            this.dgvCareLog.AllowUserToAddRows = false;
            this.dgvCareLog.AllowUserToDeleteRows = false;
            this.dgvCareLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCareLog.BackgroundColor = System.Drawing.Color.White;
            this.dgvCareLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCareLog.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCareLog_CellClick);
            this.Controls.Add(this.dgvCareLog);

            // === NHÃN TỔNG CHI PHÍ ===
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotal.Text = "Tổng chi phí: 0 VNĐ";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblTotal.Location = new System.Drawing.Point(340, 490);
            this.lblTotal.AutoSize = true;
            this.Controls.Add(this.lblTotal);
        }

        #endregion
    }
}
