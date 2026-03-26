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
using System.Data.SqlClient;

namespace DigitalImageSharing
{
    public partial class SenderEmbeddingImage : Form
    {
        public string uid = "";
        string image_path, File_Path, savetoimage = "", loadedFilePath = "", DLoadImagePath, DSaveFilePath;
        Image img, DecryptedImage, AfterEncryption;
        int height, width;
        long file_Size, file_NameSize;
        Bitmap enc_bitmap, DecryptedBitmap;
        bool canpaint = false, EncriptionDone = false;
        PictureBox pic;
        byte[] filecontent;
        Rectangle previewImage = new Rectangle(20, 160, 490, 470);
        public int rec_width, rec_height;
        public int scale = 25; // Scaling percentage
        public int WindowSize = 256;  // Dimension of Image Selection Window
        double[,] DCTCoefficients; //DCT Coefficient matrix

        public string encryptedstring;
        public string decryptedstring;
        Bitmap bmp;

        public string encryptedstring1;
        public string decryptedstring1;
        Bitmap bmp1;

        BaseConnection con = new BaseConnection();
        public SenderEmbeddingImage()
        {
            InitializeComponent();
        }
        public void image1()
        {
            img =(Image)Program.Share1;
            height = img.Height;
            width = img.Width;
            enc_bitmap = new Bitmap(img);
        }

        private void SenderEmbeddingImage_Load(object sender, EventArgs e)
        {
            pic_srcimage.Image = Image.FromFile(Program.carrier1path);
           // pic_srcimage1.Image = Image.FromFile(Program.carrier2path);

            pic_watermark.Image = Image.FromFile(Application.StartupPath + "\\k.png");
           // pic_watermark1.Image = (Image)Program.Share2;

            
        }
        public void imgload(string filepath)
        {
            try
            {
                image_path = filepath;

                img = Image.FromFile(image_path);
                height = img.Height;
                width = img.Width;
                enc_bitmap = new Bitmap(img);
                FileInfo imginf = new FileInfo(image_path);
                float fs = (float)imginf.Length / 1024;
             
             
                double cansave = (8.0 * ((height * (width / 3) * 3) / 3 - 1)) / 1024;
              
          
                this.Invalidate();
               
            }
            catch (Exception ex)
            { }
        }
        public string imagetobase64(Image simage, System.Drawing.Imaging.ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                simage.Save(ms, ImageFormat.Jpeg);
                byte[] imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            //imgload(Program.carrier1path);
            //filecontent = File.ReadAllBytes(Application.StartupPath + "\\Shares\\Share1.png");
            //File_Path = Application.StartupPath + "\\Shares\\Share1.png";
            //EncryptLayer();
            bmp = (Bitmap)pic_srcimage.Image;
            bmp = Helper.embedText(encryptedstring, bmp);
            pic_targetimage.Image = bmp;

            //bmp1 = (Bitmap)pic_srcimage1.Image;
            //bmp1 = Helper.embedText(encryptedstring1, bmp1);
            //pic_targetimage1.Image = bmp1;


            // Compose a string that consists of three lines.
            string lines = "picture1$"+txt_Key.Text;

            // Write the string to a file.
            System.IO.StreamWriter file = new System.IO.StreamWriter(Application.StartupPath + "\\debug.txt");
            file.WriteLine(lines);

            file.Close();

        }

        private void EncryptLayer()
        {
            //toolStripStatusLabel1.Text = "Encrypting... Please wait";
            try
            {
                Application.DoEvents();
                long FSize = file_Size;
                Bitmap changedBitmap = EncryptLayer(8, enc_bitmap, 0, (height * (width / 3) * 3) / 3 - file_NameSize - 1, true);
                FSize -= (height * (width / 3) * 3) / 3 - file_NameSize - 1;
                if (FSize > 0)
                {
                    for (int i = 7; i >= 0 && FSize > 0; i--)
                    {
                        changedBitmap = EncryptLayer(i, changedBitmap, (((8 - i) * height * (width / 3) * 3) / 3 - file_NameSize - (8 - i)), (((9 - i) * height * (width / 3) * 3) / 3 - file_NameSize - (9 - i)), false);
                        FSize -= (height * (width / 3) * 3) / 3 - 1;
                    }
                }
                changedBitmap.Save(savetoimage);
                //toolStripStatusLabel1.Text = "Encrypted image has been successfully saved.";
                MessageBox.Show("Embbeded image has been successfully saved.");
             
            
                EncriptionDone = true;
                AfterEncryption = Image.FromFile(savetoimage);
                this.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private Bitmap EncryptLayer(int layer, Bitmap inputBitmap, long startPosition, long endPosition, bool writeFileName)
        {

            Bitmap outputBitmap = inputBitmap;
            layer--;
            int i = 0, j = 0;
            long FNSize = 0;
            bool[] t = new bool[8];
            bool[] rb = new bool[8];
            bool[] gb = new bool[8];
            bool[] bb = new bool[8];
            Color pixel = new Color();
            byte r, g, b;
            try
            {
                if (writeFileName)
                {
                    FNSize = file_NameSize;
                    string fileName = justFName(File_Path);

                    //write fileName:
                    for (i = 0; i < height && i * (height / 3) < file_NameSize; i++)
                        for (j = 0; j < (width / 3) * 3 && i * (height / 3) + (j / 3) < file_NameSize; j++)
                        {
                            byte2bool((byte)fileName[i * (height / 3) + j / 3], ref t);
                            pixel = inputBitmap.GetPixel(j, i);
                            r = pixel.R;
                            g = pixel.G;
                            b = pixel.B;
                            byte2bool(r, ref rb);
                            byte2bool(g, ref gb);
                            byte2bool(b, ref bb);
                            if (j % 3 == 0)
                            {
                                rb[7] = t[0];
                                gb[7] = t[1];
                                bb[7] = t[2];
                            }
                            else if (j % 3 == 1)
                            {
                                rb[7] = t[3];
                                gb[7] = t[4];
                                bb[7] = t[5];
                            }
                            else
                            {
                                rb[7] = t[6];
                                gb[7] = t[7];
                            }
                            Color result = Color.FromArgb((int)bool2byte(rb), (int)bool2byte(gb), (int)bool2byte(bb));
                            outputBitmap.SetPixel(j, i, result);
                        }
                    i--;
                }
                //write file (after file name):
                int tempj = j;

                for (; i < height && i * (height / 3) < endPosition - startPosition + FNSize && startPosition + i * (height / 3) < file_Size + FNSize; i++)
                    for (j = 0; j < (width / 3) * 3 && i * (height / 3) + (j / 3) < endPosition - startPosition + FNSize && startPosition + i * (height / 3) + (j / 3) < file_Size + FNSize; j++)
                    {
                        if (tempj != 0)
                        {
                            j = tempj;
                            tempj = 0;
                        }
                        byte2bool((byte)filecontent[startPosition + i * (height / 3) + j / 3 - FNSize], ref t);
                        pixel = inputBitmap.GetPixel(j, i);
                        r = pixel.R;
                        g = pixel.G;
                        b = pixel.B;
                        byte2bool(r, ref rb);
                        byte2bool(g, ref gb);
                        byte2bool(b, ref bb);
                        if (j % 3 == 0)
                        {
                            rb[layer] = t[0];
                            gb[layer] = t[1];
                            bb[layer] = t[2];
                        }
                        else if (j % 3 == 1)
                        {
                            rb[layer] = t[3];
                            gb[layer] = t[4];
                            bb[layer] = t[5];
                        }
                        else
                        {
                            rb[layer] = t[6];
                            gb[layer] = t[7];
                        }
                        Color result = Color.FromArgb((int)bool2byte(rb), (int)bool2byte(gb), (int)bool2byte(bb));
                        outputBitmap.SetPixel(j, i, result);

                    }
                long tempFS = file_Size, tempFNS = file_NameSize;
                r = (byte)(tempFS % 100);
                tempFS /= 100;
                g = (byte)(tempFS % 100);
                tempFS /= 100;
                b = (byte)(tempFS % 100);
                Color flenColor = Color.FromArgb(r, g, b);
                outputBitmap.SetPixel(width - 1, height - 1, flenColor);

                r = (byte)(tempFNS % 100);
                tempFNS /= 100;
                g = (byte)(tempFNS % 100);
                tempFNS /= 100;
                b = (byte)(tempFNS % 100);
                Color fnlenColor = Color.FromArgb(r, g, b);
                outputBitmap.SetPixel(width - 2, height - 1, fnlenColor);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return outputBitmap;
        }
        private string justFName(string path)
        {

            string output = "";
            int i;
            try
            {
                if (path.Length == 3)   // i.e: "C:\\"
                    return path.Substring(0, 1);
                for (i = path.Length - 1; i > 0; i--)
                    if (path[i] == '\\')
                        break;
                output = path.Substring(i + 1);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return output;

        }
        private void byte2bool(byte inp, ref bool[] outp)
        {
            try
            {
                if (inp >= 0 && inp <= 255)
                    for (short i = 7; i >= 0; i--)
                    {
                        if (inp % 2 == 1)
                            outp[i] = true;
                        else
                            outp[i] = false;
                        inp /= 2;
                    }
                else
                    throw new Exception("Input number is illegal.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private byte bool2byte(bool[] inp)
        {

            byte outp = 0;
            try
            {
                for (short i = 7; i >= 0; i--)
                {
                    if (inp[i])
                        outp += (byte)Math.Pow(2.0, (double)(7 - i));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return outp;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string str = imagetobase64(pic_watermark.Image, ImageFormat.Png);
            txt_hidden.Text = str;
            encryptedstring = Crypto.EncryptStringAES(str, txt_Key.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //string str = imagetobase64(pic_watermark1.Image, ImageFormat.Png);
            //txt_hidden1.Text = str;
            //encryptedstring1 = Crypto.EncryptStringAES(str, txt_Key.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // Program.muname = "qqq";
            string paths = Application.StartupPath + "\\Manager\\";

            paths += Program.muname;
            if (!Directory.Exists(paths))
            {
                System.IO.Directory.CreateDirectory(paths);
                paths = paths + "\\";
                string dpath = DateTime.Now.ToString("ddMMyyyy");
                paths = paths+dpath+"\\";
                if (!Directory.Exists(paths))
                {
                    System.IO.Directory.CreateDirectory(paths);
                    pic_targetimage.Image.Save(paths + "\\picture1.jpg");
                    //pic_targetimage1.Image.Save(paths + "\\picture2.jpg");
                    // string path = Application.StartupPath + "\\Image\\picture1.jpg";
                    //string uid11 = getid();
                    //string str2 = "insert into user_details values (" + uid11 + ",'" + Program.uname + "','" + txt_Key.Text + "','" + path + "',0)";
                    //con.exec(str2);
                    MessageBox.Show("Images saved.......");
                    this.Close();
                }
                else
                {
                    pic_targetimage.Image.Save(paths + "\\picture1.jpg");
                   // pic_targetimage1.Image.Save(paths + "\\picture2.jpg");
                    // string path = Application.StartupPath + "\\Image\\picture1.jpg";
                    //string uid11 = getid();
                    //string str2 = "insert into user_details values (" + uid11 + ",'" + Program.uname + "','" + txt_Key.Text + "','" + path + "',0)";
                    //con.exec(str2);
                    MessageBox.Show("Images saved.......");
                    this.Close();
                }
            }
            else
            {
                paths = paths + "\\";
                string dpath = DateTime.Now.ToString("ddMMyyyy");

                paths = paths + dpath + "\\";
                if (!Directory.Exists(paths))
                {
                    System.IO.Directory.CreateDirectory(paths);
                    pic_targetimage.Image.Save(paths + "\\picture1.jpg");
                   // pic_targetimage1.Image.Save(paths + "\\picture2.jpg");
                    // string path = Application.StartupPath + "\\Image\\picture1.jpg";
                    //string uid11 = getid();
                    //string str2 = "insert into user_details values (" + uid11 + ",'" + Program.uname + "','" + txt_Key.Text + "','" + path + "',0)";
                    //con.exec(str2);
                    MessageBox.Show("Images saved.......");
                    this.Close();
                }
                else
                {
                    pic_targetimage.Image.Save(paths + "\\picture1.jpg");
                    //pic_targetimage1.Image.Save(paths + "\\picture2.jpg");
                    // string path = Application.StartupPath + "\\Image\\picture1.jpg";
                    //string uid11 = getid();
                    //string str2 = "insert into user_details values (" + uid11 + ",'" + Program.uname + "','" + txt_Key.Text + "','" + path + "',0)";
                    //con.exec(str2);
                    MessageBox.Show("Images saved.......");
                    this.Close();
                }

            }
            
            
        }
        public string getid()
        {


            string query = "select isnull(max(shareid)+1,700) from share_details";
            SqlDataReader sd = con.ret_dr(query);
            if (sd.Read())
            {
                uid = sd[0].ToString();

            }
            return uid;
        }
        private void button5_Click(object sender, EventArgs e)
        {
           
        }
    }
}
