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
    public partial class MangerSendFile : Form
    {
        SortedList<string, Server> ServersList;
        private const string STRING_TO_CLOSE = "CLOSE APP";
        string[] filesToSend = null;
        public MangerSendFile()
        {
            InitializeComponent();
        }
        private void LoadServers()
        {
            ServersList = new Servers().GetServers();

            foreach (var item in ServersList)
            {
                lstServers.Items.Add(item.Value.ServerName);
            }
            //lstServers.SelectionMode = System.Windows.Controls.SelectionMode.Extended;

            //txtLog.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            //txtLog.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            //txtSelectedFiles.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            //txtSelectedFiles.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            txtPathWhereReceiveFilesIs.Text = Application.StartupPath + "\\Manager\\";
        }

        private void LoadRemotePaths()
        {
            //Maybe from another configuration file.
            cboRemotePaths.Items.Add("C:\\Rcv\\");
            cboRemotePaths.Items.Add("C:\\MyRemotePath2\\Test2");
            cboRemotePaths.Items.Add("C:\\MyRemotePath3\\Test3");
        }

        private void MangerSendFile_Load(object sender, EventArgs e)
        {
            LoadServers();
            LoadRemotePaths();
        }

        private void btnGetFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            filesToSend = null;
            txtSelectedFiles.Text = string.Empty;
            txtLog.Text = string.Empty;

            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                filesToSend = openFileDialog.FileNames;

                if (filesToSend.Length > 0)
                {
                    foreach (string fichero in filesToSend)
                    {
                        txtSelectedFiles.AppendText(fichero + Environment.NewLine);
                    }
                }
            }
        }
        private bool ValidateSending()
        {
            bool value = true;

            value = ValidateStart();

            if (txtSelectedFiles.Text == string.Empty && value == true)
            {
                System.Windows.Forms.MessageBox.Show("You have to select at least one file to transfer", "Select files", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnGetFiles.Focus();
                value = false;
            }

            if (cboRemotePaths.Text == string.Empty && value == true)
            {
                System.Windows.Forms.MessageBox.Show("You have to select the remote path to copy the file(s)", "Select remote path", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cboRemotePaths.Focus();
                value = false;
            }

            return value;
        }
        private bool ValidateStart()
        {
            bool value = true;

            if (lstServers.SelectedItems.Count == 0)
            {
                System.Windows.Forms.MessageBox.Show("You have to choose at least one machine from the server list", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                lstServers.Focus();
                value = false;
            }

            return value;
        }
        private void btnSendFiles_Click(object sender, EventArgs e)
        {
            SocketsFileTransfer socketsFileTransfer = new SocketsFileTransfer();
            int filenamePort = 9999;  //port number for the file name
            int filedataPort = 9998;  //port number for the file data
            string serversWithError = string.Empty;
            bool bcontinue = true;
            bool wasanerror = false;

            if (this.ValidateSending() == true)
            {
                //this.Cursor = System.Windows.Input.Cursors.Wait;
                //progressBar1.Maximum = lstServers.SelectedItems.Count;
                //progressBar1.Value = 0;
                txtLog.Text = String.Empty;

                foreach (string serverName in lstServers.SelectedItems)
                {
                    //Get the IP of the remote server
                    System.Net.IPAddress ipAddress = socketsFileTransfer.GetIpFromHostName(serverName);
                    txtLog.AppendText(serverName + " ip: " + ipAddress.ToString() + Environment.NewLine);

                    foreach (string filePath in filesToSend)
                    {
                        string fileName = System.IO.Path.GetFileName(filePath);
                        string finalPath = cboRemotePaths.Text + "\\" + fileName;
                        txtLog.AppendText("Uploading " + fileName + " to " + serverName + "::" + finalPath + Environment.NewLine);

                        try
                        {
                            if (bcontinue == true)
                            {
                                //Send the file name
                                socketsFileTransfer.SendFileName(serverName, filenamePort, finalPath);
                                txtLog.AppendText("File name sent" + Environment.NewLine);

                                //Wait
                                System.Threading.Thread.Sleep(250);

                                //Send the file data
                                socketsFileTransfer.SendFile(ipAddress, filedataPort, filePath);
                                txtLog.AppendText("Data sent" + Environment.NewLine);
                            }
                        }
                        catch (Exception ex)
                        {
                            string msg = "Error sending: " + fileName + " to " + serverName + Environment.NewLine + ex.Message;
                            txtLog.AppendText(msg);
                            System.Windows.Forms.MessageBox.Show(msg, "Error at " + serverName, MessageBoxButtons.OK, MessageBoxIcon.Error);

                            wasanerror = true;
                            serversWithError += serverName + Environment.NewLine;

                            if (System.Windows.Forms.MessageBox.Show("Do you want to continue with the send process?", "Continue", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                            {
                                bcontinue = false;
                            }
                        }
                    }

                  //  progressBar1.Value++;
                    System.Windows.Forms.Application.DoEvents();
                }

                if (wasanerror == false)
                {
                    System.Windows.Forms.MessageBox.Show("Process finished ok", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("Process finished with errors at: " + Environment.NewLine + serversWithError, "Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

              //  this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
