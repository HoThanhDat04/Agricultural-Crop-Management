using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyCayTrongNongNghiep
{
    public partial class PlantForm : Form
    {
        private string selectedImagePath = "";

        public PlantForm()
        {
            InitializeComponent();
            LoadPlants();
        }

        // ================== TẢI DANH SÁCH ==================
        private void LoadPlants()
        {
            try
            {
                using (var con = DatabaseHelper.GetOpenConnection())
                using (var da = new SqlDataAdapter("SELECT PlantID, Name, DatePlanted, Status, Cost, ImagePath FROM Plants", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPlants.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu cây trồng: " + ex.Message);
            }
        }

        // ================== THÊM ==================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string status = txtStatus.Text.Trim();
                decimal cost = decimal.TryParse(txtCost.Text, out decimal c) ? c : 0;
                DateTime date = dtpDate.Value;

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Vui lòng nhập tên cây trồng!");
                    return;
                }

                using (var con = DatabaseHelper.GetOpenConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Plants (Name, DatePlanted, Status, Cost, ImagePath) VALUES (@name, @date, @status, @cost, @img)", con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@cost", cost);
                    cmd.Parameters.AddWithValue("@img", selectedImagePath ?? "");
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("🌱 Thêm cây trồng thành công!");
                LoadPlants();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm cây trồng: " + ex.Message);
            }
        }

        // ================== SỬA ==================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPlants.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn cây cần sửa!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvPlants.CurrentRow.Cells["PlantID"].Value);
                string name = txtName.Text.Trim();
                string status = txtStatus.Text.Trim();
                decimal cost = decimal.TryParse(txtCost.Text, out decimal c) ? c : 0;
                DateTime date = dtpDate.Value;

                using (var con = DatabaseHelper.GetOpenConnection())
                using (var cmd = new SqlCommand(
                    "UPDATE Plants SET Name=@name, DatePlanted=@date, Status=@status, Cost=@cost, ImagePath=@img WHERE PlantID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@cost", cost);
                    cmd.Parameters.AddWithValue("@img", selectedImagePath ?? "");
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("📝 Cập nhật thành công!");
                LoadPlants();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật cây: " + ex.Message);
            }
        }

        // ================== XÓA ==================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPlants.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn cây cần xóa!");
                return;
            }

            int id = Convert.ToInt32(dgvPlants.CurrentRow.Cells["PlantID"].Value);
            if (MessageBox.Show("Xác nhận xóa cây này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var con = DatabaseHelper.GetOpenConnection())
                    using (var cmd = new SqlCommand("DELETE FROM Plants WHERE PlantID=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("🗑️ Xóa thành công!");
                    LoadPlants();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa cây: " + ex.Message);
                }
            }
        }

        // ================== LÀM MỚI ==================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPlants();
        }

        // ================== CHỌN ẢNH ==================
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = "Images\\" + Path.GetFileName(ofd.FileName);
                    string dest = Path.Combine(Application.StartupPath, selectedImagePath);

                    // Tạo thư mục nếu chưa có
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    File.Copy(ofd.FileName, dest, true);

                    picPlant.Image = Image.FromFile(dest);
                }
            }
        }

        // ================== CLICK VÀO DÒNG DỮ LIỆU ==================
        private void dgvPlants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPlants.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtStatus.Text = row.Cells["Status"].Value.ToString();
                txtCost.Text = row.Cells["Cost"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(row.Cells["DatePlanted"].Value);

                string imgPath = row.Cells["ImagePath"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(imgPath))
                {
                    string fullPath = Path.Combine(Application.StartupPath, imgPath);
                    if (File.Exists(fullPath))
                        picPlant.Image = Image.FromFile(fullPath);
                    else
                        picPlant.Image = null;
                }
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtStatus.Clear();
            txtCost.Clear();
            dtpDate.Value = DateTime.Now;
            picPlant.Image = null;
            selectedImagePath = "";
        }
    }
}
