using System;

namespace OOPKW1
{
    internal class Task1
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 1");

            Clock c1 = new Clock(8, 0);
            Clock c2 = c1.Add(75);
            Clock c3 = new Clock(0, 5).Subtract(10);
            Clock c4 = new Clock(25, 0);

            Console.WriteLine(c1);                 // 08:00
            Console.WriteLine(c2);                 // 09:15
            Console.WriteLine(c3);                 // 23:55
            Console.WriteLine(c4);                 // 01:00
            Console.WriteLine(new Clock(9, 15).Equals(c2)); // True
        }
    }

    public class Clock : IEquatable<Clock>
    {
        private const int MinutesInDay = 24 * 60;

        private readonly int _totalMinutes;

        public Clock(int hours, int minutes)
        {
            int total = hours * 60 + minutes;
            _totalMinutes = ((total % MinutesInDay) + MinutesInDay) % MinutesInDay;
        }

        public Clock Add(int minutesToAdd)
        {
            return new Clock(0, _totalMinutes + minutesToAdd);
        }

        public Clock Subtract(int minutesToSubtract)
        {
            return new Clock(0, _totalMinutes - minutesToSubtract);
        }

        public bool Equals(Clock? other)
        {
            return other != null && _totalMinutes == other._totalMinutes;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Clock);
        }

        public override int GetHashCode()
        {
            return _totalMinutes.GetHashCode();
        }

        public override string ToString()
        {
            int hours = _totalMinutes / 60;
            int minutes = _totalMinutes % 60;
            return $"{hours:D2}:{minutes:D2}";
        }
    }
}