using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DSS_GamingPhone
{
    public partial class frmPhone : Form
    {
        int selectedId;
        public string Role;

        public frmPhone()
        {
            InitializeComponent();
        }

        // ================= LOAD =================
        private void frmPhone_Load(object sender, EventArgs e)
        {
            SetupUI();

            if (Role == "User")
            {
                btnAdd.Enabled = false;
                btnDelete.Enabled = false;
                btnUpdate.Enabled = false;
            }

            LoadPhone();
            LoadChart();
        }

        // ================= UI =================
        void SetupUI()
        {
            this.BackColor = Color.FromArgb(240, 248, 255);
            this.Font = new Font("Segoe UI", 10);

            // GRID
            dgvPhone.EnableHeadersVisualStyles = false;
            dgvPhone.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgvPhone.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhone.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvPhone.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvPhone.RowTemplate.Height = 30;
            dgvPhone.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvPhone.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhone.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhone.BorderStyle = BorderStyle.None;

            // BUTTON
            StyleButton(btnAdd, Color.FromArgb(40, 167, 69));
            StyleButton(btnUpdate, Color.FromArgb(255, 193, 7));
            StyleButton(btnDelete, Color.FromArgb(220, 53, 69));
            StyleButton(btnLogout, Color.FromArgb(108, 117, 125));

            // TEXTBOX
            StyleTextBox(txtName);
            //StyleTextBox(txtPerformance);
            StyleTextBox(txtDisplay);
            StyleTextBox(txtBattery);
            StyleTextBox(txtGaming);
            StyleTextBox(txtCost);
        }

        void StyleButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Height = 40;
        }

        void StyleTextBox(TextBox txt)
        {
            txt.BackColor = Color.White;
            txt.Font = new Font("Segoe UI", 10);
        }

        // ================= DATA =================
        void LoadPhone()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM PhoneScores", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPhone.DataSource = dt;
            }
        }

        private void dgvPhone_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPhone.CurrentRow == null) return;

            selectedId = Convert.ToInt32(dgvPhone.CurrentRow.Cells["Id"].Value);

            txtName.Text = dgvPhone.CurrentRow.Cells["PhoneName"].Value.ToString();
            txtPerformance.Text = dgvPhone.CurrentRow.Cells["Performance"].Value.ToString();
            txtDisplay.Text = dgvPhone.CurrentRow.Cells["Display"].Value.ToString();
            txtBattery.Text = dgvPhone.CurrentRow.Cells["Battery"].Value.ToString();
            txtGaming.Text = dgvPhone.CurrentRow.Cells["GamingFeature"].Value.ToString();
            txtCost.Text = dgvPhone.CurrentRow.Cells["Cost"].Value.ToString();
        }

        // ================= VALIDATE =================
        bool ValidateInput()
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Nhập tên điện thoại");
                return false;
            }

            if (!double.TryParse(txtPerformance.Text, out _) ||
                !double.TryParse(txtDisplay.Text, out _) ||
                !double.TryParse(txtBattery.Text, out _) ||
                !double.TryParse(txtGaming.Text, out _) ||
                !double.TryParse(txtCost.Text, out _))
            {
                MessageBox.Show("Các giá trị phải là số");
                return false;
            }

            return true;
        }

        void ClearInput()
        {
            txtName.Clear();
            txtPerformance.Clear();
            txtDisplay.Clear();
            txtBattery.Clear();
            txtGaming.Clear();
            txtCost.Clear();
        }

        // ================= ADD =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO PhoneScores VALUES (@name,@p,@d,@b,@g,@c)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@p", txtPerformance.Text);
                cmd.Parameters.AddWithValue("@d", txtDisplay.Text);
                cmd.Parameters.AddWithValue("@b", txtBattery.Text);
                cmd.Parameters.AddWithValue("@g", txtGaming.Text);
                cmd.Parameters.AddWithValue("@c", txtCost.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Thêm thành công");

            LoadPhone();
            LoadChart();
            ClearInput();
        }

        // ================= DELETE =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM PhoneScores WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã xóa");

            LoadPhone();
            LoadChart();
        }

        // ================= UPDATE =================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE PhoneScores 
                    SET PhoneName=@name,
                        Performance=@p,
                        Display=@d,
                        Battery=@b,
                        GamingFeature=@g,
                        Cost=@c
                    WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@p", txtPerformance.Text);
                cmd.Parameters.AddWithValue("@d", txtDisplay.Text);
                cmd.Parameters.AddWithValue("@b", txtBattery.Text);
                cmd.Parameters.AddWithValue("@g", txtGaming.Text);
                cmd.Parameters.AddWithValue("@c", txtCost.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cập nhật thành công");

            LoadPhone();
            LoadChart();
        }

        // ================= CHART =================
        void LoadChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            chart1.ChartAreas.Add(area);

            Series s = new Series("Score");
            s.ChartType = SeriesChartType.Column;
            s.IsValueShownAsLabel = false;

            chart1.Series.Add(s);

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT PhoneName,
                    (Performance + Display + Battery + GamingFeature + Cost) AS TotalScore
                    FROM PhoneScores";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    double score = Convert.ToDouble(rd["TotalScore"]);

                    int index = chart1.Series["Score"].Points.AddXY(
                        rd["PhoneName"].ToString(),
                        score
                    );

                    chart1.Series["Score"].Points[index].Label = score.ToString("0.0");
                }
            }
        }

        // ================= LOGOUT =================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                new frmLogin().Show();
                this.Hide();
            }
        }

        // ===== FIX LỖI DESIGNER =====
        private void dgvPhone_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtBattery_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }
        private void frmPhone_Load_1(object sender, EventArgs e) { }
    }
}