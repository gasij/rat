using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace RAT
{
    internal class Program
    {
        private static int _idClient;
        private static string _identifier = "Bot";
        private static string _serverIp = "127.0.0.1";
        private static int _serverPort = 1748;
        private static TcpClient _server = new TcpClient();
        private static BinaryReader _reader;
        private static BinaryWriter _writer;
        private static NetworkStream _serverStream;
        private static Thread _threadListen;

        private static void Main(string[] args)
        {
            // Получаем IP адрес из аргументов командной строки или файла конфигурации
            if (args.Length > 0)
            {
                _serverIp = args[0];
                Console.WriteLine($"Используется IP из аргумента: {_serverIp}");
            }
            else
            {
                // Проверяем файл конфигурации
                string configFile = "server_config.txt";
                if (File.Exists(configFile))
                {
                    string config = File.ReadAllText(configFile).Trim();
                    if (!string.IsNullOrEmpty(config))
                    {
                        _serverIp = config;
                        Console.WriteLine($"Используется IP из файла конфигурации: {_serverIp}");
                    }
                }
                else
                {
                    // Автоматическое обнаружение сервера
                    Console.WriteLine("Поиск сервера в сети...");
                    string discoveredIp = DiscoverServer();
                    if (!string.IsNullOrEmpty(discoveredIp))
                    {
                        _serverIp = discoveredIp;
                        Console.WriteLine($"Сервер найден автоматически: {_serverIp}");
                    }
                    else
                    {
                        Console.WriteLine("Сервер не найден. Используется localhost (127.0.0.1)");
                        _serverIp = "127.0.0.1";
                    }
                }
            }

            // Простое сохранение ID в файл (без Properties.Settings)
            string settingsFile = "client_id.txt";
            if (File.Exists(settingsFile))
            {
                string idStr = File.ReadAllText(settingsFile);
                if (int.TryParse(idStr, out int savedId))
                {
                    _idClient = savedId;
                }
            }

            if (_idClient == 0)
            {
                Random rand = new Random();
                _idClient = rand.Next(1000, 10000000);
                File.WriteAllText(settingsFile, _idClient.ToString());
            }

            Console.WriteLine($"ID клиента: {_idClient}");
            Console.WriteLine($"Подключение к серверу: {_serverIp}:{_serverPort}");
            Connect();
            Console.ReadLine();
        }

        private static void Connect()
        {
            Console.WriteLine("Подключение...");
            try
            {
                if (!_server.Connected)
                {
                    _server = new TcpClient();
                    _server.Connect(_serverIp, _serverPort);
                    _serverStream = _server.GetStream();
                    _writer = new BinaryWriter(_serverStream);
                    _reader = new BinaryReader(_serverStream);
                    _writer.Write(_identifier);
                    _writer.Write(_idClient);
                    _writer.Flush();
                    Console.WriteLine("Подключено к серверу!");
                    _threadListen = new Thread(ListenServer);
                    _threadListen.IsBackground = true;
                    _threadListen.Start();
                }
            }
            catch
            {
                Console.WriteLine("Ошибка подключения. Повторная попытка через 3 секунды...");
                Thread.Sleep(3000);
                Connect();
            }
        }

        private static void ListenServer()
        {
            while (true)
            {
                try
                {
                    _reader = new BinaryReader(_serverStream);
                    _writer = new BinaryWriter(_serverStream);
                    string mesServer = _reader.ReadString();
                    if (mesServer == "Open link")
                    {
                        string mesServerLink = _reader.ReadString();
                        OpenLink(mesServerLink);
                        Console.WriteLine($"Открыта ссылка: {mesServerLink}");
                    }
                }
                catch
                {
                    Console.WriteLine("Потеряно соединение. Переподключение...");
                    Thread.Sleep(3000);
                    Connect();
                    _threadListen.Abort();
                    break;
                }
            }
        }

        private static void OpenLink(string link)
        {
            try
            {
                string url = link.StartsWith("http://") || link.StartsWith("https://") ? link : "http://" + link;
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка открытия ссылки: {ex.Message}");
            }
        }

        private static string DiscoverServer()
        {
            try
            {
                UdpClient udpClient = new UdpClient();
                udpClient.EnableBroadcast = true;
                udpClient.Client.ReceiveTimeout = 3000; // 3 секунды таймаут

                // Отправляем broadcast запрос
                IPEndPoint broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, 1749);
                byte[] request = Encoding.UTF8.GetBytes("RAT_SERVER_DISCOVERY");
                udpClient.Send(request, request.Length, broadcastEndPoint);

                // Ждем ответ
                IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Any, 0);
                byte[] response = udpClient.Receive(ref serverEndPoint);
                string serverIp = Encoding.UTF8.GetString(response);

                udpClient.Close();
                return serverIp;
            }
            catch
            {
                return null;
            }
        }
    }
}

