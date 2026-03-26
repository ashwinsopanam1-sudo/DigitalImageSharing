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
    public partial class AdminAddBranch : Form
    {
        BaseConnection ob = new BaseConnection();
        public AdminAddBranch()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Bank Name");
                }
                if (textBox2.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Branch Name");
                }
                if (textBox3.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter ISFC Code");
                }
                if (textBox4.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Place");
                }
                if (name.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Branch Code");
                }
                if (textBox5.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else
                {
                      ob.dr = ob.ret_dr("select branchname from branch where bankname='"+textBox1.Text+"' and branchname='"+textBox2.Text+"'");
                      if (!ob.dr.Read())
                      {
                          insertbranch();
                      }
                      else
                      {

                          MessageBox.Show("Branch Exist Please check it");
                      }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }

        }
        public string getbranchid()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(branchid),10000)+1 from Branch");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        public void insertbranch()
        {
            int status = 0;
            string query = "insert into Branch values('" + name.Text + "','" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + status + "')";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Branch Added Successfully....");
                this.Close();
            }
        }
        private void AdminAddBranch_Load(object sender, EventArgs e)
        {
            try
            {
                name.Text = getbranchid();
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

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar == ' '))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar == ' '))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {

            if ((e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
           
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'A' && e.KeyChar <= 'Z'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
           
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar) == false)
            {
                if (e.KeyChar.Equals(' '))
                    e.Handled = false;
                else
                    if (e.KeyChar.Equals(Convert.ToChar(Keys.Back)))
                        e.Handled = false;
                    else
                        e.Handled = true;
            }
        }
    }
}
