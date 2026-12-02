#:project ../Common/Common.csproj

using Aoc;

Puzzle.Run(args, PuzzleSolution);

static void PuzzleSolution(List<string> input, string[] arguments)
{
    var path = input.First().ToCharArray().ToList();
    path = ArrangeWaypoints(path);
    int totalDistance = 0;
    char startWaypoint = 'r';
    foreach (var waypoint in path)
    {
        int distance = FindDistance(startWaypoint, waypoint);
        totalDistance += distance;
        startWaypoint = waypoint;
    }

    Console.WriteLine($"Total Distance: {totalDistance}");
}

// Always the same order since always starting on red: // roygbv -> rvbgyo
static List<char> ArrangeWaypoints(List<char> input)
{
    var ordered = new List<char>();
    ordered.AddRange(Enumerable.Repeat('r', input.Count(x => x == 'r')));
    ordered.AddRange(Enumerable.Repeat('v', input.Count(x => x == 'v')));
    ordered.AddRange(Enumerable.Repeat('b', input.Count(x => x == 'b')));
    ordered.AddRange(Enumerable.Repeat('g', input.Count(x => x == 'g')));
    ordered.AddRange(Enumerable.Repeat('y', input.Count(x => x == 'y')));
    ordered.AddRange(Enumerable.Repeat('o', input.Count(x => x == 'o')));
    return ordered;
}

static int FindDistance(char start, char end)
{
    var waypoints = "roygbv".ToCharArray().ToList();
    int startIndex = waypoints.IndexOf(start);
    int endIndex = waypoints.IndexOf(end);

    if (endIndex > startIndex)
    {
        return endIndex - startIndex;
    }
    else if (endIndex == startIndex)
    {
        return waypoints.Count();
    }
    else if (endIndex < startIndex)
    {
        return waypoints.Count() - (startIndex + 1) + (endIndex + 1);
    }
    else
    {
        Console.WriteLine($"Unaccounted for: start {startIndex}, end {endIndex}");
        return 0;
    }
}

// start = r, end = v. 0 and 5

// dotnet run pt2.cs             -> uses input.txt
// dotnet run pt2.cs -- sample   -> uses inputsample.txt
