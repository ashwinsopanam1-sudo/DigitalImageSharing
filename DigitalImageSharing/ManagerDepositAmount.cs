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
    public partial class ManagerDepositAmount : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        //public static string uname="anu";
        public ManagerDepositAmount()
        {
            InitializeComponent();
        }
        public string getreceiptno()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(slno),100)+1 from deposit");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {


        }

        private void ManagerDepositAmount_Load(object sender, EventArgs e)
        {
            textBox16.Text = getreceiptno();
            textBox1.Text = DateTime.Now.ToShortDateString();
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                ob.dr = ob.ret_dr("select * from AccountDetails where accountno=" + textBox11.Text.ToString() + " and branchname='" + Program.mbranch + "'");
                if (ob.dr.Read())
                {
                    textBox7.Text = ob.dr[3].ToString();
                    textBox9.Text = ob.dr[4].ToString();
                    textBox10.Text = ob.dr[5].ToString();
                    textBox6.Text = ob.dr[6].ToString();
                    textBox12.Text = ob.dr[1].ToString();
                    textBox4.Text = ob.dr[13].ToString();
                    textBox3.Text = ob.dr[8].ToString();
                    textBox2.Text = ob.dr[9].ToString();
                    textBox5.Text = ob.dr[10].ToString();

                }
                ob1.dr = ob1.ret_dr("select sum(amount) from deposit where accountno=" + textBox11.Text.ToString() + " and status=0 and branchname='" + Program.mbranch + "'");
                if (ob1.dr.Read())
                {
                    textBox13.Text = ob1.dr[0].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }

        }
        public void insertAmount()
        {
            int status = 0;
            string query = "insert into deposit values(" + textBox16.Text + "," + textBox11.Text + ",'" + textBox12.Text + "','" + textBox3.Text + "','" + textBox1.Text + "','" + textBox17.Text + "','" + textBox14.Text + "','" + textBox18.Text + "','" + textBox8.Text + "','" + status + "')";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Amount Deposit Successfully....");
               
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                insertAmount();
                textBox15.Text = (Convert.ToDouble(textBox13.Text) + Convert.ToDouble(textBox14.Text)).ToString();
               // this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }

        }

        private void textBox17_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox13_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') || (e.KeyChar == '.'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') || (e.KeyChar == '.'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
