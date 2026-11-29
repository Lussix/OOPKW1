using System;
using System.Collections.Generic;
using System.Linq;

namespace OOPKW1
{
    internal class Task3
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 3");

            var set1 = new[] { (2, 1), (2, 3), (1, 3) };
            var set2 = new[] { (1, 2), (4, 1), (2, 3) };

            Console.WriteLine(Dominoes.CanChain(set1)); // True
            Console.WriteLine(Dominoes.CanChain(set2)); // False
        }
    }

    public static class Dominoes
    {
        public static bool CanChain(IEnumerable<(int, int)> dominoes)
        {
            var list = dominoes.ToList();

            if (list.Count == 0)
                return true;

            var degree = new Dictionary<int, int>(); 
            var parent = new Dictionary<int, int>(); 

            int Find(int x)
            {
                while (parent[x] != x)
                {
                    parent[x] = parent[parent[x]];
                    x = parent[x];
                }
                return x;
            }

            foreach (var (a, b) in list)
            {
                foreach (int v in new[] { a, b })
                {
                    if (!parent.ContainsKey(v))
                    {
                        parent[v] = v; 
                        degree[v] = 0;
                    }
                }

                degree[a]++;
                degree[b]++;

                parent[Find(a)] = Find(b); 
            }

            if (degree.Values.Any(d => d % 2 != 0))
                return false;

            return parent.Keys.Select(Find).Distinct().Count() == 1;
        }
    }
}