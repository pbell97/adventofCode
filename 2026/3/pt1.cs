#:project ../Common/Common.csproj
#:property PublishAot=false

using System.IO.Hashing;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using Aoc;

Puzzle.Run(args, PuzzleSolution);

static void PuzzleSolution(List<string> input, string[] arguments)
{
    // Your puzzle solution here
    var charMatrix = new List<List<char>>();
    foreach (var line in input)
    {
        var chars = line.ToCharArray().ToList();
        charMatrix.Add(chars);
    }
    var uniqueSquares = new HashSet<string>();
    for (int i = 0; i < charMatrix.Count(); i++)
    {
        for (int j = 0; j < charMatrix[0].Count(); j++)
        {
            var location = (i, j);
            var currentChar = charMatrix[i][j];
            if (currentChar == '.')
            {
                continue;
            }
            var squares = GetSquares(charMatrix, location);
            var orderedSquares = squares.Select(square => GetString(square)).ToList();
            foreach (var square in orderedSquares)
            {
                uniqueSquares.Add(square);
            }
        }
    }

    Console.WriteLine($"Total Squares: {uniqueSquares.Count()}");
}

static string GetString(List<(int, int)> points)
{
    var orderedPoints = points.OrderBy(x => int.Parse($"{x.Item1}{x.Item2}"));
    return JsonSerializer.Serialize(orderedPoints, new JsonSerializerOptions { IncludeFields = true });
}

static List<List<(int, int)>> GetSquares(List<List<char>> matrix, (int, int) startingPoint)
{
    var squares = new List<List<(int, int)>>();
    squares.AddRange(CombinedChecker(matrix, startingPoint, 1, 1));
    squares.AddRange(CombinedChecker(matrix, startingPoint, -1, -1));
    squares.AddRange(CombinedChecker(matrix, startingPoint, 1, -1));
    squares.AddRange(CombinedChecker(matrix, startingPoint, -1, 1));
    return squares;
}

static List<List<(int, int)>> CombinedChecker(List<List<char>> matrix, (int, int) startingPoint, int rowModifier, int colModifier)
{
    var squares = new List<List<(int, int)>>();
    var rowPos = startingPoint.Item1 + rowModifier;
    var colPos = startingPoint.Item2 + colModifier;
    while (rowPos >= 0 && colPos >= 0 && rowPos <= matrix.Count() - 1 && colPos <= matrix[0].Count() - 1)
    {
        var leftPoint = matrix[startingPoint.Item1][colPos];
        var UpperPoint = matrix[rowPos][startingPoint.Item2];
        var crossPoint = matrix[rowPos][colPos];
        if (leftPoint == '#' && leftPoint == UpperPoint && leftPoint == crossPoint)
        {
            squares.Add(new List<(int, int)> { startingPoint, (startingPoint.Item1, colPos), (rowPos, startingPoint.Item2), (rowPos, colPos) });
        }
        rowPos += rowModifier;
        colPos += colModifier;
    }

    return squares;
}


// Consider combining all 4 methods into one, and add params for changing the deltas on row and col (+1, -1, +2, -2, etc) and make the while loop bounds check both sides instead of just one

// dotnet run pt1.cs             -> uses input.txt
// dotnet run pt1.cs -- sample   -> uses inputsample.txt
