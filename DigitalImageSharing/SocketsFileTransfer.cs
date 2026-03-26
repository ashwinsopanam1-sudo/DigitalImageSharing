using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;


namespace DigitalImageSharing
{
    public class SocketsFileTransfer
    {
        private const string STRING_TO_CLOSE = "CLOSE APP";

        public void ReceiveFile(int port, string filepathandname)
        {
            string methodname = "ReceiveFile";

            try
            {
                IPEndPoint ipEnd = new IPEndPoint(IPAddress.Any, port);
                Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
                sock.Bind(ipEnd);
                sock.Listen(1);
                Socket serverSocket = sock.Accept();
                byte[] data = new byte[1000000];
                int received = serverSocket.Receive(data);
                int filenameLength = BitConverter.ToInt32(data, 0);
                string filename = Encoding.ASCII.GetString(data, 4, filenameLength);

                this.CreateDirectoryFromPath(filepathandname);

                BinaryWriter bWrite = new BinaryWriter(File.Open(filepathandname, FileMode.Create));
                bWrite.Write(data, filenameLength + 4, received - filenameLength - 4);
                int received2 = serverSocket.Receive(data);
                while (received2 > 0)
                {
                    bWrite.Write(data, 0, received2);
                    received2 = serverSocket.Receive(data);
                }
                bWrite.Close();
                serverSocket.Close();
                sock.Close();
                MyLogs.WriteLog(methodname, "File copied ok: " + filepathandname, false);
            }
            catch (Exception ex)
            {
                MyLogs.WriteLog(methodname, "Port: " + port + " file: " + filepathandname + " " + ex.ToString(), true);
            }
        }



        public string ReceiveFilename(IPAddress ipAddress, int port)
        {
            string filename = string.Empty;
            string methodname = "ReceiveFilename";

            try
            {

                TcpListener tcpListener = new TcpListener(ipAddress, port);
                //Starting the listening
                tcpListener.Start();
                //Wait for a client
                Socket socketForClient = tcpListener.AcceptSocket();

                if (socketForClient.Connected)
                {
                    // If connected
                    MyLogs.WriteLog(methodname, "Connected", false);
                    NetworkStream networkStream = new NetworkStream(socketForClient);
                    StreamWriter streamWriter = new StreamWriter(networkStream);
                    StreamReader streamReader = new StreamReader(networkStream);
                    string theString = "Ok so far";

                    //Wait for the client request
                    filename = streamReader.ReadLine();
                    MyLogs.WriteLog(methodname, theString + " " + filename, false);

                    //Answering the client
                    streamWriter.WriteLine(theString);
                    streamWriter.Flush();

                    //Close
                    streamReader.Close();
                    streamWriter.Close();
                    networkStream.Close();
                    socketForClient.Close();
                    tcpListener.Stop();

                    //If the client has requested the close of the server
                    if (filename == STRING_TO_CLOSE)
                    {
                        MyLogs.WriteLog(methodname, "Closing requested", false);
                        Environment.Exit(999);
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogs.WriteLog("ReceiveFilename", ex.ToString(), true);
            }

            return filename;
        }

        public void SendFileName(string server, int port, string filename)
        {
            TcpClient socketForServer;
            try
            {
                //Creamos un TcpCliente y le pasamos el server y el puerto.            
                socketForServer = new TcpClient(server, port);
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo conectar a " + port + ":" + server + " " + ex.ToString());
                return;
            }//aqui es lo mismo que en el server. Usamos StreamWriter y Reader.
            NetworkStream networkStream = socketForServer.GetStream();
            StreamReader streamReader = new System.IO.StreamReader(networkStream);
            StreamWriter streamWriter = new System.IO.StreamWriter(networkStream);
            try
            {
                streamWriter.WriteLine(filename);
                streamWriter.Flush();
                string outputString = streamReader.ReadLine();
                Console.WriteLine(outputString);
            }
            catch
            {
                Console.WriteLine("Exception reading from Server");
            }
            finally
            {
                networkStream.Close();
            }
        }

        public void SendFile(IPAddress ipAddress, int port, string filenameToUse)
        {
            //send file:

            IPEndPoint ipEnd = new IPEndPoint(ipAddress, port);
            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
            filenameToUse = filenameToUse.Replace("\\", "/");
            byte[] filenameData = Encoding.ASCII.GetBytes(filenameToUse);
            byte[] output = new byte[4 + filenameData.Length];
            BitConverter.GetBytes(filenameData.Length).CopyTo(output, 0);
            filenameData.CopyTo(output, 4);
            clientSocket.Connect(ipEnd);
            clientSocket.SendFile(filenameToUse, output, null, TransmitFileOptions.UseDefaultWorkerThread);
            clientSocket.Close();
        }


        public IPAddress GetIpFromHostName(string servername)
        {
            IPAddress ip = null;

            String strHostName = string.Empty;
            if (servername == string.Empty)
            {
                strHostName = Dns.GetHostName();
                MyLogs.WriteLog("GetIpFromHostName", "Machine name: " + strHostName, false);
            }
            else
            {
                strHostName = servername;
            }

            // Then using host name, get the IP address list..
            IPHostEntry ipEntry = Dns.GetHostByName(strHostName);
            IPAddress[] addr = ipEntry.AddressList;

            ip = addr[0];

            return ip;
        }

        private void CreateDirectoryFromPath(string path)
        {
            string directoryPath = System.IO.Path.GetDirectoryName(path);
            if (Directory.Exists(directoryPath) == false)
            {
                try
                {
                    Directory.CreateDirectory(directoryPath);
                    MyLogs.WriteLog("CreateDirectoryFromPath", "Directory: " + directoryPath + " created", false);
                }
                catch (Exception ex)
                {
                    MyLogs.WriteLog("CreateDirectoryFromPath", "Cant create directory for: " + path + " " + ex.ToString(), true);
                }
            }
        }
    }
}
