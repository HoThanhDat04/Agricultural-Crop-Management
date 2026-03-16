using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep
{
    public partial class CareLogForm : Form
    {
        public CareLogForm()
        {
            InitializeComponent();
            LoadPlants();
        }

        // ======================= LOAD DỮ LIỆU =========================
        private void LoadPlants()
        {
            try
            {
                using (var con = DatabaseHelper.GetConnection())
                using (var da = new SqlDataAdapter("SELECT PlantID, Name FROM Plants ORDER BY Name", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboPlant.DataSource = dt;
                    cboPlant.DisplayMember = "Name";
                    cboPlant.ValueMember = "PlantID";
                    cboPlant.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách cây: " + ex.Message);
            }
        }

        private int GetSelectedPlantID()
        {
            var val = cboPlant.SelectedValue;
            return (val is DataRowView r) ? Convert.ToInt32(r["PlantID"]) : Convert.ToInt32(val);
        }

        private void CboPlant_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPlant.SelectedValue == null || cboPlant.SelectedIndex == -1) return;

            try
            {
                int plantId = GetSelectedPlantID();
                LoadCareLog(plantId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhật ký: " + ex.Message);
            }
        }

        // ======================= HIỂN THỊ NHẬT KÝ =========================
        private void LoadCareLog(int plantId)
        {
            using (var con = DatabaseHelper.GetConnection())
            using (var da = new SqlDataAdapter(
                @"SELECT LogID, 
                         ActionDate AS [Ngày thực hiện],
                         ActionType AS [Hoạt động], 
                         Note AS [Ghi chú], 
                         Cost AS [Chi phí]
                  FROM CareLog
                  WHERE PlantID = @id
                  ORDER BY ActionDate DESC", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", plantId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCareLog.DataSource = dt;

                // Format ngày
                if (dgvCareLog.Columns.Contains("Ngày thực hiện"))
                    dgvCareLog.Columns["Ngày thực hiện"].DefaultCellStyle.Format = "dd/MM/yyyy";

                // Cập nhật tổng chi phí
                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (decimal.TryParse(row["Chi phí"].ToString(), out decimal cost))
                        total += cost;
                }
                lblTotal.Text = $"Tổng chi phí: {total:N0} VNĐ";
            }
        }

        // ======================= THÊM =========================
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cboPlant.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn cây trồng trước khi thêm nhật ký!");
                return;
            }

            try
            {
                int plantId = GetSelectedPlantID();
                using (var con = DatabaseHelper.GetOpenConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO CareLog (PlantID, ActionDate, ActionType, Note, Cost) VALUES (@id, @date, @action, @note, @cost)", con))
                {
                    cmd.Parameters.AddWithValue("@id", plantId);
                    cmd.Parameters.AddWithValue("@date", dtpActionDate.Value);
                    cmd.Parameters.AddWithValue("@action", txtAction.Text);
                    cmd.Parameters.AddWithValue("@note", txtNote.Text);
                    cmd.Parameters.AddWithValue("@cost", decimal.TryParse(txtCost.Text, out decimal c) ? c : 0);
                    cmd.ExecuteNonQuery();
                }

                LoadCareLog(plantId);
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhật ký: " + ex.Message);
            }
        }

        // ======================= XÓA =========================
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCareLog.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            try
            {
                int logId = Convert.ToInt32(dgvCareLog.CurrentRow.Cells["LogID"].Value);
                if (MessageBox.Show("Xác nhận xóa dòng này?", "Xóa nhật ký", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (var con = DatabaseHelper.GetOpenConnection())
                    using (var cmd = new SqlCommand("DELETE FROM CareLog WHERE LogID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", logId);
                        cmd.ExecuteNonQuery();
                    }

                    LoadCareLog(GetSelectedPlantID());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nhật ký: " + ex.Message);
            }
        }

        // ======================= LÀM MỚI =========================
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (cboPlant.SelectedValue != null)
                LoadCareLog(GetSelectedPlantID());
        }

        // ======================= CHỌN DÒNG =========================
        private void DgvCareLog_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCareLog.Rows[e.RowIndex].Cells["Hoạt động"] != null)
            {
                txtAction.Text = dgvCareLog.Rows[e.RowIndex].Cells["Hoạt động"].Value.ToString();
                txtNote.Text = dgvCareLog.Rows[e.RowIndex].Cells["Ghi chú"].Value.ToString();
                txtCost.Text = dgvCareLog.Rows[e.RowIndex].Cells["Chi phí"].Value.ToString();

                if (dgvCareLog.Rows[e.RowIndex].Cells["Ngày thực hiện"].Value != DBNull.Value)
                {
                    dtpActionDate.Value = Convert.ToDateTime(dgvCareLog.Rows[e.RowIndex].Cells["Ngày thực hiện"].Value);
                }
            }
        }

        private void ClearInputs()
        {
            txtAction.Clear();
            txtNote.Clear();
            txtCost.Clear();
            dtpActionDate.Value = DateTime.Now;
        }
    }
}
