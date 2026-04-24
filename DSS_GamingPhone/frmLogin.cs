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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string role = "";

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Role FROM Users WHERE Username=@u AND Password=@p", conn);

                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    role = result.ToString();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                    return;
                }
            }

            // ===== PHÂN QUYỀN =====

            this.Hide();

            if (role == "Admin")
            {
                frmPhone f = new frmPhone();
                f.Role = role;
                f.Show();
            }
            else
            {
                frmCalculate f = new frmCalculate();
                f.Show();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}