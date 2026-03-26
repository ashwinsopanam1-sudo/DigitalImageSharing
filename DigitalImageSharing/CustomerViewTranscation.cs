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
    public partial class CustomerViewTranscation : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public CustomerViewTranscation()
        {
            InitializeComponent();
        }
        public void filldatagrid(string id)
        {
            string str = "select accountno,username,branchname,date,chequeno, amount, dname from deposit where username='" + id + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void CustomerViewTranscation_Load(object sender, EventArgs e)
        {
            string uname = Program.uname;
            filldatagrid(uname);
        }
    }
}
