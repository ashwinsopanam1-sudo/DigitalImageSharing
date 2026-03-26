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
    public partial class AdminViewTranascationbyaccno : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public AdminViewTranascationbyaccno()
        {
            InitializeComponent();
        }
        public void filldatagrid(string id)
        {
            string str = "select accountno,username,branchname,date,chequeno, amount, dname from deposit where accountno=" + id + "";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            filldatagrid(textBox1.Text.Trim());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
