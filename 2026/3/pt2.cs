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
    foreach (var square in uniqueSquares)
    {
        Console.WriteLine($"{square}");
    }
}


// NOTE: This isn't working because the rowModifiers are JUMPING by x each loop of while, instead of by one and using the x as a start jupm

static string GetString(List<(int, int)> points)
{
    var orderedPoints = points.OrderBy(x => int.Parse($"{x.Item1}{x.Item2}"));
    return JsonSerializer.Serialize(orderedPoints, new JsonSerializerOptions { IncludeFields = true });
}

static List<List<(int, int)>> GetSquares(List<List<char>> matrix, (int, int) startingPoint)
{
    var squares = new List<List<(int, int)>>();
    for (int rowMod = -matrix.Count(); rowMod < matrix.Count(); rowMod++)
    {
        if (rowMod == 0)
        {
            continue;
        }
        for (int colMod = -matrix.Count(); colMod < matrix[0].Count(); colMod++)
        {
            // Console.WriteLine($"{rowMod}, {colMod}");
            if (colMod == 0)
            {
                continue;
            }
            squares.AddRange(CombinedChecker(matrix, startingPoint, rowMod, colMod, 1, 1));
            squares.AddRange(CombinedChecker(matrix, startingPoint, rowMod, colMod, -1, 1));
            squares.AddRange(CombinedChecker(matrix, startingPoint, rowMod, colMod, 1, -1));
            squares.AddRange(CombinedChecker(matrix, startingPoint, rowMod, colMod, -1, 1));
        }
    }

    // squares.AddRange(CombinedChecker(matrix, startingPoint, 1, 1));
    // squares.AddRange(CombinedChecker(matrix, startingPoint, -1, -1));
    // squares.AddRange(CombinedChecker(matrix, startingPoint, 1, -1));
    // squares.AddRange(CombinedChecker(matrix, startingPoint, -1, 1));
    return squares;
}

// .#...
// ....#
// .....
// #....
// ...#.
// source == 0,1
// bottomLeft == 3,0 (sourceX + 3, sourceY -1)
// bottomRight == 4,3 (sourceX + 4, sourceY + 2)
// right == 1, 4 (sourceX + 1, source Y + 3)
// So...Up 1 and left 3, then Up 3 and right 1. If all match compare the upper right's source plus up 1 left 3
// ^ UpperLeft Check

// ..#..
// .....
// #...#
// .....
// ..#..
// up 2 left 2, up 2 right 2 == match, upperRight's up 2 left 2 match...
// ^ UpperLeft Check


// ....#..
// .......
// #......
// .......
// ......#
// .......
// ..#....
// Up 4 left 2, up 2 left 4 == match, upper left's upp 2 right 4 == match!
// ^ Upper Right Check



static List<List<(int, int)>> CombinedChecker(List<List<char>> matrix, (int, int) startingPoint, int rowStartingModifier, int colStartingModifier, int rowIncrement, int colIncrement)
{
    var squares = new List<List<(int, int)>>();
    var rowPos = startingPoint.Item1 + rowStartingModifier;
    var colPos = startingPoint.Item2 + colStartingModifier;
    while (rowPos >= 0 && colPos >= 0 && rowPos <= matrix.Count() - 1 && colPos <= matrix[0].Count() - 1)
    {
        var leftPoint = matrix[startingPoint.Item1][colPos];
        var UpperPoint = matrix[rowPos][startingPoint.Item2];
        var crossPoint = matrix[rowPos][colPos];
        if (leftPoint == '#' && leftPoint == UpperPoint && leftPoint == crossPoint &&
            startingPoint != (startingPoint.Item1, colPos) && startingPoint != (rowPos, startingPoint.Item2) && startingPoint != (rowPos, colPos)
            && (startingPoint.Item1, colPos) != (rowPos, startingPoint.Item2) && (startingPoint.Item1, colPos) != (rowPos, colPos)
            && (rowPos, startingPoint.Item2) != (rowPos, colPos))
        {
            squares.Add(new List<(int, int)> { startingPoint, (startingPoint.Item1, colPos), (rowPos, startingPoint.Item2), (rowPos, colPos) });
        }
        rowPos += rowIncrement;
        colPos += colIncrement;
    }

    return squares;
}


// Consider combining all 4 methods into one, and add params for changing the deltas on row and col (+1, -1, +2, -2, etc) and make the while loop bounds check both sides instead of just one

// dotnet run pt1.cs             -> uses input.txt
// dotnet run pt1.cs -- sample   -> uses inputsample.txt
