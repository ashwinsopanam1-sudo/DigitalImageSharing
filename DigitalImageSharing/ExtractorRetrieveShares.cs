using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Imaging;

namespace DigitalImageSharing
{
    public partial class ExtractorRetrieveShares : Form
    {
        public static string[] key;
        public static string key1 = "";
        public static string key12 = "";
        public static int c = 0;
        public ExtractorRetrieveShares(string org1,string sorg)
        {
            InitializeComponent();
            pic_srcimage.ImageLocation = org1;
         //   pictureBox1.ImageLocation = org2;

            

            string text = System.IO.File.ReadAllText(Application.StartupPath + "\\debug.txt");
            text = text.Replace("\r\n", "").Replace("\r", "").Replace("\n", "");
            key = text.Split('$');

            if (sorg == "picture1.jpg")
            {
                key1 = key[1];
            }
            else
            {
                key1 = key[3];
            }
            //if (sorg2 == "picture2.jpg")
            //{
            //    key12 = key[3];
            //}
            //else
            //{
            //    key12 = key[1];
            //}
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txt_Key.Text == key1)
            {
                string str = imagetobase64(pic_srcimage.Image, ImageFormat.Png,"1");
                txt_hidden.Text = str;
            }
            else
            {
                MessageBox.Show("Invalid key");
                txt_Key.Text = "";
            }
        }
        public string imagetobase64(Image simage, System.Drawing.Imaging.ImageFormat format,string no)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                simage.Save(ms, ImageFormat.Png);
                byte[] imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
            if (no == "1")
            {
                c = c + 1;
               
            }
            else if(no == "2")
            {
                c = c + 1;
               
            }
        }
        public Image Base64ToImage(string base64String)
        {
            // Convert Base64 String to byte[]
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

            // Convert byte[] to Image
            ms.Write(imageBytes, 0, imageBytes.Length);
            Image image = Image.FromStream(ms, true);
            return image;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (txtkey2.Text == key12)
            //{
            //    string str = imagetobase64(pictureBox1.Image, ImageFormat.Png,"2");
            //    txthidden2.Text = str;
            //}
            //else
            //{
            //    MessageBox.Show("Invalid key");
            //    txtkey2.Text = "";
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txt_hidden.Text != "")
            {
                Bitmap share1 = (Bitmap)Image.FromFile(Application.StartupPath + "\\k.png");
                pic_watermark.Image = (Image)share1;

                //Bitmap share2 = (Bitmap)Image.FromFile(Application.StartupPath + "\\Shares\\Share2.png");
                //pic_watermark1.Image = (Image)share2;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ExtractFile obj = new ExtractFile(pic_watermark.Image);
            ActiveForm.Hide();
            obj.Show();
            //ExtractorSecretImage obj = new ExtractorSecretImage();
            //ActiveForm.Hide();
            //obj.Show();
        }
    }
}
