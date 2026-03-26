using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace DigitalImageSharing
{
    public partial class SenderAddOrginalImage : Form
    {
        ImageHandler imageHandler = new ImageHandler();
        public static string imgpath;
        public SenderAddOrginalImage()
        {
            InitializeComponent();
        }
        public SenderAddOrginalImage(string path)
        {
            InitializeComponent();
            imgpath = path;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //OpenFileDialog openFileDialog1 = new OpenFileDialog();
            //DialogResult result = openFileDialog1.ShowDialog();
            //if (result == DialogResult.OK) // Test result.
            //{
            //    textBoxInput.Text = openFileDialog1.FileName.ToString();
            //    pictureBox1.ImageLocation = textBoxInput.Text;
            //}
            pictureBox1.ImageLocation = imgpath;
            Program.orgfilepath = imgpath;
            imageHandler.CurrentBitmap = (Bitmap)Bitmap.FromFile(Program.orgfilepath);
            imageHandler.BitmapPath = Program.orgfilepath;
            imageinfo(imageHandler);
            long[] myValues = GetHistogram((Bitmap)Bitmap.FromFile(Program.orgfilepath));
            histogramaDesenat1.DrawHistogram(myValues);
        }

        //..................................image details................................................................

        public void imageinfo(ImageHandler h)
        {
            FileInfo fileInfo = new FileInfo(h.BitmapPath);
            lblImageName.Text = fileInfo.Name.Replace(fileInfo.Extension, "");
            lblImageExtension.Text = fileInfo.Extension;
            string loc = fileInfo.DirectoryName;
            if (loc.Length > 50)
                loc = loc.Substring(0, 15) + "..." + loc.Substring(loc.LastIndexOf("\\"));
            lblImageLocation.Text = loc;
            lblImageDimension.Text = imageHandler.CurrentBitmap.Width + " x " + imageHandler.CurrentBitmap.Height;
            lblImageSize.Text = (fileInfo.Length / 1024.0).ToString("0.0") + " KB";
            lblImageCreatedOn.Text = fileInfo.CreationTime.ToString("dddd MMMM dd, yyyy");

        }

        public long[] GetHistogram(System.Drawing.Bitmap picture)
        {
            long[] myHistogram = new long[256];

            for (int i = 0; i < picture.Size.Width; i++)
                for (int j = 0; j < picture.Size.Height; j++)
                {
                    System.Drawing.Color c = picture.GetPixel(i, j);

                    long Temp = 0;
                    Temp += c.R;
                    Temp += c.G;
                    Temp += c.B;

                    Temp = (int)Temp / 3;
                    myHistogram[Temp]++;
                }

            return myHistogram;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Image.Save(Application.StartupPath + "\\k.png", System.Drawing.Imaging.ImageFormat.Png);
            //SenderImageDCT obj = new SenderImageDCT();
            //ActiveForm.Hide();
            //obj.Show();
            SenderNaturalImageSelection obj = new SenderNaturalImageSelection();
            ActiveForm.Hide();
            obj.Show();
        }

        private void SenderAddOrginalImage_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        
    }
}
