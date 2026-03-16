using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyCayTrongNongNghiep.Forms
{
    public partial class CostAnalysisForm : Form
    {
        private ComboBox cboPlant;
        private Label lblTitle, lblTotal, lblSumAll;
        private Chart chartCost;

        public CostAnalysisForm()
        {
            // Không dùng InitializeComponent vì ta tự dựng UI
            BuildUI();
            LoadPlants();
            LoadSummary();
        }

        // ====================== 🧩 XÂY DỰNG GIAO DIỆN ======================
        private void BuildUI()
        {
            this.Text = "💰 Phân tích giá thành cây trồng";
            this.BackColor = Color.White;
            this.Padding = new Padding(20);
            this.AutoScroll = true;

            // 🔹 Tiêu đề
            lblTitle = new Label
            {
                Text = "💰 PHÂN TÍCH GIÁ THÀNH  &  CHI PHÍ CÂY TRỒNG",
                Dock = DockStyle.Top,
                Height = 60,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(34, 139, 34)
            };
            this.Controls.Add(lblTitle);

            // 🔹 Panel chọn cây + thống kê
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                Padding = new Padding(15)
            };
            this.Controls.Add(topPanel);

            // 🔸 Combobox chọn cây
            cboPlant = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11),
                Width = 280,
                Location = new Point(10, 30)
            };
            cboPlant.SelectedIndexChanged += CboPlant_SelectedIndexChanged;
            topPanel.Controls.Add(cboPlant);

            // 🔸 Tổng chi phí cây
            lblTotal = new Label
            {
                Text = "Tổng chi phí cây này: 0 VNĐ",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(310, 35),
                AutoSize = true,
                ForeColor = Color.FromArgb(56, 142, 60)
            };
            topPanel.Controls.Add(lblTotal);

            // 🔸 Tổng chi phí toàn vườn
            lblSumAll = new Label
            {
                Text = "Tổng chi phí toàn bộ vườn: 0 VNĐ",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                Location = new Point(10, 70),
                AutoSize = true,
                ForeColor = Color.Gray
            };
            topPanel.Controls.Add(lblSumAll);

            // 🔹 Biểu đồ chi phí
            chartCost = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            var chartArea = new ChartArea("Main");
            chartArea.AxisX.Title = "Ngày thực hiện";
            chartArea.AxisY.Title = "Chi phí (VNĐ)";
            chartArea.AxisX.LabelStyle.Format = "dd/MM";
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartCost.ChartAreas.Add(chartArea);

            chartCost.Series.Add(new Series("Chi phí theo thời gian")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(72, 168, 73),
                XValueType = ChartValueType.Date
            });

            this.Controls.Add(chartCost);
        }

        // ====================== 🟩 LOAD DỮ LIỆU ======================
        private void LoadPlants()
        {
            try
            {
                using (var con = DatabaseHelper.GetConnection())
                {
                    con.Open(); // ✅ Bắt buộc mở kết nối
                    using (var da = new SqlDataAdapter("SELECT PlantID, Name FROM Plants ORDER BY Name", con))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        cboPlant.DataSource = dt;
                        cboPlant.DisplayMember = "Name";
                        cboPlant.ValueMember = "PlantID";
                        cboPlant.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách cây: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CostAnalysisForm_Load(object sender, EventArgs e)
        {
            // Không cần làm gì ở đây, chỉ để tránh lỗi
        }

        // 🟩 Tổng chi phí toàn vườn
        private void LoadSummary()
        {
            try
            {
                using (var con = DatabaseHelper.GetConnection())
                {
                    con.Open(); // ✅ Mở kết nối trước khi ExecuteScalar
                    using (var cmd = new SqlCommand("SELECT ISNULL(SUM(Cost),0) FROM CareLog", con))
                    {
                        var result = cmd.ExecuteScalar();
                        decimal total = Convert.ToDecimal(result);
                        lblSumAll.Text = $"Tổng chi phí toàn bộ vườn: {total:N0} VNĐ";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tổng hợp chi phí: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================== 🟩 SỰ KIỆN CHỌN CÂY ======================
        private void CboPlant_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPlant.SelectedValue == null || cboPlant.SelectedIndex == -1) return;

            int plantId;
            if (cboPlant.SelectedValue is DataRowView drv)
                plantId = Convert.ToInt32(drv["PlantID"]);
            else
                plantId = Convert.ToInt32(cboPlant.SelectedValue);

            try
            {
                using (var con = DatabaseHelper.GetConnection())
                {
                    con.Open(); // ✅ Mở kết nối 1 lần duy nhất

                    // Tổng chi phí cây đang chọn
                    using (var cmd = new SqlCommand("SELECT ISNULL(SUM(Cost),0) FROM CareLog WHERE PlantID=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", plantId);
                        decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblTotal.Text = $"Tổng chi phí cây này: {total:N0} VNĐ";
                    }

                    // Dữ liệu biểu đồ
                    using (var da = new SqlDataAdapter(
                        @"SELECT ActionDate, SUM(Cost) AS TotalCost
                          FROM CareLog
                          WHERE PlantID=@id
                          GROUP BY ActionDate
                          ORDER BY ActionDate", con))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", plantId);
                        var dt = new DataTable();
                        da.Fill(dt);

                        chartCost.Series[0].Points.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            DateTime date = Convert.ToDateTime(row["ActionDate"]);
                            decimal cost = Convert.ToDecimal(row["TotalCost"]);
                            chartCost.Series[0].Points.AddXY(date, cost);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu biểu đồ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
