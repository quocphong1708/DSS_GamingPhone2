using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace DSS_GamingPhone
{
    public partial class frmCalculate : Form
    {
        double[,] lastMatrix;
        // 🎨 COLOR THEME
        Color primary = Color.FromArgb(52, 152, 219);
        Color secondary = Color.FromArgb(41, 128, 185);
        Color success = Color.FromArgb(46, 204, 113);
        Color danger = Color.FromArgb(231, 76, 60);
        Color bg = Color.FromArgb(245, 247, 250);

        public frmCalculate()
        {
            InitializeComponent();
        }


        // ================= LOAD =================
        private void frmCalculate_Load_1(object sender, EventArgs e)
        {
           
            this.BackColor = bg;
            this.Font = new Font("Segoe UI", 10);

            string[] criteria = { "Performance", "Display", "Battery", "GamingFeature", "Cost" };

            SetupMatrix(dgvMatrix, criteria);
            SetupMatrix(dgvNormalize, criteria);
            SetupChart();


            StyleGrid(dgvMatrix);
            StyleGrid(dgvNormalize);
            StyleGrid(dgvWeight);
            StyleGrid(dgvAlternative);

            cbAI.Items.Add("Cân bằng");
            cbAI.Items.Add("Hiệu năng");
            cbAI.Items.Add("Pin");
            cbAI.Items.Add("Giá rẻ");
            cbAI.Items.Add("AI tự động");

            cbAI.SelectedIndex = 0;

            lblCR.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblMode.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblMode.ForeColor = secondary;

            // Tooltip
            ToolTip tip = new ToolTip();
            tip.SetToolTip(cbAI, "Chọn chế độ tính toán");
            tip.SetToolTip(buttonCalculate, "Tính toán DSS");
        }

        // ================= STYLE =================
        void StyleGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.DefaultCellStyle.SelectionBackColor = secondary;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================= MATRIX =================
        void SetupMatrix(DataGridView dgv, string[] criteria)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            for (int i = 0; i < 5; i++)
                dgv.Columns.Add("c" + i, criteria[i]);

            dgv.RowCount = 5;

            for (int i = 0; i < 5; i++)
                dgv.Rows[i].HeaderCell.Value = criteria[i];
        }

        // ================= BUTTON =================
        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (!GetInput(out double[,] matrix))
                return;
            lastMatrix = matrix;

            ShowMatrix(matrix);

            var normalize = NormalizeMatrix(matrix);
            ShowNormalize(normalize);

            double[] weight;
            double cr = 0;

            string mode = cbAI.SelectedItem?.ToString() ?? "Cân bằng";
            lblMode.Text = "Chế độ: " + mode;

            if (mode == "AI tự động")
            {
                weight = SuggestWeightFromInput(matrix);
                lblCR.Text = "🤖 AI tự động";
                lblCR.ForeColor = secondary;
            }
            else if (mode == "Cân bằng")
            {
                weight = AHP.CalculateWeight(matrix);
                cr = CalculateCR(matrix, weight);
                ShowCR(cr);
            }
            else
            {
                weight = GetSmartWeight(mode);
                lblCR.Text = "🤖 AI preset";
                lblCR.ForeColor = secondary;
            }

            ShowWeight(weight);

            List<PhoneScore> phones = LoadPhoneFromDB();
            if (phones.Count == 0)
            {
                MessageBox.Show("Database chưa có dữ liệu");
                return;
            }

            ShowAlternative(phones);
            CalculateScore(phones, weight);
            ShowRanking(phones);
            ShowChart(phones);
        }

        // ================= AI =================
        double[] GetSmartWeight(string mode)
        {
            switch (mode)
            {
                case "Hiệu năng":
                    return new double[] { 0.5, 0.2, 0.15, 0.1, 0.05 };
                case "Pin":
                    return new double[] { 0.2, 0.15, 0.4, 0.15, 0.1 };
                case "Giá rẻ":
                    return new double[] { 0.2, 0.2, 0.2, 0.1, 0.3 };
                default:
                    return new double[] { 0.2, 0.2, 0.2, 0.2, 0.2 };
            }
        }

        double[] SuggestWeightFromInput(double[,] matrix)
        {
            int n = 5;
            double[] weight = new double[n];

            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < n; j++)
                    sum += matrix[i, j];

                weight[i] = sum;
            }

            double total = weight.Sum();
            for (int i = 0; i < n; i++)
                weight[i] /= total;

            return weight;
        }

        // ================= INPUT =================
        bool GetInput(out double[,] matrix)
        {
            matrix = new double[5, 5];

            if (!double.TryParse(textPD.Text, out double p_d) ||
                !double.TryParse(textPB.Text, out double p_b) ||
                !double.TryParse(textPG.Text, out double p_g) ||
                !double.TryParse(textPC.Text, out double p_c) ||
                !double.TryParse(textDB.Text, out double d_b) ||
                !double.TryParse(textDG.Text, out double d_g) ||
                !double.TryParse(textDC.Text, out double d_c) ||
                !double.TryParse(textBG.Text, out double b_g) ||
                !double.TryParse(textBC.Text, out double b_c) ||
                !double.TryParse(textGC.Text, out double g_c))
            {
                MessageBox.Show("Nhập số hợp lệ (1-9)");
                return false;
            }

            matrix = new double[,]
            {
                {1,p_d,p_b,p_g,p_c},
                {1/p_d,1,d_b,d_g,d_c},
                {1/p_b,1/d_b,1,b_g,b_c},
                {1/p_g,1/d_g,1/b_g,1,g_c},
                {1/p_c,1/d_c,1/b_c,1/g_c,1}
            };

            return true;
        }

        void ShowMatrix(double[,] matrix)
        {
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    dgvMatrix.Rows[i].Cells[j].Value = matrix[i, j].ToString("0.###");
        }

        double[,] NormalizeMatrix(double[,] matrix)
        {
            double[,] normalize = new double[5, 5];
            double[] colSum = new double[5];

            for (int j = 0; j < 5; j++)
                for (int i = 0; i < 5; i++)
                    colSum[j] += matrix[i, j];

            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    normalize[i, j] = matrix[i, j] / colSum[j];

            return normalize;
        }

        void ShowNormalize(double[,] normalize)
        {
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    dgvNormalize.Rows[i].Cells[j].Value = normalize[i, j].ToString("0.###");
        }

        void ShowWeight(double[] weight)
        {
            dgvWeight.Columns.Clear();
            dgvWeight.Rows.Clear();

            dgvWeight.Columns.Add("Criteria", "Criteria");
            dgvWeight.Columns.Add("Weight", "Weight");

            string[] criteria = { "Performance", "Display", "Battery", "GamingFeature", "Cost" };

            for (int i = 0; i < weight.Length; i++)
                dgvWeight.Rows.Add(criteria[i], weight[i].ToString("0.000"));
        }

        void ShowCR(double cr)
        {
            if (cr < 0.1)
            {
                lblCR.Text = "✔ CR = " + cr.ToString("0.000");
                lblCR.ForeColor = success;
            }
            else
            {
                lblCR.Text = "⚠ CR = " + cr.ToString("0.000");
                lblCR.ForeColor = danger;
            }
        }

        void ShowAlternative(List<PhoneScore> phones)
        {
            dgvAlternative.Columns.Clear();
            dgvAlternative.Rows.Clear();

            dgvAlternative.Columns.Add("Phone", "Phone");
            dgvAlternative.Columns.Add("P", "Performance");
            dgvAlternative.Columns.Add("D", "Display");
            dgvAlternative.Columns.Add("B", "Battery");
            dgvAlternative.Columns.Add("G", "GamingFeature");
            dgvAlternative.Columns.Add("C", "Cost");

            foreach (var p in phones)
                dgvAlternative.Rows.Add(p.Name, p.Criteria[0], p.Criteria[1],
                                        p.Criteria[2], p.Criteria[3], p.Criteria[4]);
        }

        void CalculateScore(List<PhoneScore> phones, double[] weight)
        {
            foreach (var p in phones)
            {
                p.Score = 0;
                for (int i = 0; i < weight.Length; i++)
                    p.Score += weight[i] * p.Criteria[i];
            }

            phones.Sort((a, b) => b.Score.CompareTo(a.Score));
        }

        void ShowRanking(List<PhoneScore> phones)
        {
            lstResult1.Items.Clear();

            for (int i = 0; i < phones.Count; i++)
            {
                string icon = i == 0 ? "🥇" :
                              i == 1 ? "🥈" :
                              i == 2 ? "🥉" : "•";

                lstResult1.Items.Add($"{icon} {phones[i].Name} : {phones[i].Score:0.00}");
            }
        }

        // ================= CHART =================
        void SetupChart()
        {
            chartResult.Series.Clear();
            chartResult.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.Interval = 1;
            chartResult.ChartAreas.Add(area);

            Series series = new Series();
            series.ChartType = SeriesChartType.Column;
            series.Color = primary;

            chartResult.Series.Add(series);
        }

        void ShowChart(List<PhoneScore> phones)
        {
            var top = phones.Take(5).ToList();

            chartResult.Series[0].Points.Clear();

            for (int i = 0; i < top.Count; i++)
            {
                int index = chartResult.Series[0].Points.AddXY(top[i].Name, top[i].Score);
                chartResult.Series[0].Points[index].Label = top[i].Score.ToString("0.00");

                if (i == 0)
                    chartResult.Series[0].Points[index].Color = success;
            }
        }

        // ================= DB =================
        List<PhoneScore> LoadPhoneFromDB()
        {
            List<PhoneScore> list = new List<PhoneScore>();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM PhoneScores", conn);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new PhoneScore
                    {
                        Name = rd["PhoneName"].ToString(),
                        Criteria = new double[]
                        {
                            Convert.ToDouble(rd["Performance"]),
                            Convert.ToDouble(rd["Display"]),
                            Convert.ToDouble(rd["Battery"]),
                            Convert.ToDouble(rd["GamingFeature"]),
                            Convert.ToDouble(rd["Cost"])
                        }
                    });
                }
            }

            return list;
        }

        double CalculateCR(double[,] matrix, double[] weights)
        {
            int n = weights.Length;
            double[] weightedSum = new double[n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    weightedSum[i] += matrix[i, j] * weights[j];

            double lambdaMax = 0;
            for (int i = 0; i < n; i++)
                lambdaMax += weightedSum[i] / weights[i];

            lambdaMax /= n;

            double CI = (lambdaMax - n) / (n - 1);
            double RI = 1.12;

            return CI / RI;
        }

        private void lstResult1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                new frmLogin().Show();
                this.Hide();
            }
        }

        private void label44_Click(object sender, EventArgs e)
        {

        }

        private void btnExplain_Click(object sender, EventArgs e)
        {
            List<PhoneScore> phones = LoadPhoneFromDB();

            string mode = cbAI.SelectedItem?.ToString() ?? "Cân bằng";
            double[] weight;

            if (mode == "AI tự động")
                weight = SuggestWeightFromInput(lastMatrix);
            else if (mode == "Cân bằng")
                weight = AHP.CalculateWeight(lastMatrix);
            else
                weight = GetSmartWeight(mode);

            frmExplain f = new frmExplain(phones, weight);
            f.Show();
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            frmCompare f = new frmCompare();
            f.Show();
        }


        private void btnExportReport_Click(object sender, EventArgs e)
        {
            
        }
    }
}