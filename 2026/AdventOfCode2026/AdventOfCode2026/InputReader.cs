namespace AdventOfCode2026
{
    internal static class InputReader
    {
        private const string InputFilePath = ".\\ProblemInputs\\";

        public static List<string> ReadInput(string fileName)
        {
            string fullPath = Path.Combine(InputFilePath, fileName);

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Input file '{fileName}' not found in '{InputFilePath}'.");
            }

            return File.ReadAllLines(fullPath).ToList();
        }
    }
}
