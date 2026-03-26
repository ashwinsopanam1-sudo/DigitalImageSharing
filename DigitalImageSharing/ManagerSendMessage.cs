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
    public partial class ManagerSendMessage : Form
    {
        BaseConnection ob = new BaseConnection();
        public ManagerSendMessage()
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
            string query = "insert into message values(" + mid + ",'" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox5.Text + "','"+reply+"','" + textBox4.Text + "','"+rdate+"','" + status + "')";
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

        private void ManagerSendMessage_Load(object sender, EventArgs e)
        {
            textBox4.Text = DateTime.Now.ToShortDateString();
           textBox1.Text = Program.muname;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
