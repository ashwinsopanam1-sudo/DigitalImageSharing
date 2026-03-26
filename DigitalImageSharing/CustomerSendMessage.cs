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
    public partial class CustomerSendMessage : Form
    {
        BaseConnection ob = new BaseConnection();
        public CustomerSendMessage()
        {
            InitializeComponent();
        }
        public string getmessageid()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(messageid),900)+1 from message");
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
            string query = "insert into message values(" + mid + ",'" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox5.Text + "','" + reply + "','" + textBox4.Text + "','" + rdate + "','" + status + "')";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Message Sended Successfully....");
                this.Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                insertmessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }

        }

        private void CustomerSendMessage_Load(object sender, EventArgs e)
        {
            textBox4.Text = DateTime.Now.ToShortDateString();
            textBox1.Text = Program.uname;
          //  textBox1.Text = "anoop";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
