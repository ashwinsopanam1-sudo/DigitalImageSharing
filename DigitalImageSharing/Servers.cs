using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace DigitalImageSharing
{
    public class Servers
    {
        public SortedList<string, Server> GetServers()
        {
            SortedList<string, Server> ServersList = new SortedList<string, Server>();

            try
            {
                string filepath = System.Windows.Forms.Application.StartupPath + "\\Servers.xml";
                DataSet dsServers = new DataSet();
                dsServers.ReadXml(filepath);
                Server server;

                foreach (DataRow row in dsServers.Tables[0].Rows)
                {
                    server = new Server();
                    server.ServerName = row["ServerName"].ToString();
                    server.User = row["User"].ToString();
                    server.Password = row["Password"].ToString();

                    if (ServersList.ContainsKey(server.ServerName) == false)
                    {
                        ServersList.Add(server.ServerName, server);
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Config.CargarConfiguracionRutas: Error: " + Ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }


            return ServersList;
        }
    }
}
