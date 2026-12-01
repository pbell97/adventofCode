#:project ../Common/Common.csproj

using System.Text.Json;
using System.Text.Json.Serialization;
using Aoc;

Puzzle.Run(args, PuzzleSolution);

static void PuzzleSolution(List<string> input, string[] arguments)
{
    // Your puzzle solution here
    Console.WriteLine($"Lines: {input.Count}");
    var nums = new Dictionary<string, int>();
    foreach (var line in input)
    {
        if (nums.Keys.Contains(line))
        {
            nums[line] += 1;
        }
        else
        {
            nums[line] = 1;
        }
    }

    var parsedNums = nums.Keys.Select(key => (num: key, count: nums[key]));
    var orderedNums = parsedNums.OrderBy(x => x.count).Reverse().ToList();

    var result = int.Parse(orderedNums[0].num) * int.Parse(orderedNums[1].num) * int.Parse(orderedNums[2].num);
    Console.WriteLine($"Answer: {result}");
}

// dotnet run pt1.cs             -> uses input.txt
// dotnet run pt1.cs -- sample   -> uses inputsample.txt
