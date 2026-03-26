using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;

namespace DigitalImageSharing
{
    public partial class Registration : Form
    {

        private Size IMAGE_SIZE = new Size(437, 106);
        private const int GENERATE_IMAGE_COUNT = 2;
        private Bitmap[] m_EncryptedImages;
        public static string filename = "";
        BaseConnection con = new BaseConnection();
        public static string photopath, signpath;
        BaseConnection ob = new BaseConnection();
        public Registration()
        {
            InitializeComponent();
            rad();
        }

        public void rad()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[6];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);
            randm.Text = finalString.ToString();
        }
        public void insertdb()
        {
            
            int status = 0;
            string query = "insert into AccountDetails values(" + textBox4.Text + ",'" + name.Text + "','" + pwd.Text + "','" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox7.Text + "','" + textBox12.Text + "','" + comboBox1.SelectedItem.ToString() + "','" + textBox5.Text + "','" + comboBox2.SelectedItem.ToString() + "','" + textBox8.Text + "','" + textBox9.Text + "','" + textBox10.Text + "','" + textBox11.Text + "','" + photopath + "','" + signpath + "','" + filename + "','" + randm.Text + "','" + status + "')";
            con.exec1(query);
          
        }
        public void insertlogin()
        {
            int status = 0;
            string query = "insert into Login values('" + name.Text + "','" + pwd.Text + "'," + status + ")";
            if (con.exec1(query) > 0)
            {
                MessageBox.Show("Registration successfull....");
                this.Close();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (name.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Username");
                }
                //else if (name.Text.Length != 6)
                //{
                //    MessageBox.Show("Please Enter Username minmum 6 character");
                //}
                else if (pwd.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Password");
                }
                //else if (name.Text.Length != 6)
                //{
                //    MessageBox.Show("Please Enter Password minmum 6 character");
                //}
               
                else if (textBox1.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Name");
                }
                else if (textBox2.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Mobile Number");
                }
                else if (textBox2.Text.Length != 10)
                {
                    MessageBox.Show("Please Enter 10 digit Mobile Number");
                }

                else if (textBox3.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Email ID");
                }
                else if (textBox7.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Address");
                }
                else if (textBox12.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Pan Number");
                }
                else if (textBox12.Text.Length != 10)
                {
                    MessageBox.Show("Please Enter 10 character Pan Number");
                }
                else if (comboBox1.SelectedIndex == -1)
                {

                    MessageBox.Show("Please Select Branch");
                }
                else if (comboBox2.SelectedIndex == -1)
                {
                    MessageBox.Show("Please Select Account Type");
                }
                else if (textBox8.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Nominee Name");
                }
                else if (textBox9.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Nominee Relationship");
                }
                else if (textBox10.Text == String.Empty)
                {
                    MessageBox.Show("Please Enter Aadhar");
                }
                else if (textBox10.Text.Length != 12)
                {
                    MessageBox.Show("Please Enter 12 digit Aadhar Number");
                }
                else if (pictureBox1.Image == null)
                {
                    MessageBox.Show("Please browse Photo");
                }
                else if (pictureBox2.Image == null)
                {
                    MessageBox.Show("Please browse Signature");
                }
                else
                {
                    if (textBox2.Text.Length == 10)
                    {
                        if (name.Text.Length >= 6)
                        {
                            if (pwd.Text.Length >= 6)
                            {
                                string pattern = @"^[a-z][a-z|0-9|]*([_][a-z|0-9]+)*([.][a-z|" +
                                                  @"0-9]+([_][a-z|0-9]+)*)?@[a-z][a-z|0-9|]*\.([a-z]" +
                                                  @"[a-z|0-9]*(\.[a-z][a-z|0-9]*)?)$";
                                System.Text.RegularExpressions.Match match = Regex.Match(textBox3.Text.Trim(), pattern, RegexOptions.IgnoreCase);

                                if (match.Success)
                                {
                                    ob.dr = ob.ret_dr("select username from AccountDetails where username='" + name.Text + "'");
                                    if (!ob.dr.Read())
                                    {

                                        string paths = Application.StartupPath + "\\Account\\";

                                        paths += textBox4.Text;
                                        System.IO.Directory.CreateDirectory(paths);
                                        pictureBox1.Image.Save(paths + "\\photo.jpg");
                                        pictureBox2.Image.Save(paths + "\\signature.jpg");
                                        if (name.Text != "" && pwd.Text != "")
                                        {
                                            if (m_EncryptedImages != null)
                                            {
                                                for (int i = m_EncryptedImages.Length - 1; i > 0; i--)
                                                {
                                                    m_EncryptedImages[i].Dispose();
                                                }
                                                Array.Clear(m_EncryptedImages, 0, m_EncryptedImages.Length);
                                            }

                                            m_EncryptedImages = GenerateImage(randm.Text);

                                            panelCanvas.Invalidate();
                                        }
                                        insertdb();
                                        insertlogin();
                                    }


                                    else
                                    {
                                        MessageBox.Show("UserName Not Available");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Invalid EmailID");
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
                    else
                    {
                        MessageBox.Show("Please Enter Correct Phone number");
                    }
                }


                       
            }


            catch (Exception ex)
            {
                MessageBox.Show("exception occurs");
            }
        }
        private Bitmap[] GenerateImage(string inputText)
        {
            Bitmap finalImage = new Bitmap(IMAGE_SIZE.Width, IMAGE_SIZE.Height);
            Bitmap tempImage = new Bitmap(IMAGE_SIZE.Width / 2, IMAGE_SIZE.Height);
            Bitmap[] image = new Bitmap[GENERATE_IMAGE_COUNT];

            Random rand = new Random();
            SolidBrush brush = new SolidBrush(Color.Black);
            Point mid = new Point(IMAGE_SIZE.Width / 2, IMAGE_SIZE.Height / 2);

            Graphics g = Graphics.FromImage(finalImage);
            Graphics gtemp = Graphics.FromImage(tempImage);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            Font font = new Font("Times New Roman", 48);
            Color fontColor;

            g.DrawString(inputText, font, brush, mid, sf);
            gtemp.DrawImage(finalImage, 0, 0, tempImage.Width, tempImage.Height);


            for (int i = 0; i < image.Length; i++)
            {
                image[i] = new Bitmap(IMAGE_SIZE.Width, IMAGE_SIZE.Height);
            }


            int index = -1;
            int width = tempImage.Width;
            int height = tempImage.Height;
            for (int x = 0; x < width; x += 1)
            {
                for (int y = 0; y < height; y += 1)
                {
                    fontColor = tempImage.GetPixel(x, y);
                    index = rand.Next(image.Length);
                    if (fontColor.Name == Color.Empty.Name)
                    {
                        for (int i = 0; i < image.Length; i++)
                        {
                            if (index == 0)
                            {
                                image[i].SetPixel(x * 2, y, Color.Black);
                                image[i].SetPixel(x * 2 + 1, y, Color.Empty);
                            }
                            else
                            {
                                image[i].SetPixel(x * 2, y, Color.Empty);
                                image[i].SetPixel(x * 2 + 1, y, Color.Black);
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < image.Length; i++)
                        {
                            if ((index + i) % image.Length == 0)
                            {
                                image[i].SetPixel(x * 2, y, Color.Black);
                                image[i].SetPixel(x * 2 + 1, y, Color.Empty);
                            }
                            else
                            {
                                image[i].SetPixel(x * 2, y, Color.Empty);
                                image[i].SetPixel(x * 2 + 1, y, Color.Black);
                            }
                        }
                    }
                }
            }
            if (Directory.Exists(Application.StartupPath + "\\RegisterShares"))
            {
                int fileCount = Directory.GetFiles(Application.StartupPath + "\\RegisterShares").Length;
                fileCount++;
                image[0].Save(Application.StartupPath + "\\RegisterShares\\" + fileCount.ToString() + ".png");
                filename = fileCount.ToString() + ".png";
             
            }
          SaveFileDialog save = new SaveFileDialog();
          if (save.ShowDialog() == DialogResult.OK)
          {
              image[1].Save(save.FileName, System.Drawing.Imaging.ImageFormat.Png);
          }
            brush.Dispose();
            tempImage.Dispose();
            finalImage.Dispose();

            return image;
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (m_EncryptedImages != null)
            {
                Graphics g = e.Graphics;
                Rectangle rect = new Rectangle(0, 0, 0, 0);
                for (int i = 0; i < m_EncryptedImages.Length; i++)
                {
                    rect.Size = m_EncryptedImages[i].Size;
                    g.DrawImage(m_EncryptedImages[i], rect);
                    rect.Y += m_EncryptedImages[i].Height + 5;
                }

                g.DrawLine(new Pen(new SolidBrush(Color.Black), 1), rect.Location, new Point(rect.Width, rect.Y));
                rect.Y += 5;

                //for (int i = 0; i < m_EncryptedImages.Length; i++)
                //{
                //    rect.Size = m_EncryptedImages[i].Size;
                //    g.DrawImage(m_EncryptedImages[i], rect);
                //}
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public string getaccount()
        {
            int c = 0;
            ob.dr = ob.ret_dr("select isnull(max(accountno),300000000)+1 from Accountdetails");
            if (ob.dr.Read())
            {
                c = Convert.ToInt32(ob.dr[0].ToString());
            }
            return c.ToString();
        }
        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            if (of.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(of.FileName);
                photopath = of.FileName;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            if (of.ShowDialog() == DialogResult.OK)
            {
                pictureBox2.Image = Image.FromFile(of.FileName);
                signpath = of.FileName;
            }
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            //pictureBox1.Image = Image.FromFile(Application.StartupPath + "//default.jpg");
            //pictureBox2.Image = Image.FromFile(Application.StartupPath + "//default.jpg");
            textBox4.Text = getaccount();
            textBox11.Text = DateTime.Now.ToShortDateString();
            ob.dr = ob.ret_dr("select * from Branch where status=0");
            while (ob.dr.Read())
            {
                comboBox1.Items.Add(ob.dr[2].ToString());
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
             ob.dr = ob.ret_dr("select * from Branch where branchname='" +comboBox1.SelectedItem.ToString() + "'");
             if (ob.dr.Read())
             {
                 textBox6.Text = ob.dr[1].ToString();
                 textBox5.Text = ob.dr[3].ToString();
             }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void name_KeyPress(object sender, KeyPressEventArgs e)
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

        private void pwd_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {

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

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9')|| (e.KeyChar >= ' '))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1_Click(this, new EventArgs());
            }
        }
    }
}
