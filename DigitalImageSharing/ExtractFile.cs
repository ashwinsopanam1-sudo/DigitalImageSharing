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
    public partial class ExtractFile : Form
    {
        private Bitmap bmp = null;
        private string extractedText = string.Empty;

        public ExtractFile()
        {
            InitializeComponent();
        }
        public ExtractFile(Image picimg)
        {
            InitializeComponent();
            pictureBox1.Image = picimg;
        }

        private void ExtractFile_Load(object sender, EventArgs e)
        {


        }

        private void button4_Click(object sender, EventArgs e)
        {
            bmp = (Bitmap)pictureBox1.Image;

            string extractedText = SteganographyHelper.extractText(bmp);
   

           richTextBox1.Text= extractedText;
           
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // string path = @"D:\dataset.txt";
            //// richTextBox1.SaveFile(path, RichTextBoxStreamType.PlainText);
            //// read(path);

            // DataSet ds = new DataSet();
            // ds.ReadXml(path);

            // dataGridView1.DataSource = ds.Tables[0];
            try
            {
                DataSet ds = new DataSet();

                // Read XML from RichTextBox
                using (StringReader sr = new StringReader(richTextBox1.Text))
                {
                    ds.ReadXml(sr);
                }

                // Bind to DataGridView
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid XML: " + ex.Message);
            }

        }
        public void read(string s1)
        {
            try
            {
                FileStream fs2 = new FileStream(s1, FileMode.OpenOrCreate, FileAccess.Read);
                StreamReader reader = new StreamReader(fs2);
                string f = reader.ReadToEnd();
                reader.Close();
                string[] lines = f.Split(new string[] { "\r/n", "/n" }, StringSplitOptions.None);
                string g = lines[0].ToString();
                string g1 = lines[1].ToString();
                dataGridView1.Columns.Clear();
                string[] col = g.Split(',');
                for (int i = 0; i <= col.Length - 1; i++)
                {
                    DataGridViewColumn col1 = new DataGridViewTextBoxColumn();
                    col1.HeaderText = col[i].ToString();
                    col1.Name = col[i].ToString();
                    dataGridView1.Columns.Add(col1);
                }
                string[] row = g1.Split(':');
                for (int i = 0; i <= row.Length - 1; i++)
                {
                    dataGridView1.Rows.Add();
                    string[] row1 = row[i].Split(',');
                    for (int j = 0; j <= row1.Length - 1; j++)
                    {
                        dataGridView1.Rows[i].Cells[j].Value = row1[j];
                    }
                }

            }
            catch (Exception ex)
            {
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
