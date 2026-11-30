using System;

namespace OOPKW1
{
    internal class Task4
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 4");

            Meetup meetup = new Meetup(8, 1953);
            DateTime date = meetup.Day(DayOfWeek.Saturday, Schedule.Teenth);

            Console.WriteLine(date.ToShortDateString());
        }
    }

    public enum Schedule
    {
        Teenth,
        First,
        Second,
        Third,
        Fourth,
        Last
    }

    public class Meetup
    {
        private readonly int _month;
        private readonly int _year;

        public Meetup(int month, int year)
        {
            _month = month;
            _year = year;
        }

        public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
        {
            int daysInMonth = DateTime.DaysInMonth(_year, _month);

            int startDay = schedule switch
            {
                Schedule.Teenth => 13,
                Schedule.First => 1,
                Schedule.Second => 8,
                Schedule.Third => 15,
                Schedule.Fourth => 22,
                Schedule.Last => daysInMonth - 6,
                _ => throw new ArgumentException("Невідомий варіант")
            };

            for (int day = startDay; day < startDay + 7; day++)
            {
                DateTime date = new DateTime(_year, _month, day);
                if (date.DayOfWeek == dayOfWeek)
                    return date;
            }

            throw new InvalidOperationException("Дату не знайдено");
        }
    }
}