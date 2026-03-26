using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Drawing.Imaging;
using System.IO;

namespace DigitalImageSharing
{
    public partial class ManagerDailyTranscation : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        private Bitmap bmp = null;
        string picpath = "";
        private string extractedText = string.Empty;

        public ManagerDailyTranscation()
        {
            InitializeComponent();
        }
        public void filldatagrid()
        {
            string date1 = DateTime.Now.ToShortDateString();
            string str = "select slno,accountno,username,branchname,amount from deposit where date='" + date1 + "' and branchname='" + Program.mbranch + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        public void filldatagrid(string date1)
        {

            string str = "select slno,accountno,username,branchname,amount from deposit where date='" + date1 + "' and branchname='" + Program.mbranch + "'";
            ds = ob.ret_ds(str);
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
        }
        private void ManagerDailyTranscation_Load(object sender, EventArgs e)
        {
            filldatagrid();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            filldatagrid(textBox1.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"D:\dataset.xml";
                ds.Tables[0].WriteXml(path);
                richTextBox1.LoadFile(path, RichTextBoxStreamType.PlainText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xml conversion error");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            if (of.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(of.FileName);
                name.Text = of.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                bmp = (Bitmap)pictureBox1.Image;

                string text = richTextBox1.Text;

                bmp = SteganographyHelper.embedText(text, bmp);



                MessageBox.Show("Your text was hidden in the image successfully!", "Done");

                notesLabel.Text = "Notes: don't forget to save your new image.";
                notesLabel.ForeColor = Color.OrangeRed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pictureBox1.Image.Save(Application.StartupPath + "\\embed.png", System.Drawing.Imaging.ImageFormat.Png);
            SenderAddOrginalImage obj = new SenderAddOrginalImage(Application.StartupPath + "\\embed.png");
            ActiveForm.Hide();
            obj.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9')|| (e.KeyChar == '/') || (e.KeyChar == '-'))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}