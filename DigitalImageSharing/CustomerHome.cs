using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DigitalImageSharing
{
    public partial class CustomerHome : Form
    {
        public CustomerHome()
        {
            InitializeComponent();
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            CustomerTransferAmount obj = new CustomerTransferAmount();
            obj.Show();
        }

        private void toolStripLabel4_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            MainForm obj = new MainForm();
            ActiveForm.Hide();
            obj.Show();
        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            CustomerProfile obj = new CustomerProfile();
            obj.Show();
        }

        private void toolStripLabel4_Click_1(object sender, EventArgs e)
        {
            CustomerSendMessage obj = new CustomerSendMessage();
            obj.Show();
        }

        private void toolStripLabel5_Click(object sender, EventArgs e)
        {
            CustomerViewMessage obj = new CustomerViewMessage();
            obj.Show();
        }

        private void toolStripLabel6_Click(object sender, EventArgs e)
        {
            CustomerViewTranscation obj = new CustomerViewTranscation();
            obj.Show();
        }
    }
}
