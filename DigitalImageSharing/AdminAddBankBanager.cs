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
    public partial class AdminAddBankBanager : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public AdminAddBankBanager()
        {
            InitializeComponent();
        }
        public string getmanager()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(empcode),2000)+1 from Manager");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ob.dr = ob.ret_dr("select * from Branch where branchid=" + comboBox1.SelectedItem.ToString() + "");
            if (ob.dr.Read())
            {
                textBox4.Text = ob.dr[1].ToString();
                textBox3.Text = ob.dr[2].ToString();
                textBox2.Text = ob.dr[3].ToString();
            }
        }
        public void insertbankmanger()
        {
            int status = 0;
            string query = "insert into Manager values(" + textBox7.Text + ",'" + textBox8.Text + "','" + comboBox2.SelectedItem.ToString() + "','" + textBox9.Text + "','" + textBox10.Text + "','" + textBox6.Text + "','" + comboBox1.SelectedItem.ToString() + "','" + textBox3.Text + "','" + textBox1.Text + "','" + textBox5.Text + "','" + status + "')";
            ob.exec1(query);
           
        }
        public void insertlogin()
        {
            int status = 0;
            string query = "insert into Login values('" + textBox1.Text + "','" + textBox5.Text + "'," + status + ")";
            if (ob.exec1(query) > 0)
            {
                MessageBox.Show("Branch Manager Added Successfully....");
                this.Close();
            }
        }
        public void insertsecurity()
        {
            int status = 0;
            string query = "insert into msecurity values(" + textBox7.Text + ",'" + textBox1.Text + "','" + textBox5.Text + "','" + textBox12.Text + "'," + status + ")";
            ob1.exec1(query);
            
        }
        private void AdminAddBankBanager_Load(object sender, EventArgs e)
        {
           // textBox13.Text = DateTime.Now.ToShortDateString();
            textBox7.Text = getmanager();
            ob.dr = ob.ret_dr("select * from Branch where status=0");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox8.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Username");
                }
                else if (textBox8.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Password");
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
                else if (comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please Select BranchID");
                }
                else if (textBox1.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else if (textBox11.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else if (textBox12.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else if (textBox5.Text == String.Empty)
                {
                    MessageBox.Show("Please Encrypt ");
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
                                ob.dr = ob.ret_dr("select username from manager where username='" + textBox1.Text + "'");
                                if (!ob.dr.Read())
                                {
                                    insertbankmanger();
                                    insertsecurity();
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar >= '0') && (e.KeyChar <= '9'))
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
            if ((e.KeyChar >= 'a' && e.KeyChar <= 'z') || (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || (e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        public static string EncodePasswordToBase64(string password)
        {
            try
            {
                byte[] encData_byte = new byte[password.Length];
                encData_byte = System.Text.Encoding.UTF8.GetBytes(password);
                string encodedData = Convert.ToBase64String(encData_byte);
                return encodedData;
            }
            catch (Exception ex)
            {
                throw new Exception("Error in base64Encode" + ex.Message);
            }
        } //th
        
        private void button3_Click(object sender, EventArgs e)
        {
            textBox5.Text= EncodePasswordToBase64(textBox11.Text);
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
