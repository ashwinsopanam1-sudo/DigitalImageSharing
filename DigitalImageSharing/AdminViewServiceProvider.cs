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
    public partial class AdminViewServiceProvider : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public AdminViewServiceProvider()
        {
            InitializeComponent();
        }
        public void filldatagrid()
        {
            string str = "select spcode,name,gender,mobile,email,spname,spbranch,spid,username from spdetails where status=0";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        public void fillcombo()
        {
            comboBox1.Items.Clear();
            ob.dr = ob.ret_dr("select spcode,name,gender,mobile,email,spname,spbranch,spid,username from spdetails where status=0");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }
        public void filldatagrid(string id)
        {
            string str = "select spcode,name,gender,mobile,email,spname,spbranch,spid,username from spdetails where status=0 and spcode=" + id + "";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void AdminViewServiceProvider_Load(object sender, EventArgs e)
        {
            filldatagrid();
            fillcombo();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filldatagrid(comboBox1.SelectedItem.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
