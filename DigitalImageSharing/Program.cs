using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace DigitalImageSharing
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        public static string uname = "";
        public static string muname = "";
        public static string mbranch = "";
        public static string suname = "";
        public static string orgfilepath = "";
        public static string carrier1path = "";
        public static string carrier2path= "";
        public static Bitmap binaryimage;
        public static Bitmap Share1;
        public static Bitmap Share2;
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
