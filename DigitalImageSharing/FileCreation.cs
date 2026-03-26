using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using WindowsFormsApplication1;

namespace DigitalImageSharing
{
    public partial class FileCreation : Form
    {
        #region CONSTRUCTOR
        public string path1 = "E:\\samp\\dataset.xml";
        public FileCreation()
        {
            InitializeComponent();
            filldb();
        }

        #endregion
        #region OBJECT
        DBConnection obj = new DBConnection();
       
        #endregion
        #region CONSTANT
        public static string str;
        public static int min = 0;
        public string strFilePath = @"C:\myCSVfile.csv";
        #endregion
        #region PUBLICMETHODS
        public void filldb()
        {
            try
            {
                str = "select name from sys.sysdatabases";
                obj.con("master");
                dataGridView1.DataSource = obj.ret_ds(str).Tables[0].DefaultView;
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                foreach (DataGridViewTextBoxCell cell in dataGridView2.SelectedCells)
                {
                    toolStripLabel4.Text = dataGridView2.Rows[cell.RowIndex].Cells[0].Value.ToString();
                }
                obj.con(toolStripLabel3.Text);
                str = "select column_name from information_schema.columns where table_name='" + toolStripLabel4.Text + "'";
                DataSet ds = obj.ret_ds1(str);
                dataGridView3.DataSource = ds.Tables[0].DefaultView;
            }
            catch (Exception ex)
            {
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                foreach (DataGridViewTextBoxCell cell in dataGridView1.SelectedCells)
                {
                    toolStripLabel3.Text = dataGridView1.Rows[cell.RowIndex].Cells[0].Value.ToString();
                }
                obj.con(toolStripLabel3.Text);
                str = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'";
                DataSet ds = obj.ret_ds1(str);
                dataGridView2.DataSource = ds.Tables[0].DefaultView;
            }
            catch (Exception ex)
            {
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                button2.Visible = true;
                string colname = "";
                foreach (DataGridViewTextBoxCell cell in dataGridView3.SelectedCells)
                {
                    colname = dataGridView3.Rows[cell.RowIndex].Cells[0].Value.ToString();
                }
                DataGridViewColumn col = new DataGridViewTextBoxColumn();
                col.HeaderText = colname;
                col.Name = colname;
                dataGridView4.Columns.Add(col);
                obj.con(toolStripLabel3.Text);
                str = "select " + colname + " from " + toolStripLabel4.Text + "";
                SqlDataReader dr = obj.ret_dr(str);

                min = 0;
                while (dr.Read())
                {
                    if (dataGridView4.ColumnCount == 1)
                    {
                        dataGridView4.Rows.Add();
                        dataGridView4.Rows[dataGridView4.RowCount - 1].Cells[dataGridView4.ColumnCount - 1].Value = dr[0].ToString();
                    }
                    else
                    {
                        dataGridView4.Rows[min].Cells[dataGridView4.ColumnCount - 1].Value = dr[0].ToString();
                    }
                    min++;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            //try
            //{
            //    DataSet ds = new DataSet();
            //    DataTable dt = (DataTable)dataGridView4.DataSource;
            //    ds.Tables.Add(dt);
            //    //dt.WriteXml(path1);

            //    ds.Tables[0].WriteXml(path1);
            //  //  richTextBox1.LoadFile(path, RichTextBoxStreamType.PlainText);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Xml conversion error");
            //}
            try
            {
                string headertext = "", valuestring = "", data = "";
                for (int i = 0; i < dataGridView4.ColumnCount; i++)
                {
                    if (i != dataGridView4.ColumnCount - 1)
                    {
                        headertext = headertext + dataGridView4.Columns[i].HeaderText + ",";
                    }
                    else
                    {
                        headertext = headertext + dataGridView4.Columns[i].HeaderText + "/n";
                    }
                }
                int l = dataGridView4.RowCount;
                if (l > 0)
                {
                    for (int i = 0; i < dataGridView4.RowCount; i++)
                    {
                        for (int j = 0; j < dataGridView4.ColumnCount; j++)
                        {
                            if (j != dataGridView4.ColumnCount - 1)
                            {
                                valuestring = valuestring + dataGridView4.Rows[i].Cells[j].Value.ToString() + ",";
                            }
                            else
                            {
                                valuestring = valuestring + dataGridView4.Rows[i].Cells[j].Value.ToString() + ":";
                            }
                        }
                    }
                    data = headertext + valuestring;
                    string pp = "E:\\" + textBox1.Text + ".txt";
                    if (File.Exists(pp))
                    {
                        //File.Delete("E:\\SecureMining.txt");
                        MessageBox.Show("File already Exist");
                    }
                    else
                    {
                        FileStream fs1 = new FileStream(pp, FileMode.Append, FileAccess.Write);
                        StreamWriter writer = new StreamWriter(fs1);
                        writer.Write(data);
                        writer.Close();
                        fs1.Close();
                        //Program.text = data;
                        //Encryption enc = new Encryption();
                        //this.Close();
                        //enc.Show();

                        MessageBox.Show("File Created Successfully");
                        ManagerAddXML obj = new ManagerAddXML(pp);
                        ActiveForm.Hide();
                        obj.Show();
                    }
                    //string file = "E:\\SecureMining.txt";
                    //FTClientCode.SendFile(file, Program.ip);
                    //this.Close();

                }
                else
                {
                    MessageBox.Show("File Cannot be Created All Coloums should Have Atleast One Row");
                    this.Close();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("File Cannot be Created All Coloums should Have Equal No: Of Rows");
                this.Close();
            }
        }
    }
}
