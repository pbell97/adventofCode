#:project ../Common/Common.csproj

using Aoc;

Puzzle.Run(args, PuzzleSolution);

static void PuzzleSolution(List<string> input, string[] arguments)
{
    // Your puzzle solution here
    Console.WriteLine($"Lines: {input.Count}");
}

// dotnet run pt1.cs             -> uses input.txt
// dotnet run pt1.cs -- sample   -> uses inputsample.txt
