using System.Runtime.CompilerServices;

namespace Aoc;

public static class Puzzle
{
    /// <summary>
    /// Loads the puzzle input next to the calling source file and runs the solution.
    /// Pass "sample" as the first argument to use inputsample.txt instead of input.txt;
    /// any remaining arguments are forwarded to the solution.
    /// </summary>
    public static void Run(string[] args, Action<List<string>, string[]> solution, [CallerFilePath] string callerPath = "")
    {
        // VS Code launch inputs can pass empty strings
        args = args.Where(a => a.Length > 0).ToArray();

        bool readSample = args.Length > 0 && args[0] == "sample";
        if (readSample)
        {
            Console.WriteLine("Using sample input");
        }

        string[] additionalArguments = args.Skip(readSample ? 1 : 0).ToArray();

        string dayDirectory = Path.GetDirectoryName(callerPath) ?? Directory.GetCurrentDirectory();
        string inputPath = Path.Combine(dayDirectory, readSample ? "inputsample.txt" : "input.txt");

        solution(Utilities.ReadFile(inputPath), additionalArguments);
    }
}
