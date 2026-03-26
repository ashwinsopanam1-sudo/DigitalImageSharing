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
    public partial class ManagerReg : Form
    {
        BaseConnection ob = new BaseConnection();
        BaseConnection ob1 = new BaseConnection();
        public static string key = "";
        public ManagerReg()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ob.dr = ob.ret_dr("select * from msecurity where empcode= "+textBox1.Text + " and status=0");
            if (ob.dr.Read())
            {
                textBox2.Text = ob.dr[1].ToString();
                textBox11.Text = ob.dr[2].ToString();
                key = ob.dr[3].ToString();

            }
            else
            {
                MessageBox.Show("invalid entry");
            }
        }
        public string DecodeFrom64(string encodedData)
        {
            System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
            System.Text.Decoder utf8Decode = encoder.GetDecoder();
            byte[] todecode_byte = Convert.FromBase64String(encodedData);
            int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
            char[] decoded_char = new char[charCount];
            utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
            string result = new String(decoded_char);
            return result;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (key == textBox12.Text.ToString())
            {
                textBox5.Text = DecodeFrom64(textBox11.Text);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                ob.exec("update Login set status=2, password='"+textBox5.Text+"' where username='" + textBox2.Text + "'");
                ob1.exec("update msecurity set status=1 where username='" + textBox2.Text + "'");
                MessageBox.Show("Password Updated Successfully");
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
