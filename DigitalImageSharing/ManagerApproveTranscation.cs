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
    public partial class ManagerApproveTranscation : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        public ManagerApproveTranscation()
        {
            InitializeComponent();
        }
        public void fillcombo()
        {
            ob.dr = ob.ret_dr("select * from Transfer where status=0 and senderaccno in (select accountno from AccountDetails where branchname='" + Program.mbranch + "')");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[0].ToString());
            }
        }

        private void ManagerApproveTranscation_Load(object sender, EventArgs e)
        {
            fillcombo();

        }
        public void filldata()
        {
            ob.dr = ob.ret_dr("select * from Transfer where transferid=" + comboBox1.SelectedItem.ToString() + " and status=0 ");
            if (ob.dr.Read())
            {
                textBox11.Text = ob.dr[1].ToString();
                textBox7.Text = ob.dr[4].ToString();
                textBox6.Text = ob.dr[3].ToString();
                textBox5.Text = ob.dr[2].ToString();
                textBox13.Text = ob.dr[5].ToString();
                textBox12.Text = ob.dr[9].ToString();
                textBox1.Text = ob.dr[6].ToString();
                textBox2.Text = ob.dr[12].ToString();
                textBox3.Text = ob.dr[7].ToString();
                textBox4.Text = ob.dr[8].ToString();
                textBox10.Text = ob.dr[10].ToString();

            }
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
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filldata();
        }
        public void insertReceiverAmount(string recno)
        {
            int status = 0;
          
            string query = "insert into deposit values(" + recno + "," + textBox1.Text + ",'" + textBox4.Text + "','" + textBox3.Text + "','" + textBox12.Text + "'," + status + ",'" + textBox10.Text + "','" + textBox5.Text + "','" + textBox13.Text + "','" + status + "')";
            ob.exec1(query);
            
        }
        public void insertSenderAmount(string recno, double amount)
        {
            int status = 0;

            string query = "insert into deposit values(" + recno + "," + textBox11.Text + ",'" + textBox5.Text + "','" + textBox7.Text + "','" + textBox12.Text + "'," + status + ",'" + amount + "','" + textBox4.Text + "','" + textBox13.Text + "','" + status + "')";
            ob.exec1(query);

        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string receiptno, receiptno2;
                receiptno = getreceiptno();
                insertReceiverAmount(receiptno);
                receiptno2 = getreceiptno();
                double amount = Convert.ToDouble(textBox10.Text);
                amount = -amount;
                insertSenderAmount(receiptno2, amount);
                ob.exec("update Transfer set status=1 where transferid=" + comboBox1.SelectedItem.ToString() + "");
                MessageBox.Show("Approved transaction");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
