using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace DigitalImageSharing
{
    public partial class AdminAddServiceProvider : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public AdminAddServiceProvider()
        {
            InitializeComponent();
        }
        public string getservice()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(spcode),7000)+1 from spdetails");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        public void insertservice()
        {
            int status = 0;
            string query = "insert into spdetails values(" + textBox7.Text + ",'" + textBox8.Text + "','" + comboBox2.SelectedItem.ToString() + "','" + textBox9.Text + "','" + textBox10.Text + "','" + textBox6.Text + "','" + textBox4.Text + "','" + textBox3.Text + "','" + textBox2.Text + "','" + textBox1.Text + "','" + textBox11.Text + "','" + status + "')";
            ob.exec1(query);

        }
        public void insertlogin()
        {
            int status = 4;
            string query = "insert into Login values('" + textBox1.Text + "','" + textBox11.Text + "'," + status + ")";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Service Provider Added Successfully....");
                this.Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox8.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter name");
                }
               
                else if (comboBox2.SelectedIndex == -1)
                {
                    MessageBox.Show("Please Select Gender Type");
                }
                else if (textBox9.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Phone Number");
                }
                else if (textBox9.Text.Length != 10)
                {
                    MessageBox.Show("Please Enter 10 digit Mobile Number");
                }
                else if (textBox10.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Email ID");
                }
                else if (textBox6.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                
                else if (textBox1.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Username");
                }
                else if (textBox11.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else if (textBox4.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Code");
                }
                else if (textBox11.Text == String.Empty)
                {
                    MessageBox.Show("Please password ");
                }

                else
                {
                    string pattern = @"^[a-z][a-z|0-9|]*([_][a-z|0-9]+)*([.][a-z|" +
                                       @"0-9]+([_][a-z|0-9]+)*)?@[a-z][a-z|0-9|]*\.([a-z]" +
                                       @"[a-z|0-9]*(\.[a-z][a-z|0-9]*)?)$";
                    System.Text.RegularExpressions.Match match = Regex.Match(textBox10.Text.Trim(), pattern, RegexOptions.IgnoreCase);
                    if (textBox1.Text.Length >= 6)
                    {
                        if (textBox11.Text.Length >= 6)
                        {
                            if (match.Success)
                            {
                                ob.dr = ob.ret_dr("select username from spdetails where username='" + textBox1.Text + "'");
                                if (!ob.dr.Read())
                                {
                                    insertservice();
                                    insertlogin();
                                }
                                else
                                {
                                    MessageBox.Show("UserName Not Available");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid Email ID");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Password minimum of 6 character");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Username minimum of 6 character");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Input Is not In correct format");
            }
        }

        private void AdminAddServiceProvider_Load(object sender, EventArgs e)
        {
            textBox7.Text = getservice();
        }
    }
}
