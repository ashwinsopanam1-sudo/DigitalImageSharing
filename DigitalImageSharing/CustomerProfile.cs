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
    public partial class CustomerProfile : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public CustomerProfile()
        {
            InitializeComponent();
        }

        private void CustomerProfile_Load(object sender, EventArgs e)
        {
            textBox11.Text = DateTime.Now.ToShortDateString();
            string uname = Program.uname;
            ob.dr = ob.ret_dr("select * from AccountDetails where username='" + uname + "'");
            if (ob.dr.Read())
            {
                textBox4.Text = ob.dr[0].ToString();
                name.Text = ob.dr[1].ToString();
                textBox1.Text = ob.dr[3].ToString();
                textBox2.Text = ob.dr[4].ToString();
                textBox3.Text = ob.dr[5].ToString();
                textBox13.Text = ob.dr[8].ToString();
                textBox5.Text = ob.dr[9].ToString();
                textBox6.Text = ob.dr[10].ToString();
                textBox7.Text = ob.dr[6].ToString();
                textBox8.Text = ob.dr[11].ToString();
                textBox9.Text = ob.dr[12].ToString();
                textBox10.Text = ob.dr[13].ToString();
                textBox12.Text = ob.dr[7].ToString();
                textBox11.Text = ob.dr[14].ToString();
                pictureBox1.Image = Image.FromFile(Application.StartupPath + "\\Account\\" + textBox4.Text.ToString() + "\\photo.jpg");
                pictureBox2.Image = Image.FromFile(Application.StartupPath + "\\Account\\" + textBox4.Text.ToString() + "\\signature.jpg");

            }
        }
    }
}
