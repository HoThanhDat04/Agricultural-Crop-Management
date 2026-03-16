using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyCayTrongNongNghiep.Forms
{
    public partial class PlantImagesForm : Form
    {
        private bool _loading = false; // Chặn sự kiện khi đang bind dữ liệu

        public PlantImagesForm()
        {
            InitializeComponent();
            if (IsInDesignMode()) return;

            LoadPlants();   // Tải danh sách cây
            LoadImages();   // Tải hình đầu tiên (nếu có)
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime
                   || (Site?.DesignMode ?? false);
        }

        // 🟩 Tải danh sách cây trồng
        private void LoadPlants()
        {
            try
            {
                _loading = true;
                using (var con = DatabaseHelper.GetConnection())
                using (var da = new SqlDataAdapter("SELECT PlantID, Name FROM Plants ORDER BY Name", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboPlant.DataSource = dt;
                    cboPlant.DisplayMember = "Name";
                    cboPlant.ValueMember = "PlantID";
                    cboPlant.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách cây: " + ex.Message);
            }
            finally
            {
                _loading = false;
            }
        }

        // 🟩 Tải hình ảnh của cây đang chọn
        private void LoadImages()
        {
            try
            {
                if (_loading) return;
                if (cboPlant.SelectedIndex < 0 || cboPlant.SelectedValue == null)
                {
                    dgv.DataSource = null;
                    pic.Image = null;
                    return;
                }

                object raw = (cboPlant.SelectedValue is DataRowView drv)
                    ? drv.Row["PlantID"]
                    : cboPlant.SelectedValue;

                if (raw == null || raw == DBNull.Value) return;

                int plantId;
                if (!int.TryParse(raw.ToString(), out plantId)) return;

                using (var con = DatabaseHelper.GetConnection())
                using (var da = new SqlDataAdapter(
                    @"SELECT ImageID, ImagePath, UploadDate 
                      FROM PlantImages 
                      WHERE PlantID = @id 
                      ORDER BY UploadDate DESC", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@id", plantId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                }

                pic.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hình ảnh: " + ex.Message);
            }
        }

        private void cboPlant_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadImages();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cell = dgv.Rows[e.RowIndex].Cells["ImagePath"];
            if (cell == null) return;

            string path = cell.Value?.ToString();

            if (pic.Image != null)
            {
                var old = pic.Image;
                pic.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                pic.Image = Image.FromFile(path);
        }

        // 🟩 Nút tải ảnh lên
        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (cboPlant.SelectedIndex < 0 || cboPlant.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn cây trồng trước khi tải ảnh lên.");
                return;
            }

            object raw = (cboPlant.SelectedValue is DataRowView drv)
                ? drv.Row["PlantID"]
                : cboPlant.SelectedValue;

            int plantId;
            if (!int.TryParse(raw?.ToString(), out plantId))
            {
                MessageBox.Show("Không xác định được PlantID.");
                return;
            }

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Ảnh (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                string fileName = Path.GetFileName(dlg.FileName);
                string resDir = Path.Combine(Application.StartupPath, "Resources");
                Directory.CreateDirectory(resDir);

                string destPath = Path.Combine(resDir, fileName);
                File.Copy(dlg.FileName, destPath, true);

                using (var con = DatabaseHelper.GetOpenConnection()) // Mở sẵn
                using (var cmd = new SqlCommand(
                    "INSERT INTO PlantImages (PlantID, ImagePath, UploadDate) VALUES (@id, @path, GETDATE())", con))
                {
                    cmd.Parameters.AddWithValue("@id", plantId);
                    cmd.Parameters.AddWithValue("@path", destPath);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Tải ảnh thành công!");
                LoadImages();
            }
        }

        // 🟩 Nút xóa ảnh
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn ảnh muốn xóa!");
                return;
            }

            int imageId;
            if (!int.TryParse(dgv.CurrentRow.Cells["ImageID"]?.Value?.ToString(), out imageId))
            {
                MessageBox.Show("Không xác định được ImageID.");
                return;
            }

            string imagePath = dgv.CurrentRow.Cells["ImagePath"]?.Value?.ToString();

            if (MessageBox.Show("Bạn có chắc muốn xóa ảnh này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (var con = DatabaseHelper.GetOpenConnection())
            using (var cmd = new SqlCommand("DELETE FROM PlantImages WHERE ImageID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", imageId);
                cmd.ExecuteNonQuery();
            }

            if (pic.Image != null)
            {
                var img = pic.Image;
                pic.Image = null;
                img.Dispose();
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                    File.Delete(imagePath);
            }
            catch { }

            LoadImages();
        }
    }
}
