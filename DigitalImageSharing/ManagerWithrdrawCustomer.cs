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
    public partial class ManagerWithrdrawCustomer : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public ManagerWithrdrawCustomer()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ob.dr = ob.ret_dr("select * from AccountDetails where accountno=" + textBox4.Text.ToString() + " and branchname='" + Program.mbranch + "'");
                if (ob.dr.Read())
                {
                    name.Text = ob.dr[1].ToString();
                    textBox1.Text = ob.dr[3].ToString();
                    textBox2.Text = ob.dr[4].ToString();
                    textBox3.Text = ob.dr[5].ToString();
                    textBox10.Text = ob.dr[13].ToString();
                    textBox12.Text = ob.dr[7].ToString();
                    textBox13.Text = ob.dr[8].ToString();
                    textBox6.Text = ob.dr[10].ToString();

                    pictureBox1.Image = Image.FromFile(Application.StartupPath + "\\Account\\" + textBox4.Text.ToString() + "\\photo.jpg");
                    pictureBox2.Image = Image.FromFile(Application.StartupPath + "\\Account\\" + textBox4.Text.ToString() + "\\signature.jpg");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }
        public string getreceiptno()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(withdrawid),600)+1 from withdrawal");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        public string getreceiptno1()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(slno),100)+1 from deposit");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        private void ManagerWithrdrawCustomer_Load(object sender, EventArgs e)
        {
            textBox11.Text = DateTime.Now.ToShortDateString();
            textBox5.Text = getreceiptno();
        }
        public void insertwithdrawal()
        {
            int status = 0;

            string query = "insert into withdrawal values(" + textBox5.Text + ",'" + textBox4.Text + "','" + textBox13.Text + "','" + textBox11.Text + "','" + textBox8.Text + "','" + textBox7.Text + "','" + status + "')";
            ob.exec1(query);

        }
        public void insertDepositwithdrawal(string receipt, double amount)
        {
            int status = 0;

            string query = "insert into deposit values(" + receipt + "," + textBox4.Text + ",'" + name.Text + "','" + textBox13.Text + "','" + textBox11.Text + "','" + textBox7.Text + "'," + amount+ ",'" + textBox1.Text + "','" + textBox2.Text + "','" + status + "')";
            ob1.exec1(query);

        }
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                insertwithdrawal();
                string receiptno = getreceiptno1();
                double amount = Convert.ToDouble(textBox8.Text);
                amount = -amount;
                insertDepositwithdrawal(receiptno, amount);
                MessageBox.Show("successfully withdrawn");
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

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
