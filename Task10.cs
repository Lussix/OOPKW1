using System;
using System.Collections.Generic;

namespace OOPKW1
{
    internal class Task10
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 10");

            Console.WriteLine(TwelveDays.Recite(1, 3));
            Console.WriteLine();
            Console.WriteLine(TwelveDays.Recite(12));
        }
    }

    public static class TwelveDays
    {
        private static readonly string[] Ordinals =
        {
            "", "first", "second", "third", "fourth", "fifth", "sixth",
            "seventh", "eighth", "ninth", "tenth", "eleventh", "twelfth"
        };

        private static readonly string[] Gifts =
        {
            "",
            "a Partridge in a Pear Tree",
            "two Turtle Doves",
            "three French Hens",
            "four Calling Birds",
            "five Gold Rings",
            "six Geese-a-Laying",
            "seven Swans-a-Swimming",
            "eight Maids-a-Milking",
            "nine Ladies Dancing",
            "ten Lords-a-Leaping",
            "eleven Pipers Piping",
            "twelve Drummers Drumming"
        };

        public static string Recite(int verseNumber)
        {
            List<string> parts = new List<string>();

            for (int i = verseNumber; i >= 1; i--)
            {
                if (i == 1 && verseNumber > 1)
                    parts.Add("and " + Gifts[1]);
                else
                    parts.Add(Gifts[i]);
            }

            return $"On the {Ordinals[verseNumber]} day of Christmas my true love gave to me: {string.Join(", ", parts)}.";
        }

        public static string Recite(int startVerse, int endVerse)
        {
            List<string> verses = new List<string>();

            for (int v = startVerse; v <= endVerse; v++)
                verses.Add(Recite(v));

            return string.Join("\n", verses);
        }
    }
}