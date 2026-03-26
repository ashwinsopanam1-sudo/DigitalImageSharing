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
    public partial class ManagerSearchTranscationbyAccountno : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public ManagerSearchTranscationbyAccountno()
        {
            InitializeComponent();
            fillcombo();
        }
        public void filldatagrid(string id)
        {
            string str = "select accountno,username,branchname,date,chequeno, amount, dname from deposit where accountno=" + comboBox1.Text + " and branchname='" + Program.mbranch + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filldatagrid(comboBox1.Text);
        }
        public void fillcombo()
        {
            ob.dr = ob.ret_dr("select accountno from AccountDetails where branchname='"+Program.mbranch+"'");
            while(ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }
    }
}
