using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DSS_GamingPhone
{
    public partial class frmExplain : Form
    {
        public frmExplain(List<PhoneScore> phones, double[] weight)
        {
            InitializeComponent();

            ShowWeight(weight);
            ShowExplain(phones, weight);

            StyleUI();
        }

        // ================= STYLE =================
        void StyleUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);

            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 120, 215);

            dgvExplainWeight.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExplainWeight.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgvExplainWeight.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvExplainWeight.EnableHeadersVisualStyles = false;

            lstExplain.Font = new Font("Consolas", 10);
        }

        // ================= SHOW WEIGHT =================
        void ShowWeight(double[] weight)
        {
            dgvExplainWeight.Columns.Clear();
            dgvExplainWeight.Rows.Clear();

            dgvExplainWeight.Columns.Add("Criteria", "Tiêu chí");
            dgvExplainWeight.Columns.Add("Weight", "Trọng số");

            string[] criteria =
            {
                "Performance","Display","Battery","GamingFeature","Cost"
            };

            for (int i = 0; i < weight.Length; i++)
            {
                dgvExplainWeight.Rows.Add(criteria[i], weight[i].ToString("0.000"));
            }
        }

        // ================= GIẢI THÍCH =================
        void ShowExplain(List<PhoneScore> phones, double[] weight)
        {
            lstExplain.Items.Clear();

            foreach (var p in phones)
            {
                lstExplain.Items.Add("=================================");
                lstExplain.Items.Add("📱 " + p.Name);

                double total = 0;
                string line = "Score = ";

                for (int i = 0; i < weight.Length; i++)
                {
                    double value = weight[i] * p.Criteria[i];
                    total += value;

                    line += $"{weight[i]:0.00}×{p.Criteria[i]:0.00}";

                    if (i < weight.Length - 1)
                        line += " + ";
                }

                lstExplain.Items.Add(line);
                lstExplain.Items.Add("= " + total.ToString("0.00"));
                lstExplain.Items.Add("");
            }

        }
        private void frmExplain_Load(object sender, EventArgs e)
        {
            // không cần code gì cũng được
        }
    }
}