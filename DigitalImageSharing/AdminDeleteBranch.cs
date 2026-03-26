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
    public partial class AdminDeleteBranch : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public AdminDeleteBranch()
        {
            InitializeComponent();
        }
        public void filldatagrid()
        {
            string str = "select * from Branch where status=0";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        public void fillcombo()
        {
            comboBox1.Items.Clear();
            ob.dr = ob.ret_dr("select * from Branch where status=0");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }
        public void filldatagrid(string id)
        {
            string str = "select * from Branch where status=0 and branchid=" + id + "";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        
        private void AdminDeleteBranch_Load(object sender, EventArgs e)
        {
            filldatagrid();
            fillcombo();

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
                    MessageBox.Show("Please Select Branch ID");
                }
                else
                {
                    ob.exec("update Branch set status=1 where branchid=" + comboBox1.SelectedItem.ToString() + "");
                   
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
