namespace Aoc;

public static class Utilities
{
    // Returns a list of each line in the file
    public static List<string> ReadFile(string filePath) => File.ReadAllLines(filePath).ToList();

    public static void WriteToFile(IEnumerable<string> lines, string filePath) => File.WriteAllLines(filePath, lines);

    public static List<string> SplitString(string input, string delimiter, bool removeEmpty = false) =>
        input.Split(delimiter, removeEmpty ? StringSplitOptions.RemoveEmptyEntries : StringSplitOptions.None).ToList();

    // Parses every integer (including negatives) found in a string
    public static List<long> ExtractNumbers(string input) =>
        System.Text.RegularExpressions.Regex.Matches(input, @"-?\d+").Select(m => long.Parse(m.Value)).ToList();

    public static char[][] ToGrid(IEnumerable<string> lines) => lines.Select(l => l.ToCharArray()).ToArray();
}
