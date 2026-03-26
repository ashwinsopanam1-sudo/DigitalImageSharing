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
    public partial class ManagerApproveUser : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public ManagerApproveUser()
        {
            InitializeComponent();
        }

        private void ManagerApproveUser_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(Application.StartupPath + "//default.jpg");
            pictureBox2.Image = Image.FromFile(Application.StartupPath + "//default.jpg");
            string sss = "select * from AccountDetails where status=0 and branchname='" + Program.mbranch + "' ";
            ob.dr = ob.ret_dr(sss);
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ob.dr = ob.ret_dr("select * from AccountDetails where accountno=" + comboBox1.SelectedItem.ToString() + " and branchname='" + Program.mbranch + "'");
            if (ob.dr.Read())
            {
                name.Text = ob.dr[1].ToString();
                textBox1.Text = ob.dr[3].ToString();
                textBox2.Text = ob.dr[4].ToString();
                textBox3.Text = ob.dr[5].ToString();
                textBox7.Text = ob.dr[6].ToString();
                textBox13.Text = ob.dr[8].ToString();
                textBox5.Text = ob.dr[9].ToString();
                textBox6.Text = ob.dr[10].ToString();
                textBox8.Text = ob.dr[11].ToString();
                textBox9.Text = ob.dr[12].ToString();
                textBox10.Text = ob.dr[13].ToString();
                textBox12.Text = ob.dr[7].ToString();
                textBox11.Text = ob.dr[14].ToString();
                pictureBox1.Image = Image.FromFile(Application.StartupPath + "\\Account\\" + comboBox1.SelectedItem.ToString() + "\\photo.jpg");
                pictureBox2.Image=Image.FromFile(Application.StartupPath + "\\Account\\"+comboBox1.SelectedItem.ToString()+"\\signature.jpg");

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                ob.exec("update AccountDetails set status=1 where accountno=" + comboBox1.SelectedItem.ToString() + "");
                ob1.exec("update Login set status=1 where username='" + name.Text + "'");
                MessageBox.Show("User Approve Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
