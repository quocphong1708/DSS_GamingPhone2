using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DSS_GamingPhone
{
    public partial class frmCalculate : Form
    {
        public frmCalculate()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double[,] matrix = {
            {1, 3, 5, 2, 4},
            {1.0/3, 1, 3, 0.5, 2},
            {1.0/5, 1.0/3, 1, 0.25, 2},
            {0.5, 2, 4, 1, 3},
            {0.25, 0.5, 0.5, 1.0/3, 1}
        };

            double[] weight = AHP.CalculateWeight(matrix);

            List<PhoneScore> phones = LoadPhoneFromDB(); // GỌI HÀM

            foreach (var p in phones)
            {
                double score = 0;

                for (int i = 0; i < weight.Length; i++)
                {
                    score += weight[i] * p.Criteria[i];
                }

                p.Score = score;
            }

            phones.Sort((a, b) => b.Score.CompareTo(a.Score));

            lstResult.Items.Clear();

            foreach (var p in phones)
            {
                lstResult.Items.Add(p.Name + " : " + p.Score.ToString("0.00"));
            }
        }

        // 👇 HÀM PHẢI NẰM TRONG CLASS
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
                    PhoneScore p = new PhoneScore();

                    p.Name = rd["PhoneName"].ToString();

                    p.Criteria = new double[]
                    {
                    Convert.ToDouble(rd["Performance"]),
                    Convert.ToDouble(rd["Display"]),
                    Convert.ToDouble(rd["Battery"]),
                    Convert.ToDouble(rd["GamingFeature"]),
                    Convert.ToDouble(rd["Cost"])
                    };

                    list.Add(p);
                }
            }

            return list;
        }
    }
}

