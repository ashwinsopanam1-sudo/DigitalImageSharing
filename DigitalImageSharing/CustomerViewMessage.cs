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
    public partial class CustomerViewMessage : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        string mid = "";
        public CustomerViewMessage()
        {
            InitializeComponent();
        }
        public void filldatagrid(string sid)
        {
            string str = "select messageid,senderid,subject, message, sdate from message where status=0 and recieverid='" + sid + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void CustomerViewMessage_Load(object sender, EventArgs e)
        {
            string sid =Program.uname;
           // string sid = "anoop";
            filldatagrid(sid);
        }
    }
}
