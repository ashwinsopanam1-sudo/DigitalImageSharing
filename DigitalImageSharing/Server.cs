using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace DigitalImageSharing
{
    public class Server
    {
        public string ServerName { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public Process MyProcess { get; set; }
    }
}
