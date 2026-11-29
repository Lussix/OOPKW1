using System;
using System.Linq;

namespace OOPKW1
{
    internal class Task2
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 2");
            Console.WriteLine("Скажіть щось Бобу:");

            string? input = Console.ReadLine();
            Console.WriteLine(Bob.Response(input ?? ""));
        }
    }

    public static class Bob
    {
        public static string Response(string statement)
        {
            string text = statement.Trim();

            if (text == "")
                return "Добре. Хай буде так!";

            bool isQuestion = text.EndsWith("?");
            bool isYelling = text.Any(char.IsLetter) && text.ToUpper() == text;

            if (isYelling && isQuestion)
                return "Заспокойся, я знаю, що роблю!";
            if (isYelling)
                return "Ого,заспокойся!";
            if (isQuestion)
                return "Звісно.";

            return "Що завгодно";
        }
    }
}