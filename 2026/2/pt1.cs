#:project ../Common/Common.csproj

using Aoc;

Puzzle.Run(args, PuzzleSolution);

static void PuzzleSolution(List<string> input, string[] arguments)
{
    var path = input.First().ToCharArray().ToList();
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

// dotnet run pt1.cs             -> uses input.txt
// dotnet run pt1.cs -- sample   -> uses inputsample.txt
