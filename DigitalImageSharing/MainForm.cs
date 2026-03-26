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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            Registration ob =new Registration();
            ob.Show();
        }

        private void toolStripLabel4_Click(object sender, EventArgs e)
        {
            ManagerReg obj = new ManagerReg();
            obj.Show();
        }

        private void toolStripLabel5_Click(object sender, EventArgs e)
        {
            AdminAddServiceProvider obj = new AdminAddServiceProvider();
            obj.Show();
        } 
    }
}
