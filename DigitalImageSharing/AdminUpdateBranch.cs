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
    public partial class AdminUpdateBranch : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public AdminUpdateBranch()
        {
            InitializeComponent();
        }
        public void fillcombo()
        {
            ob.dr = ob.ret_dr("select * from Branch where status=0");
            while(ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }
        public void filldata()
        {
            ob.dr = ob.ret_dr("select * from Branch where branchid="+comboBox1.SelectedItem.ToString()+" and status=0");
            if (ob.dr.Read())
            {
                textBox1.Text = ob.dr[1].ToString();
                textBox2.Text = ob.dr[2].ToString();
                textBox3.Text = ob.dr[3].ToString();
                textBox4.Text = ob.dr[4].ToString();
                textBox5.Text = ob.dr[5].ToString();
                
            }
        }
        private void AdminUpdateBranch_Load(object sender, EventArgs e)
        {
            fillcombo();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filldata();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please Select Branch ID");
                }
                else if (textBox1.Text == String.Empty)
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
               
                if (textBox5.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else
                {
                    ob.dr = ob.ret_dr("select branchname from branch where bankname='" + textBox1.Text + "' and branchname='" + textBox2.Text + "'");
                    if (!ob.dr.Read())
                    {
                        ob.exec("update Branch set bankname='" + textBox1.Text + "',branchname='" + textBox2.Text + "', ifsc='" + textBox3.Text + "', place='" + textBox4.Text + "', address='" + textBox5.Text + "' where branchid=" + comboBox1.SelectedItem.ToString() + "");
                        MessageBox.Show("successfully Updated");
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
