using System;
using System.Collections.Generic;
using System.ComponentModel;

using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DSS_GamingPhone
{
    public partial class frmCompare : Form
    {
        List<PhoneScore> phones;

        public frmCompare()
        {
            InitializeComponent();
            LoadPhone();
            StyleUI();
        }

        // ================= STYLE =================
        void StyleUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);

            dgvCompare.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompare.RowTemplate.Height = 30;

            dgvCompare.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgvCompare.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCompare.EnableHeadersVisualStyles = false;
        }

        // ================= LOAD PHONE =================
        void LoadPhone()
        {
            phones = new List<PhoneScore>();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM PhoneScores", conn);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    phones.Add(new PhoneScore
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

            foreach (var p in phones)
            {
                cbPhone1.Items.Add(p.Name);
                cbPhone2.Items.Add(p.Name);
            }
        }

        // ================= COMPARE =================
        private void btnCompare_Click(object sender, EventArgs e)
        {
            if (cbPhone1.SelectedItem == null || cbPhone2.SelectedItem == null)
            {
                MessageBox.Show("Chọn 2 điện thoại");
                return;
            }

            var p1 = phones.Find(x => x.Name == cbPhone1.SelectedItem.ToString());
            var p2 = phones.Find(x => x.Name == cbPhone2.SelectedItem.ToString());

            ShowCompare(p1, p2);
        }

        void ShowCompare(PhoneScore p1, PhoneScore p2)
        {
            dgvCompare.Columns.Clear();
            dgvCompare.Rows.Clear();

            // 👉 TÍNH TỔNG ĐIỂM
            double sum1 = p1.Criteria.Sum();
            double sum2 = p2.Criteria.Sum();

            dgvCompare.Columns.Add("Criteria", "Tiêu chí");
            dgvCompare.Columns.Add("P1", p1.Name);
            dgvCompare.Columns.Add("P2", p2.Name);

            string[] criteria =
            {
        "Performance","Display","Battery","GamingFeature","Cost"
    };

            for (int i = 0; i < criteria.Length; i++)
            {
                int row = dgvCompare.Rows.Add(
                    criteria[i],
                    p1.Criteria[i],
                    p2.Criteria[i]
                );

                if (p1.Criteria[i] > p2.Criteria[i])
                    dgvCompare.Rows[row].Cells[1].Style.BackColor = Color.LightGreen;
                else if (p2.Criteria[i] > p1.Criteria[i])
                    dgvCompare.Rows[row].Cells[2].Style.BackColor = Color.LightGreen;
            }

            // 👉 THÊM DÒNG TỔNG ĐIỂM
            int totalRow = dgvCompare.Rows.Add("Tổng điểm", sum1, sum2);

            if (sum1 > sum2)
                dgvCompare.Rows[totalRow].Cells[1].Style.BackColor = Color.Gold;
            else if (sum2 > sum1)
                dgvCompare.Rows[totalRow].Cells[2].Style.BackColor = Color.Gold;
        }
        private void frmCompare_Load(object sender, EventArgs e)
        {

        }
    }
}
