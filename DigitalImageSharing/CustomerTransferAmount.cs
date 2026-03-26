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
    public partial class CustomerTransferAmount : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public static string uname = "";
        public static string password = "";
        public static string scode= "";
        public CustomerTransferAmount()
        {
            InitializeComponent();
        }
        public string getreceiptno()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(transferid),200)+1 from Transfer");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        private void CustomerTransferAmount_Load(object sender, EventArgs e)
        {
            uname = Program.uname;
            textBox12.Text = DateTime.Now.ToShortDateString();
            textBox15.Text = getreceiptno();
            ob.dr = ob.ret_dr("select * from AccountDetails where username='" + uname + "'");
            if (ob.dr.Read())
            {
                textBox11.Text = ob.dr[0].ToString();
                textBox7.Text = ob.dr[8].ToString();
                textBox6.Text = ob.dr[9].ToString();
                textBox5.Text = ob.dr[1].ToString();
                textBox13.Text = ob.dr[4].ToString();
                password = ob.dr[2].ToString();
                scode = ob.dr[18].ToString();

            }
            ob1.dr = ob1.ret_dr("select sum(amount) from deposit where accountno=" + textBox11.Text.ToString() + " and status=0");
            if (ob1.dr.Read())
            {
                textBox16.Text = ob1.dr[0].ToString();
            }
        }
        public void inserttransfer()
        {
            int status = 0;
            string query = "insert into Transfer values(" + textBox15.Text + "," + textBox11.Text + ",'" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox13.Text + "'," + textBox1.Text + ",'" + textBox4.Text + "','" + textBox3.Text + "','" + textBox12.Text + "','" + textBox10.Text + "','" + status + "','"+textBox2.Text+"')";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Transcation Amount Added Successfully....");
                
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                //if (password.Trim() == textBox9.Text.ToString().Trim() && scode.Trim() == textBox8.Text.ToString().Trim())
                //{
                    if (Convert.ToDouble(textBox16.Text) >= Convert.ToDouble(textBox10.Text))
                    {


                        inserttransfer();
                    }
                    else
                    {
                        MessageBox.Show("Not sufficent Balance");
                    }
                //}
                //else
                //{
                //    MessageBox.Show("invalid password or secret code");
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ob.dr = ob.ret_dr("select * from AccountDetails where accountno=" + textBox1.Text + "");
            if (ob.dr.Read())
            {
                textBox2.Text = ob.dr[8].ToString();
                textBox3.Text = ob.dr[9].ToString();
                textBox4.Text = ob.dr[1].ToString();
                textBox14.Text = ob.dr[4].ToString();
            }
               
        }
    }
}
