using System;
using System.Collections.Generic;
using System.Text;

namespace OOPKW1
{
    internal class Task7
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 7");
            Console.WriteLine("Введіть англійський текст:");

            string input = Console.ReadLine() ?? "";
            Console.WriteLine($"\"{CryptoSquare.Ciphertext(input)}\"");
        }
    }

    public static class CryptoSquare
    {
        public static string Ciphertext(string plaintext)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in plaintext)
            {
                if (char.IsLetterOrDigit(ch))
                    sb.Append(char.ToLower(ch));
            }
            string text = sb.ToString();

            if (text.Length == 0)
                return "";

            int columns = (int)Math.Ceiling(Math.Sqrt(text.Length));
            int rows = (text.Length + columns - 1) / columns;

            List<string> chunks = new List<string>();
            for (int col = 0; col < columns; col++)
            {
                StringBuilder chunk = new StringBuilder();
                for (int row = 0; row < rows; row++)
                {
                    int index = row * columns + col;
                    chunk.Append(index < text.Length ? text[index] : ' ');
                }
                chunks.Add(chunk.ToString());
            }

            return string.Join(" ", chunks);
        }
    }
}