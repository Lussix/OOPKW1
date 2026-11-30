using System;

namespace OOPKW1
{
    internal class Task9
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 9");

            string[] diagram =
            {
                "   +--+",
                "  ++  |",
                "+-++--+",
                "|  |  |",
                "+--+--+"
            };

            Console.WriteLine($"Кількість прямокутників: {Rectangles.Count(diagram)}"); 
        }
    }

    public static class Rectangles
    {
        public static int Count(string[] rows)
        {
            int count = 0;

            for (int r1 = 0; r1 < rows.Length; r1++)
            {
                for (int c1 = 0; c1 < rows[r1].Length; c1++)
                {
                    if (rows[r1][c1] != '+')
                        continue;

                    for (int r2 = r1 + 1; r2 < rows.Length; r2++)
                    {
                        for (int c2 = c1 + 1; c2 < rows[r1].Length; c2++)
                        {
                            if (IsRectangle(rows, r1, c1, r2, c2))
                                count++;
                        }
                    }
                }
            }

            return count;
        }

        private static bool IsRectangle(string[] rows, int r1, int c1, int r2, int c2)
        {
            if (rows[r1][c2] != '+' || rows[r2][c1] != '+' || rows[r2][c2] != '+')
                return false;

            for (int c = c1 + 1; c < c2; c++)
            {
                if (rows[r1][c] != '-' && rows[r1][c] != '+')
                    return false;
                if (rows[r2][c] != '-' && rows[r2][c] != '+')
                    return false;
            }

            for (int r = r1 + 1; r < r2; r++)
            {
                if (rows[r][c1] != '|' && rows[r][c1] != '+')
                    return false;
                if (rows[r][c2] != '|' && rows[r][c2] != '+')
                    return false;
            }

            return true;
        }
    }
}