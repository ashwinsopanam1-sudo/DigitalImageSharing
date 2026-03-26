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
    public partial class SPReceiveMessage : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        string mid = "";
        public SPReceiveMessage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ob.exec("update message set status=1, reply='" + textBox5.Text + "', rdate='" + textBox1.Text + "' where messageid=" + mid + "");
            textBox3.Text = "";
            textBox5.Text = "";
            textBox2.Text = "";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            mid = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.Rows[rowIndex].Cells[1].Value.ToString();
            //   MessageBox.Show(rowIndex.ToString());
            textBox3.Text = dataGridView1.Rows[rowIndex].Cells[4].Value.ToString();
        }
        public void filldatagrid(string sid)
        {
            //string str = "select messageid,senderid, recieverid, subject, message, reply, sdate from message where recieverid='" + sid + "' or senderid='" + sid + "'";
            string str = "select messageid,senderid, recieverid, subject, message, reply, sdate from message where recieverid='" + sid + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void SPReceiveMessage_Load(object sender, EventArgs e)
        {
            textBox1.Text = DateTime.Now.ToShortDateString();
            string sid = Program.muname;
            //  string sid = "anu";
            filldatagrid(sid);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
