namespace AdventOfCode2026
{
    internal class Day1
    {
        public static void Run()
        {
            var input = InputReader.ReadInputAsLines("Day1_1.txt");
            var ints = input.Select(int.Parse).ToList();
            var top3 = ints.GroupBy(i => i).OrderByDescending(g => g.Count()).Take(3).ToList();

            foreach (var group in top3)
            {
                Console.WriteLine($"Number: {group.Key}, Count: {group.Count()}");
            }

            var productOfTop3 = top3.Aggregate(1, (acc, g) => acc * g.Key);
            Console.WriteLine($"Product of Top 3 Numbers: {productOfTop3}");
            var bottom3 = ints.GroupBy(i => i).OrderBy(g => g.Count()).Take(3).ToList();

            foreach (var group in bottom3)
            {
                Console.WriteLine($"Number: {group.Key}, Count: {group.Count()}");
            }

            var productOfBottom3 = bottom3.Aggregate(1, (acc, g) => acc * g.Key);
            Console.WriteLine($"Product of Bottom 3 Numbers: {productOfBottom3}");
        }
    }
}
