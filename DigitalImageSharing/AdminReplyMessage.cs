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
    public partial class AdminReplyMessage : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        string mid = "";
        public AdminReplyMessage()
        {
            InitializeComponent();
        }
        public void filldatagrid(string sid)
        {
            string str = "select messageid,senderid, recieverid, subject, message, sdate from message where status=0 and recieverid='" + sid + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void AdminReplyMessage_Load(object sender, EventArgs e)
        {
            textBox1.Text = DateTime.Now.ToShortDateString();
            //string sid = Program.muname;
            string sid = "admin";
            filldatagrid(sid);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            mid = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.Rows[rowIndex].Cells[1].Value.ToString();
            //   MessageBox.Show(rowIndex.ToString());
            textBox3.Text = dataGridView1.Rows[rowIndex].Cells[4].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ob.exec("update message set status=1, reply='" + textBox5.Text + "', rdate='" + textBox1.Text + "' where messageid=" + mid + "");
            MessageBox.Show("Reply Successfully");
            //textBox2.Text = "";
            textBox3.Text = "";
            textBox5.Text = "";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
