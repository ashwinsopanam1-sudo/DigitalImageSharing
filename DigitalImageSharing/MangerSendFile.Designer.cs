namespace DigitalImageSharing
{
    partial class MangerSendFile
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lstServers = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPathWhereReceiveFilesIs = new System.Windows.Forms.TextBox();
            this.txtSelectedFiles = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGetFiles = new System.Windows.Forms.Button();
            this.btnSendFiles = new System.Windows.Forms.Button();
            this.cboRemotePaths = new System.Windows.Forms.ComboBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstServers
            // 
            this.lstServers.FormattingEnabled = true;
            this.lstServers.Location = new System.Drawing.Point(2, 55);
            this.lstServers.Name = "lstServers";
            this.lstServers.Size = new System.Drawing.Size(187, 394);
            this.lstServers.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(195, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Path where Remote ReceiveFiles is";
            // 
            // txtPathWhereReceiveFilesIs
            // 
            this.txtPathWhereReceiveFilesIs.Location = new System.Drawing.Point(198, 71);
            this.txtPathWhereReceiveFilesIs.Name = "txtPathWhereReceiveFilesIs";
            this.txtPathWhereReceiveFilesIs.Size = new System.Drawing.Size(394, 20);
            this.txtPathWhereReceiveFilesIs.TabIndex = 2;
            // 
            // txtSelectedFiles
            // 
            this.txtSelectedFiles.Location = new System.Drawing.Point(195, 110);
            this.txtSelectedFiles.Multiline = true;
            this.txtSelectedFiles.Name = "txtSelectedFiles";
            this.txtSelectedFiles.Size = new System.Drawing.Size(397, 107);
            this.txtSelectedFiles.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(195, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "File Path";
            // 
            // btnGetFiles
            // 
            this.btnGetFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetFiles.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetFiles.ForeColor = System.Drawing.Color.Black;
            this.btnGetFiles.Location = new System.Drawing.Point(198, 223);
            this.btnGetFiles.Name = "btnGetFiles";
            this.btnGetFiles.Size = new System.Drawing.Size(102, 42);
            this.btnGetFiles.TabIndex = 5;
            this.btnGetFiles.Text = "GetFiles";
            this.btnGetFiles.UseVisualStyleBackColor = true;
            this.btnGetFiles.Click += new System.EventHandler(this.btnGetFiles_Click);
            // 
            // btnSendFiles
            // 
            this.btnSendFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendFiles.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendFiles.ForeColor = System.Drawing.Color.Black;
            this.btnSendFiles.Location = new System.Drawing.Point(335, 223);
            this.btnSendFiles.Name = "btnSendFiles";
            this.btnSendFiles.Size = new System.Drawing.Size(116, 42);
            this.btnSendFiles.TabIndex = 6;
            this.btnSendFiles.Text = "Send File";
            this.btnSendFiles.UseVisualStyleBackColor = true;
            this.btnSendFiles.Click += new System.EventHandler(this.btnSendFiles_Click);
            // 
            // cboRemotePaths
            // 
            this.cboRemotePaths.FormattingEnabled = true;
            this.cboRemotePaths.Location = new System.Drawing.Point(195, 294);
            this.cboRemotePaths.Name = "cboRemotePaths";
            this.cboRemotePaths.Size = new System.Drawing.Size(397, 21);
            this.cboRemotePaths.TabIndex = 7;
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(198, 338);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(397, 111);
            this.txtLog.TabIndex = 8;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label17.Location = new System.Drawing.Point(-5, 9);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(268, 37);
            this.label17.TabIndex = 65;
            this.label17.Text = "Manager Send File..";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(195, 274);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 17);
            this.label3.TabIndex = 66;
            this.label3.Text = "Select Reciver Path";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(195, 318);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 17);
            this.label4.TabIndex = 67;
            this.label4.Text = "Log Details";
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(489, 223);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 42);
            this.button1.TabIndex = 68;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MangerSendFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(616, 477);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.cboRemotePaths);
            this.Controls.Add(this.btnSendFiles);
            this.Controls.Add(this.btnGetFiles);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSelectedFiles);
            this.Controls.Add(this.txtPathWhereReceiveFilesIs);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstServers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MangerSendFile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MangerSendFile";
            this.Load += new System.EventHandler(this.MangerSendFile_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstServers;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPathWhereReceiveFilesIs;
        private System.Windows.Forms.TextBox txtSelectedFiles;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGetFiles;
        private System.Windows.Forms.Button btnSendFiles;
        private System.Windows.Forms.ComboBox cboRemotePaths;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
    }
}