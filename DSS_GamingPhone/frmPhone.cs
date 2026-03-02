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
    public partial class frmPhone : Form
    {
        public frmPhone()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Alternatives VALUES (@name)", conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Đã thêm!");
                LoadPhone(); // reload bảng
            }
        }
        private void frmPhone_Load(object sender, EventArgs e)
        {
            LoadPhone();
        }
        void LoadPhone()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Alternatives", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPhone.DataSource = dt;
            } // đóng using
        } // đóng hàm LoadPhone

        private void dgvPhone_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


