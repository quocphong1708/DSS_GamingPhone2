using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DSS_GamingPhone
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmPhone f = new frmPhone();
            f.ShowDialog();
        }

        private void btnOpenCalculate_Click(object sender, EventArgs e)
        {
            frmCalculate f = new frmCalculate();
            f.ShowDialog();
        }
    }
}
