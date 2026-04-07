using System;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1Проверить один порт");
            Console.WriteLine("2Быстрый сканер портов");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    PortsScaner.CheckSinglePort();
                    break;

                case "2":
                    PortsScaner.FastScan();
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
        }
    }
}