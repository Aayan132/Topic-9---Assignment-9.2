using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnaddition_Click(object sender, EventArgs e)
        {
            lbladdition.Text = "10 + 10 = " + (10 + 10);
        }

        private void btnsubtraction_Click(object sender, EventArgs e)
        {
            lblsubtraction.Text = "20 - 10 = " + (20 - 10);
        }

        private void btnmultipy_Click(object sender, EventArgs e)
        {
            lblmultiplication.Text = "5 * 10 = " + (5 * 10);
        }

        private void btndivision_Click(object sender, EventArgs e)
        {
            lbldivision.Text = "100 ÷ 10 = " + (100 / 10);
        }

        private void btnsquareroot_Click(object sender, EventArgs e)
        {
            lblsquareroot.Text = " √64 = " + (64 / 8);
        } 


    }
}

