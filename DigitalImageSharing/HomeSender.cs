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
    public partial class HomeSender : Form
    {
        public HomeSender()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            SenderAddOrginalImage obj = new SenderAddOrginalImage();
            obj.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ExtracterLoadImages obj = new ExtracterLoadImages();
            obj.Show();
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            MainForm obj = new MainForm();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
