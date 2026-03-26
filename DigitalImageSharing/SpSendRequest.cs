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
    public partial class SpSendRequest : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public SpSendRequest()
        {
            InitializeComponent();
        }
        public string getrequestid()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(reqid),200)+1 from sprequest");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        private void SpSendRequest_Load(object sender, EventArgs e)
        {
            Program.suname = "chikku123";
            textBox6.Text = Program.suname;
            ob.dr = ob.ret_dr("select username from Manager where status=0");
            while (ob.dr.Read())
            {
                comboBox2.Items.Add(ob.dr[0].ToString());
            }
            textBox4.Text = DateTime.Now.ToShortDateString();
            textBox1.Text = getrequestid();

        }
        public void insertreqeuest()
        {
            int status = 0;
            string query = "insert into sprequest values(" + textBox1.Text + ",'" + textBox6.Text + "','" + comboBox2.SelectedItem.ToString() + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + status + "')";
            ob.exec1(query);
            MessageBox.Show("Request Send Successfully");

        }
        private void button1_Click(object sender, EventArgs e)
        {
            insertreqeuest();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
