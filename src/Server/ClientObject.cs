using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

namespace Server
{
    internal class ClientObject
    {
        public string _botName = string.Empty;
        public Random rand = new Random();
        public int botId;
        public TcpClient client;
        public NetworkStream _managerStream;
        public BinaryWriter writerServer;

        public ClientObject(TcpClient tcpClient, NetworkStream managerStream)
        {
            client = tcpClient;
            _managerStream = managerStream;
        }

        public void Process()
        {
            Console.WriteLine(" >>>> " + "Клиент начал работу" + " Его ID: " + botId.ToString());
            NetworkStream stream = null;
            try
            {
                stream = client.GetStream();
                writerServer = new BinaryWriter(stream);
                while (isActive())
                {
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                try { stream?.Close(); } catch { }
                try { client?.Close(); } catch { }
                Console.WriteLine(" >>>> " + "Закрытие клиента.");
            }
        }

        public string WriteID()
        {
            Console.WriteLine(" >>>> " + botId.ToString());
            return botId.ToString();
        }

        public bool isActive()
        {
            try
            {
                if (client == null) return false;
                if (!client.Connected) return false;
                var socket = client.Client;
                bool readReady = socket.Poll(0, SelectMode.SelectRead);
                bool noData = client.Available == 0;
                if (readReady && noData) return false;
                return true;
            }
            catch { return false; }
        }
    }
}


