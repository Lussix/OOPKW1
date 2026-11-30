using System;
using System.Collections.Generic;
using System.Linq;

namespace OOPKW1
{
    internal class Task8
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 8");

            var records = new List<TreeBuildingRecord>
            {
                new TreeBuildingRecord { RecordId = 0, ParentId = 0 },
                new TreeBuildingRecord { RecordId = 1, ParentId = 0 },
                new TreeBuildingRecord { RecordId = 2, ParentId = 1 },
                new TreeBuildingRecord { RecordId = 3, ParentId = 0 },
                new TreeBuildingRecord { RecordId = 4, ParentId = 1 },
                new TreeBuildingRecord { RecordId = 5, ParentId = 0 },
                new TreeBuildingRecord { RecordId = 6, ParentId = 3 }
            };

            Tree root = TreeBuilder.BuildTree(records);
            Print(root, 0);
        }

        private static void Print(Tree node, int level)
        {
            Console.WriteLine(new string(' ', level * 4) + "- " + node.Id);
            foreach (Tree child in node.Children)
                Print(child, level + 1);
        }
    }

    public class TreeBuildingRecord
    {
        public int ParentId { get; set; }
        public int RecordId { get; set; }
    }

    public class Tree
    {
        public int Id { get; set; }
        public int ParentId { get; set; }

        public List<Tree> Children { get; set; }

        public bool IsLeaf => Children.Count == 0;
    }

    public static class TreeBuilder
    {
        public static Tree BuildTree(IEnumerable<TreeBuildingRecord> records)
        {
            var ordered = records.OrderBy(r => r.RecordId).ToList();

            if (ordered.Count == 0)
                throw new ArgumentException("Порожній список записів");

            var trees = new Tree[ordered.Count];

            for (int i = 0; i < ordered.Count; i++)
            {
                var record = ordered[i];

                if (record.RecordId != i)
                    throw new ArgumentException("Id не йдуть підряд");

                if (i == 0)
                {
                    if (record.ParentId != 0)
                        throw new ArgumentException("Корінь має батька");
                }
                else if (record.ParentId >= record.RecordId)
                {
                    throw new ArgumentException("Неправильний батьківський id");
                }

                trees[i] = new Tree
                {
                    Id = record.RecordId,
                    ParentId = record.ParentId,
                    Children = new List<Tree>()
                };

                if (i > 0)
                    trees[record.ParentId].Children.Add(trees[i]);
            }

            return trees[0];
        }
    }
}