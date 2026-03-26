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
    public partial class BankManagerHome : Form
    {
        public BankManagerHome()
        {
            InitializeComponent();
        }

        private void addBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagerApproveUser ob = new ManagerApproveUser();
            ob.Show();
        }

        private void deleteBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagerDeleteUser ob = new ManagerDeleteUser();
            ob.Show();
        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            ManagerApproveRequest obj = new ManagerApproveRequest();
            obj.Show();
        }

        private void toolStripLabel7_Click(object sender, EventArgs e)
        {
            ManagerWithrdrawCustomer obj = new ManagerWithrdrawCustomer();
            obj.Show();
        }

        private void toolStripLabel5_Click(object sender, EventArgs e)
        {
            ManagerDepositAmount obj = new ManagerDepositAmount();
            obj.Show();
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            MainForm obj = new MainForm();
            ActiveForm.Hide();
            obj.Show();
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            ManagerSendMessage obj = new ManagerSendMessage();
            obj.Show();
        }

        private void toolStripLabel8_Click(object sender, EventArgs e)
        {
            ManagerReplyMessage obj = new ManagerReplyMessage();
            obj.Show();
        }

        private void toolStripLabel9_Click(object sender, EventArgs e)
        {
            //ManagerSearchTranscationbyAccountno obj = new ManagerSearchTranscationbyAccountno();
            //obj.Show();
            ManagerDailyTranscation obj = new ManagerDailyTranscation();
            obj.Show();
        }

        private void viewBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagerDeleteUser obj = new ManagerDeleteUser();
            obj.Show();
        }

        private void toolStripLabel6_Click(object sender, EventArgs e)
        {
            ManagerApproveTranscation obj = new ManagerApproveTranscation();
            obj.Show();
        }

        private void toolStripLabel10_Click(object sender, EventArgs e)
        {
            MangerSendFile obj = new MangerSendFile();
            obj.Show();
        }

        private void BankManagerHome_Load(object sender, EventArgs e)
        {
            

        }
    }
}
