using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DigitalImageSharing
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            button4.Enabled = false;
            sharepath.Enabled = false;
        }
        BaseConnection con = new BaseConnection();
        BaseConnection con1 = new BaseConnection();
        string filepath3;
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //Form1 mtpan = new Form1();
            //mtpan.Show();

            //this.Hide();
            Registration reg = new Registration();
            reg.Show();

        }

        private void Login_Load(object sender, EventArgs e)
        {
            label4.Text = "";
            
        }
     
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                string query = "select * from Login where Username='" + name.Text + "' and Password='" + pwd.Text + "'";
                SqlDataReader sd = con.ret_dr(query);
                if (sd.Read())
                {
                    if (sd[2].ToString() == "1".ToString())
                    {


                        Program.uname = name.Text;
                        string query1 = "select filename from AccountDetails where username='" + name.Text + "'";
                        SqlDataReader sd1 = con1.ret_dr(query1);
                        if (sd1.Read())
                        {
                            filepath3 = sd1[0].ToString();

                        }
                        Captcha obj = new Captcha(sharepath.Text, name.Text, pwd.Text, filepath3);
                        obj.Show();
                    }
                    else if (sd[2].ToString() == "2".ToString())
                    {
                        Program.muname = name.Text;
                        string query99 ="select branchname from manager where username='" + name.Text + "'";
                        SqlDataReader sd99 = con.ret_dr(query99);
                        if (sd99.Read())
                        {
                            Program.mbranch = sd99[0].ToString();
                        }
                        BankManagerHome ob = new BankManagerHome();
                        ob.Show();
                    }
                    else if (sd[2].ToString() == "3".ToString())
                    {
                        AdminHome ob = new AdminHome();
                        ob.Show();

                    }
                    else
                    {
                        MessageBox.Show("invalid user");
                    }

                }
                else
                {
                    MessageBox.Show("invalid user");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK) // Test result.
            {
                sharepath.Text = openFileDialog1.FileName;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Customer".ToString())
            {
                sharepath.Enabled = true;
                button4.Enabled = true;
            }
            else
            {
                sharepath.Enabled = false;
                button4.Enabled = false;
            }
        }
    }
}

