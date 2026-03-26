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
    public partial class ManagerSendMessagetoAdmin : Form
    {
        BaseConnection ob = new BaseConnection();
        public ManagerSendMessagetoAdmin()
        {
            InitializeComponent();
        }
        public string getmessageid()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(messageid),9000)+1 from message");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        public void insertmessage()
        {
            int status = 0;
            string mid = getmessageid();
            string rdate = "0";
            string reply = "0";
            string query = "insert into message values("+mid+",'" + textBox1.Text + "','" + textBox2.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + status + "')";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Branch Added Successfully....");
                this.Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
