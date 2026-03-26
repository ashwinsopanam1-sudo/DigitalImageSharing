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
    public partial class AdminHome : Form
    {
        public AdminHome()
        {
            InitializeComponent();
        }

        private void addBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminAddBranch ob = new AdminAddBranch();
            ob.Show();
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            MainForm obj = new MainForm();
            ActiveForm.Hide();
            obj.Show();
        }

        private void deleteBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminDeleteBranch ob = new AdminDeleteBranch();
            ob.Show();
        }

        private void viewBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminDeleteBranch ob = new AdminDeleteBranch();
            ob.Show();
        }

        private void addManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminAddBankBanager ob = new AdminAddBankBanager();
            ob.Show();

        }

        private void deleteManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminViewBankManager ad = new AdminViewBankManager();
            ad.Show();
        }

        private void updateBranchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminUpdateBranch ob = new AdminUpdateBranch();
            ob.Show();
        }

        private void viewManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminViewBankManager ad = new AdminViewBankManager();
            ad.Show();
        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            ExtracterLoadImages obj = new ExtracterLoadImages();
            obj.Show();
        }

        private void toolStripLabel5_Click(object sender, EventArgs e)
        {
            AdminViewBankManager obj = new AdminViewBankManager();
            obj.Show();
        }

        private void AdminHome_Load(object sender, EventArgs e)
        {
            
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            AdminSendMessage obj = new AdminSendMessage();
            obj.Show();
        }

        private void toolStripLabel7_Click(object sender, EventArgs e)
        {
            AdminReplyMessage obj = new AdminReplyMessage();
            obj.Show();
        }

        private void toolStripLabel6_Click(object sender, EventArgs e)
        {
            AdminViewTranascationbyaccno obj = new AdminViewTranascationbyaccno();
            obj.Show();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
