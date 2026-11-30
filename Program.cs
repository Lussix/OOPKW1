using System;

namespace OOPKW1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Яке завдання запустити? Введіть число від 1 до 10:");

            if (!int.TryParse(Console.ReadLine(), out int taskNumber))
            {
                Console.WriteLine("Потрібно ввести число!");
                return;
            }

            switch (taskNumber)
            {
                case 1: Task1.Run(); break;
                case 2: Task2.Run(); break;
                case 3: Task3.Run(); break;
                case 4: Task4.Run(); break;
                case 5: Task5.Run(); break;
                case 6: Task6.Run(); break;
                case 7: Task7.Run(); break;
                case 8: Task8.Run(); break;
                case 9: Task9.Run(); break;
                case 10: Task10.Run(); break;
                default:
                    Console.WriteLine("Немає такого завдання.");
                    break;
            }

            Console.ReadLine();
        }
    }
}