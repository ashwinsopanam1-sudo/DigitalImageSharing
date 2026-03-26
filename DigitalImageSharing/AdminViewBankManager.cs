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
    public partial class AdminViewBankManager : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        string ubank = "";
        DataSet ds = new DataSet();
        public AdminViewBankManager()
        {
            InitializeComponent();
        }
        public void filldatagrid()
        {
            string str = "select * from manager where status=0";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        public void fillcombo()
        {
            comboBox1.Items.Clear();
            ob.dr = ob.ret_dr("select * from manager where status=0");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }

        private void AdminViewBankManager_Load(object sender, EventArgs e)
        {
            filldatagrid();
            fillcombo();
        }
        public void filldatagrid(string id)
        {
            string str = "select * from manager where status=0 and empcode="+id+"";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filldatagrid(comboBox1.SelectedItem.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please Select Employee Code");
                }
                else
                {
                    ob.exec("update manager set status=1 where empcode=" + comboBox1.SelectedItem.ToString() + "");
                    ob.dr = ob.ret_dr("select username from manager where empcode=" + comboBox1.SelectedItem.ToString() + "");
                    if (ob.dr.Read())
                    {
                        ubank = ob.dr[0].ToString();
                    }
                    ob.exec("update login set status=5 where username='" + ubank + "'");
                    MessageBox.Show("successfully Deleted");
                    filldatagrid();
                    fillcombo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
