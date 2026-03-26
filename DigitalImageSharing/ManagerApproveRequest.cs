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
    public partial class ManagerApproveRequest : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public ManagerApproveRequest()
        {
            InitializeComponent();
        }

        private void ManagerApproveRequest_Load(object sender, EventArgs e)
        {
           // Program.muname = "prakash";

            ob.dr = ob.ret_dr("select reqid from sprequest where status=0 and muname='" + Program.muname + "'");
            while (ob.dr.Read())
            {
                comboBox2.Items.Add(ob.dr[0].ToString());
            }


        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ob.dr = ob.ret_dr("select * from sprequest where reqid='" + comboBox2.SelectedItem.ToString() + "'");
            if(ob.dr.Read())
            {
                textBox6.Text = ob.dr[1].ToString();
                textBox1.Text = ob.dr[2].ToString();
                textBox3.Text = ob.dr[3].ToString();
                textBox4.Text = ob.dr[4].ToString();
                textBox5.Text = ob.dr[5].ToString();


            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ob.exec("update sprequest set status=1 where reqid=" + comboBox2.SelectedItem.ToString() + "");
            FileCreation obj = new FileCreation();
            obj.Show();

           
        }
    }
}
