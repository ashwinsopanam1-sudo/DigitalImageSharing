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
    public partial class Captcha : Form
    {
        BaseConnection con = new BaseConnection();
        Bitmap share1;
        Bitmap share2;
        Bitmap result;
        public static string susername = "";
        public static string spwd = "";

        public Captcha(string sharepath,string username,string pwd,string adminfilepath)
        {
            InitializeComponent();
            susername = username;
            spwd = pwd;
            pictureBox1.ImageLocation = sharepath;
            share1 = (Bitmap)Image.FromFile(sharepath);
            pictureBox2.ImageLocation = Application.StartupPath + "\\RegisterShares\\" + adminfilepath;
            share2 = (Bitmap)Image.FromFile(Application.StartupPath + "\\RegisterShares\\" + adminfilepath);
            reconstruct();
        }

        public void reconstruct()
        {
          
              result = new Bitmap(share1.Width, share1.Height);
              for (int x = 0; x < result.Width - 1; x += 1)
              {
                  for (int y = 0; y < result.Height; y += 1)
                  {
                      Color c1 = share1.GetPixel(x, y);
                      Color c2 = share2.GetPixel(x, y);

                      if (c1.ToArgb() != Color.Empty.ToArgb() && c2.ToArgb() == Color.Empty.ToArgb())
                      {
                          result.SetPixel(x, y, c1);
                      }
                      else if (c1.ToArgb() == Color.Empty.ToArgb() && c2.ToArgb() != Color.Empty.ToArgb())
                      {
                          result.SetPixel(x, y, c2);
                      }
                      pictureBox3.Image = (Image)result;

                  }
              }
       
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "select * from AccountDetails where username='" + susername + "' and password='" + spwd + "'";
                SqlDataReader sd = con.ret_dr(query);
                if (sd.Read())
                {
                    string scode = sd[18].ToString();
                    if (scode.Equals(secret.Text))
                    {
                        MessageBox.Show("lOGIN SUCESS......");
                        CustomerHome obj = new CustomerHome();
                        obj.Show();
                    }
                    else
                    {
                        MessageBox.Show("Secret Code Not Valid......");
                    }
                   


                }
                else
                {
                    MessageBox.Show("Invalid Login");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            secret.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
