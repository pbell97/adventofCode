# Advent of Code 2026 (C#)

Each puzzle part is a single `.cs` file run directly with `dotnet run`. These are .NET file-based apps, so you don't need a project file for each day.

## Requirements

- .NET SDK 10 or newer. File-based apps and the `#:project` directive need it.

## Layout

```
2026/
├── new-day.ps1          # Creates a new day folder from the template
├── sample/
│   └── sampleDay.cs     # Template copied into pt1.cs / pt2.cs
├── Common/              # Shared library referenced by every day
│   ├── Common.csproj
│   ├── Puzzle.cs        # Handles args + input loading
│   └── Utilities.cs     # Parsing helpers
└── 1/
    ├── pt1.cs
    ├── pt2.cs
    ├── input.txt
    └── inputsample.txt
```

## Creating a day

```powershell
cd 2026
.\new-day.ps1 2
```

This creates `2/` containing `pt1.cs`, `pt2.cs`, and empty `input.txt` and `inputsample.txt` files. If the day folder already exists, the script leaves it alone.

## Running a solution

```powershell
cd 2026\2
dotnet run pt1.cs                    # uses input.txt
dotnet run pt1.cs -- sample          # uses inputsample.txt
dotnet run pt1.cs -- sample foo bar  # extra args are passed to PuzzleSolution
```

After `PuzzleSolution` finishes, the total runtime is printed, for example `Runtime: 12.34 ms`. Reading the input file is not included. The runtime is printed even if the solution throws.

The input files are found relative to the `.cs` file, so you can also run a solution from another folder, for example `dotnet run 2\pt1.cs` from `2026`.

## Debugging in VS Code

1. Open the `pt1.cs` or `pt2.cs` you want to debug and set breakpoints.
2. In Run and Debug, choose **Debug Current C#** and press F5.
3. Pick **Sample** or **Real** input, then enter any extra arguments, or leave the box blank for none.

The day and part are taken from the file you have open. The pre-launch task builds that file into `bin/<part>/` inside the day folder, which is git-ignored, and the debugger starts from there.

## Writing a solution

Put your code in `PuzzleSolution`:

```csharp
static void PuzzleSolution(List<string> input, string[] arguments)
{
    // input = lines of input.txt (or inputsample.txt)
    // arguments = any extra command-line args after "sample"
}
```

## Utilities

Every day can use the helpers in `Aoc.Utilities`:

| Method | Description |
| --- | --- |
| `ReadFile(path)` | Returns the lines of a file as a `List<string>` |
| `WriteToFile(lines, path)` | Writes the lines to a file |
| `SplitString(input, delimiter, removeEmpty)` | Splits a string on a delimiter |
| `ExtractNumbers(input)` | Returns every integer in a string, including negatives, as a `List<long>` |
| `ToGrid(lines)` | Converts the lines to a `char[][]` grid |

To add a helper for every day, add it to [Common/Utilities.cs](Common/Utilities.cs).
