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
    public partial class ManagerAddXML : Form
    {
        BaseConnection ob = new BaseConnection();
        DataSet ds = new DataSet();
        private Bitmap bmp = null;
        string pp = "";
        string picpath = "";
        private string extractedText = string.Empty;
        public ManagerAddXML()
        {
            InitializeComponent();
        }
        public ManagerAddXML(string aa)
        {
            InitializeComponent();
            pp = aa;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string path = pp;
                richTextBox1.LoadFile(path, RichTextBoxStreamType.PlainText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xml conversion error");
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

                //notesLabel.Text = "Notes: don't forget to save your new image.";
                //notesLabel.ForeColor = Color.OrangeRed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occurs");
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
    }
}
