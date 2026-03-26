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
    public partial class ManagerDeleteUser : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        DataSet ds = new DataSet();
        public static string uname = "";
        public ManagerDeleteUser()
        {
            InitializeComponent();
        }
        public void filldatagrid()
        {
            string str = "select * from AccountDetails where status=1 and branchname='" + Program.mbranch + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        public void fillcombo()
        {
            ob.dr = ob.ret_dr("select * from AccountDetails where status=1 and branchname='" + Program.mbranch + "'");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }
        public void filldatagrid(string id)
        {
            string str = "select * from AccountDetails where status=1 and accountno="+id+"";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ob.exec("update AccountDetails set status=2 where accountno=" + comboBox1.SelectedItem.ToString() + "");

            ob.dr = ob.ret_dr("select * from AccountDetails where accountno=" + comboBox1.SelectedItem.ToString() + " and branchname='" + Program.mbranch + "'");
            if (ob.dr.Read())
            {
                uname = ob.dr[1].ToString();
            }
            ob1.exec("update Login set status=5 where username='" + uname + "'");
            MessageBox.Show("successfully Deleted");
            filldatagrid();
        }

        private void ManagerDeleteUser_Load(object sender, EventArgs e)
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
