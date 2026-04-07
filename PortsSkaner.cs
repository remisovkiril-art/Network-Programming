using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
namespace ConsoleApp1
{
    internal class PortsScaner
    {
        private const string _IP = "127.0.0.1";
        public static void CheckSinglePort()
        {
            Console.Write("Введите номер порта: ");
            if (!int.TryParse(Console.ReadLine(), out int port))
            {
                Console.WriteLine("Некорректный ввод");
                return;
            }
            if (IsPortOpen(port))
                Console.WriteLine($"Порт {port} открыт.");
            else
                Console.WriteLine($"Порт {port} закрыт.");
        }
        public static void FastScan()
        {
            Console.Write("Начальный порт: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("Конечный порт: ");
            int end = int.Parse(Console.ReadLine());

            List<int> openPorts = new List<int>();
            object lockObj = new object();

            for (int port = start; port <= end; port++)
            {
                if (IsPortOpen(port))
                {
                    openPorts.Add(port);
                    Console.WriteLine($"Открыт {port}");
                }
            }
            string fileName = $"open_ports_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            File.WriteAllLines(fileName, openPorts.ConvertAll(p => p.ToString()));

            Console.WriteLine($"\nСохранено в файл: {fileName}");
        }
        private static bool IsPortOpen(int port)
        {
            try
            {
                using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                {
                    socket.Connect(_IP, port);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}