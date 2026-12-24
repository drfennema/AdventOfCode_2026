using System.Runtime.InteropServices.Swift;

Console.WriteLine("Advent Of Code 2026 - Day 3 - Foggy Forest");

// Test maps with their expected answers:
//   Squares  = axis-aligned squares
//   Diamonds = all squares, axis-aligned and rotated
TestMap[] testMaps =
[
    new("oneSquare2", 1, 1,
@".....
.....
.##..
.##..
....."),

    new("twoSquares1", 2, 2,
@"#..#
.##.
.##.
#..#"),

    new("twoSquares2", 2, 4,
@"#...#..
.......
..#...#
.......
#...#..
.......
..#...#"),

    new("fiveSquares", 5, 6,
@"#.#.#
.....
#.#.#
.....
#.#.#"),

    new("manySquares", 30, 50,
@"#####
#####
#####
#####
#####"),

    new("oneDiamond", 0, 1,
@".#...
....#
.....
#....
...#."),

    new("sixDiamonds", 0, 6,
@"..#....
....#..
.#....#
...#...
#....#.
..#....
....#.."),

    new("manyDiamonds", 91, 196,
@"#######
#######
#######
#######
#######
#######
#######"),
];

foreach (var test in testMaps)
{
    var lines = test.Map.Split(Environment.NewLine);
    var squares  = CountSquares(lines);
    var diamonds = CountDiamonds(lines);
    var squareResult  = squares  == test.ExpectedSquares  ? "OK  " : "FAIL";
    var diamondResult = diamonds == test.ExpectedDiamonds ? "OK  " : "FAIL";
    Console.WriteLine($"{test.Name,-14} squares {squareResult} ({squares}/{test.ExpectedSquares})  diamonds {diamondResult} ({diamonds}/{test.ExpectedDiamonds})");
}


string baseDir = AppContext.GetData("EntryPointFileDirectoryPath") as string
                 ?? Directory.GetCurrentDirectory();

string inputPath;
inputPath = Path.Combine(baseDir, "input.txt");
var inputMap = File.ReadAllLines(inputPath);


var SquareCount = CountSquares(inputMap);
Console.WriteLine($"Square count is {SquareCount}");
// Answer for real input is 329

var DiamondCount = CountDiamonds(inputMap);
Console.WriteLine($"Diamond count is {DiamondCount}");
// Answer for real input is 1622


static int CountDiamonds(string[] map)
{
    var treemap = new Treemap(map, '#');
    int step_x = 0, step_y = 0;
    int DiamondCount = 0;

    // Outer search from topleft to bottom right
    for (int start_y = 0;  start_y < treemap.Height - 1; start_y++)
    {
        //Console.WriteLine($"Investigating row {start_y}");
        for( int start_x = 0; start_x < treemap.Width; start_x++)
        {
            if (!treemap.IsTree(start_x, start_y))
            {
                continue;
            }
            //Console.WriteLine($"Found Start Tree at ({start_x}, {start_y})");

            // foreach start_x/y position of the diamond search for top right corner tree
            for(int next_y = start_y; next_y < treemap.Height; next_y++)
            {
                for (int next_x = start_x + 1; next_x < treemap.Width; next_x++)
                {
                    if (!treemap.IsTree(next_x, next_y))
                    {
                        continue;
                    }
                    step_x = next_x - start_x;
                    step_y = next_y - start_y;
                    //Console.WriteLine($"Found Next Tree at ({next_x}, {next_y}), step is ({step_x}, {step_y})");

                    // Test the other corners
                    if (treemap.IsTree(start_x - step_y, start_y + step_x)
                     && treemap.IsTree(next_x  - step_y, next_y  + step_x))
                    {
                        DiamondCount++;
                        //Console.WriteLine($"Found diamond at ({start_x}, {start_y}) of size ({step_x}, {step_y})");
                    }
                }
            }
        }
    }
    return DiamondCount;
}


// Find squares in the treemap
// Start at the left top corner and work right and down
// From the startpoint
//   search right until a tree is found
//   with the distance traveled check the other expected corners for a tree
//   if all corners contain a tree a square is found
// if the righthand tree is not on the border of the map
//   search right again until a tree is found
//   check again if it is part of square
static int CountSquares(string[] map)
{
    var treemap = new Treemap(map, '#');
    //int x = 0, y = 0;
    int SquareCount = 0;
    int next_x, square_size = 0;

    // for all but the last row
    for (int square_y = 0;  square_y < treemap.Height - 1; square_y++)
    {
        //Console.WriteLine($"Investigating row {square_y}");

        for( int square_x = 0; square_x < treemap.Width; square_x++)
        {
            if (!treemap.IsTree(square_x, square_y))
            {
                continue;
            }
            //Console.WriteLine($"Found Start Tree at ({square_x}, {square_y})");

            next_x = square_x;
            while (treemap.TryFindNextTree(next_x, square_y, out next_x))
            {
                square_size = next_x - square_x + 1;
                //Console.WriteLine($"Next Tree at ({next_x}, {square_y}) => Try square of size {square_size}");
            
                // Test the other corners
                if (treemap.IsTree(square_x, square_y + square_size -1)
                 && treemap.IsTree(next_x,   square_y + square_size -1))
                {
                    SquareCount++;
                    //Console.WriteLine($"Found square at ({square_x}, {square_y}) of size {square_size}");
                }
            }
        }
    }

    return SquareCount;
}


record TestMap(string Name, int ExpectedSquares, int ExpectedDiamonds, string Map);


// Treemap class provides a "virtual" map of trees from the input string
// the map is initialized with the map string and can then be indexed 
// with x and y coordinates like a two dimensional array.
// Treemap also provides the width and height of the map.
class Treemap
{
    private readonly string[] _map;
    private readonly char _tree;
    public int Width { get; }
    public int Height { get; }


    public Treemap(string map, char tree)
    {
        _map   = map.Split(Environment.NewLine);
        _tree  = tree;
        Width  = _map[0].Length;
        Height = _map.Length;
    }

    public Treemap(string[] map, char tree)
    {
        _map = map;
        _tree  = tree;
        Width  = _map[0].Length;
        Height = _map.Length;

    }


    public char this[int x, int y]
    {
        get
        {
            if (y < 0 || y >= Height) { throw new ArgumentOutOfRangeException(nameof(y)); }
            if (x < 0 || x >= Width) { throw new ArgumentOutOfRangeException(nameof(x)); }
            return _map[y][x];
        }
    }


    public bool IsTree(int x, int y)
    {
        if (y < 0 || y >= Height
         || x < 0 || x >= Width)  return false;

        return this[x,y] == _tree;
    }


    public bool TryFindFirstTree(out int x, int y)
    {
        // Find the starting position
        x = 0;
        while (!this.IsTree(x,y))
        {
            x++;
            if (x >= this.Width) { return false; }
        }
        return true;
    }


    public bool TryFindNextTree(int start_x, int start_y, out int next_x)
    {
        next_x = start_x;
        do
        {
            next_x++;
            if (next_x >= this.Width) return false;
        } while (!this.IsTree(next_x, start_y));
        return true;
    }
}