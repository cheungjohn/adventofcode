namespace AdventOfCode2026
{
    internal class Day2
    {
        public static void Run()
        {
            var input = InputReader.ReadInputAsText("Day2.txt");
            input = String.Concat("r", input);

            int sum = 0;

            for (int i = 0; i < input.Length - 1; i++)
            {
                char c = input[i];
                var x = CharToInt(c);

                char nextChar = input[i + 1];
                var y = CharToInt(nextChar);
                int value = 0;
                if (x < y)
                    value = y - x;
                if (x > y)
                    value = 6 - x + y;
                if (x == y)
                    value = 6;

                sum += value;
                Console.WriteLine($"Current: {c} ({x}), Next: {nextChar} ({y}), Value: {value}");
            }
            Console.WriteLine($"Sum: {sum}");

            // Part 2

            Console.WriteLine("Part 2 ___________");
            var input2 = InputReader.ReadInputAsText("Day2.txt");
            var charList = input2.ToCharArray().ToList();
            charList.Insert(0, 'r');
            charList.Sort((a, b) => CharToOrder(a).CompareTo(CharToOrder(b)));

            sum = 0;

            for (int i = 0; i < charList.Count - 1; i++)
            {
                char c = charList[i];
                var x = CharToInt(c);

                char nextChar = charList[i + 1];
                var y = CharToInt(nextChar);
                int value = 0;
                if (x < y)
                    value = y - x;
                if (x > y)
                    value = 6 - x + y;
                if (x == y)
                    value = 6;

                sum += value;
                Console.WriteLine($"Current: {c} ({x}), Next: {nextChar} ({y}), Value: {value}");
            }
            Console.WriteLine($"Sum: {sum}");
        }


        private static int CharToInt(char c)
        {
            switch (c)
            {
                case 'r': return 1;
                case 'o': return 2;
                case 'y': return 3;
                case 'g': return 4;
                case 'b': return 5;
                case 'v': return 6;
                default: throw new ArgumentException($"Invalid character: {c}");
            }
        }

        private static int CharToOrder(char c)
        {
            switch (c)
            {
                case 'r': return 1;
                case 'v': return 2;
                case 'b': return 3;
                case 'g': return 4;
                case 'y': return 5;
                case 'o': return 6;
                default: throw new ArgumentException($"Invalid character: {c}");
            }
        }
    }
}
