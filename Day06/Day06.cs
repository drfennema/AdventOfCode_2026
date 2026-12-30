Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Advent Of Code 2026 - Day 6 - Obscured Airfield       ====");
Console.WriteLine("===========================================================================\n");


Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Test  Example                                         ====");
Console.WriteLine("===========================================================================\n");

// Large square grid of lights
// each light connected orthogonally (not diagonally) adjacent lights by wires.

// Instructions
// <From LightId>-<To LightId>(,<To LightId>)*
var Instructions = 
@"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3";

var ResultGrid =
@"4--9--2
|  |  |
1--6--5
|  |  |
3--8--7";

var Answer = "6";


var Grid = BuildGridMap(Instructions.Split(Environment.NewLine));
Console.WriteLine($"Grid contains {Grid.Count} Lights");

ShowGrid(Grid);

// If the lights are arranged in a square grid
// then each light has either
//   2 connections => corners
//   3 connections => edges
//   4 connections => midpoints
CheckGrid(Grid);

// Find a corner
var CornerLights = FindCorners(Grid);
var StartLight = CornerLights.First();
FindCenter2(CornerLights.First(), Grid);
// Answer 6



Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle                                      =====");
Console.WriteLine("===========================================================================\n");

// Now do the actual puzzle input
string baseDir = AppContext.GetData("EntryPointFileDirectoryPath") as string
                 ?? Directory.GetCurrentDirectory();
string inputPath = Path.Combine(baseDir, "input.txt");
var Input = File.ReadAllLines(inputPath);

Grid = BuildGridMap(Input);
Console.WriteLine($"Grid contains {Grid.Count} Lights");

CheckGrid(Grid);

CornerLights = FindCorners(Grid);
StartLight = CornerLights.First();
// Find a corner
// With the two connections find the light that both connect to
// This light is diagonaly one step further
// Repeat until in the middle sqrt(Lights)/2 + 1 steps
FindCenter2(CornerLights.First(), Grid);
// Correct answer is: 1196



Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle - Part 2                             =====");
Console.WriteLine("===========================================================================\n");


//=================================================
//  The solution for part 1
//=================================================

static string FindCenter2(string StartLight, Dictionary<string, List<string>> Grid)
{
    // With the two connections find the light that both connect to
    // This light is diagonaly one step further
    // Repeat until in the middle sqrt(Lights)/2 steps

    int StepsToCenter = (int)Math.Sqrt(Grid.Count) / 2;

    var Neighbors    = Grid[StartLight];

    for(var Steps = 0; Steps < StepsToCenter; Steps++)
    {
        var Neighbor1     = Neighbors[0];
        var Neighbor2     = Neighbors[1];
        var NextNeighbor1 = Grid[Neighbor1];
        var NextNeighbor2 = Grid[Neighbor2];

        var IntersectionLights = NextNeighbor1.Intersect(NextNeighbor2).Where(l => l != StartLight).ToList();
        if (IntersectionLights is not [var next])
            throw new InvalidOperationException($"Expected exactly 1 common neighbor of {Neighbor1} and {Neighbor2}, found {IntersectionLights.Count}");

        StartLight = next;
        Neighbors = Grid[StartLight].Except([Neighbor1, Neighbor2]).ToList();
        Console.WriteLine($"Next diagonal Light is {StartLight}");
    }

    Console.WriteLine($"Center Light is {StartLight}");
    return StartLight;
}


//=================================================
//  Supporting functions
//=================================================

static Dictionary<string, List<string>> BuildGridMap(string[] Instructions)
{
    var Grid = new Dictionary<string, List<string>>();
    foreach(string Instruction in Instructions)
    {
        var parts = Instruction.Split('-', 2);
        var Light = parts[0];
        var Connections = parts[1].Split(',');

        if (!Grid.TryAdd(Light, [.. Connections]))
        {
            Grid[Light].AddRange(Connections);
        }
        
        foreach(var Connection in Connections)
        {
            if (!Grid.TryAdd(Connection, [Light]) )
            {
                Grid[Connection].Add(Light);
            }
        }
    }
    return Grid;
}



static void CheckGrid(Dictionary<string, List<string>> Grid)
{
    int CornerLights = 0, EdgeLights = 0, MidLights =0, ErrorLights = 0;
    int GridSize = (int)Math.Sqrt(Grid.Count);

    foreach(var light in Grid)
    {
        switch(light.Value.Count)
        {
            case 2: CornerLights++; break;
            case 3: EdgeLights++; break;
            case 4: MidLights++; break;
            default: ErrorLights++; break;
        };
    }
    var Check = CornerLights == 4 ? "OK" : "FAIL";
    Console.WriteLine($"Number of CornerLights {CornerLights}: {Check}");

    Check = EdgeLights == ((GridSize - 2) * 4) ? "OK" : "FAIL";
    Console.WriteLine($"Number of EdgeLights {EdgeLights}: {Check}");

    Check = MidLights == ((GridSize - 2) * (GridSize - 2)) ? "OK" : "FAIL";
    Console.WriteLine($"Number of MidLights {MidLights}: {Check}");

    Check = ErrorLights == 0 ? "NO" : ErrorLights.ToString();
    Console.WriteLine($"There were {Check} ErrorLights");
}



static void ShowGrid(Dictionary<string, List<string>> Grid)
{
    foreach(var light in Grid)
    {
        var LightType = light.Value.Count switch 
        {
            2 => "CornerLight",
            3 => "EdgeLight",
            4 => "MidLight",
            _ => "This should not happen!"
        };
        Console.WriteLine($"Light {light.Key} is {LightType} because it has {light.Value.Count} connections");
    }
}



static HashSet<string> FindCorners(Dictionary<string, List<string>> Grid)
{
    // Showing the grid, marking the corners
    var CornerLights = new HashSet<string>();

    foreach(var light in Grid)
    {
        if ( light.Value.Count == 2) 
        {
            CornerLights.Add(light.Key);
        }

    }
    return CornerLights;
}



//=================================================
//  Unused first attempt
//=================================================

static string FindCenter(string StartLight, Dictionary<string, List<string>> Grid)
{
    int StepsToCenter = (int)Math.Sqrt(Grid.Count) / 2;

    return InnerFindCenter(StartLight, Grid, StepsToCenter, 0);

    static string InnerFindCenter(string StartLight, Dictionary<string, List<string>> Grid, int MaxSteps, int StepCount)
    {
        var Step1Lights = Grid[StartLight];
        Console.WriteLine($"Step {StepCount} of max {MaxSteps}");

        // Which light is in both sets not being the start light
        if (!TryMoveDiagonal(StartLight, Grid[Step1Lights[0]], Grid[Step1Lights[1]], out string NextLight))
        {
            Console.WriteLine($"Could not move further from {StartLight}");
            return StartLight;
        }
        Console.WriteLine($"Next diagonal Light is {NextLight}");

        if (StepCount < MaxSteps)
        {
            return InnerFindCenter(NextLight, Grid, MaxSteps, StepCount + 1);
        }
        else
        {
            return NextLight;
        }
    }
}



static bool TryMoveDiagonal(string StartLight, List<string> Edge1Lights, List<string> Edge2Lights, out string DiagonalLight)
{
    DiagonalLight = string.Empty;

    foreach(var Edge1Light in Edge1Lights)
    {
        if (Edge1Light != StartLight)
        {
            foreach(var Edge2Light in Edge2Lights)
            {
                if (Edge1Light == Edge2Light)
                {
                    DiagonalLight = Edge1Light;
                    return true;
                }
            }
        }
    }

    DiagonalLight = string.Empty;
    return false;
}
