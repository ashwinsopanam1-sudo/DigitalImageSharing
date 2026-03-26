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
    public partial class ServiceProviderHome : Form
    {
        public ServiceProviderHome()
        {
            InitializeComponent();
        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            ExtracterLoadImages obj = new ExtracterLoadImages();
            obj.Show();
        }

        private void toolStripLabel6_Click(object sender, EventArgs e)
        {
            SpSendRequest obj = new SpSendRequest();
            obj.Show();
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            SpSendMessage obj = new SpSendMessage();
            obj.Show();
        }

        private void toolStripLabel7_Click(object sender, EventArgs e)
        {
            SPReceiveMessage obj = new SPReceiveMessage();
            obj.Show();
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            MainForm obj = new MainForm();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
