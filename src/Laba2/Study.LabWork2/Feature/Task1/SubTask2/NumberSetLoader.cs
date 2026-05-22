using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork2.Feature.Task1.SubTask2
{
    internal class NumberSetLoader
    {
        private const string NumberSetFile = "NumberSets.txt";

        private static void GenerateNumberSets()
        {
            var random = new Random();
            var lines = new List<string>();

            for (int i = 0; i < 15; i++)
            {
                var numbers = new List<int>();
                for (int j = 0; j < 100; j++)
                {
                    numbers.Add(random.Next(1, 101));
                }
                lines.Add(string.Join(" ", numbers));
            }
            File.WriteAllLines(NumberSetFile, lines);
        }

        public static List<int[]> Load()
        {
            if (!File.Exists(NumberSetFile))
            {
                GenerateNumberSets();
            }

            var numberSets = new List<int[]>();
            var lines = File.ReadAllLines(NumberSetFile);

            foreach (var l in lines)
            {
                var numbers = l.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                               .Select(int.Parse)
                               .ToArray();
                numberSets.Add(numbers);
            }
            return numberSets;
        }
    }
}
