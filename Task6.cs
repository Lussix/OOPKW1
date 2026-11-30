using System;
using System.Text;

namespace OOPKW1
{
    internal class Task6
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 6");
            Console.WriteLine("Введіть число від 1 до 3999:");

            if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > 3999)
            {
                Console.WriteLine("Потрібно ввести ціле число від 1 до 3999!");
                return;
            }

            Console.WriteLine(number.ToRoman());
        }
    }

    public static class RomanNumeralExtension
    {
        public static string ToRoman(this int value)
        {
            int[] numbers = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] letters = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < numbers.Length; i++)
            {
                while (value >= numbers[i])
                {
                    result.Append(letters[i]);
                    value -= numbers[i];
                }
            }

            return result.ToString();
        }
    }
}