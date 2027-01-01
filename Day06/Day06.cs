using System.Runtime.CompilerServices;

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

/*
var ResultGrid =
@"4--9--2
|  |  |
1--6--5
|  |  |
3--8--7";

var Answer = "6";
*/

Dictionary<string, CoordinateMap> ExampleWatchList = new()
{
    ["1"] = new(11, 20, null, null),
    ["2"] = new(10, 22, null, null),
    ["3"] = new(12, 20, null, null),
    ["7"] = new(null, null, null, null)
};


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


var GridLayout = LayoutGrid("4", Grid, ExampleWatchList);
Console.WriteLine($"GridLayout[{GridLayout.GetLength(0)}, {GridLayout.GetLength(1)}]");

GetPosition("7", ExampleWatchList);

foreach(var Light in ExampleWatchList)
{
    Console.WriteLine($"Light: {Light.Key}: RealX: {Light.Value.RealX}, RealY: {Light.Value.RealY}, GridRow: {Light.Value.GridRow}, GridColumn: {Light.Value.GridColumn}");
}



Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle                                      =====");
Console.WriteLine("===========================================================================\n");


// For part 2 Place these Lights are at the given position
//   (LightId, RealX, RealY, GridRow, GridColumn)
Dictionary<string, CoordinateMap> WatchList = new()
{
    ["1"]    = new(47, 30, null, null),
    ["2"]    = new(29, 59, null, null),
    ["3"]    = new(56, 35, null, null),
    ["2026"] = new(null, null, null, null)
};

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

GridLayout = LayoutGrid(CornerLights.First(), Grid, WatchList);
GetPosition("2026", WatchList);

foreach(var Light in WatchList)
{
    Console.WriteLine($"Light: {Light.Key}: RealX: {Light.Value.RealX}, RealY: {Light.Value.RealY}, GridRow: {Light.Value.GridRow}, GridColumn: {Light.Value.GridColumn}");
}


// Correct answer:
// Light: 2026: RealX: 46, RealY: 40, GridRow: 14, GridColumn: 14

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
//  The solution for part 2
//=================================================

static string[,] LayoutGrid(string StartLight, Dictionary<string, List<string>> Grid, Dictionary<string, CoordinateMap> WatchList)
{
    int GridSize = (int)Math.Sqrt(Grid.Count);
    var GridLayout = new string[GridSize, GridSize];

    var FirstNeighbors = Grid[StartLight];
    GridLayout[0, 0] = StartLight;
    GridLayout[0, 1] = FirstNeighbors[0];
    GridLayout[1, 0] = FirstNeighbors[1];

    // Check the watchlist
    if (WatchList.TryGetValue(GridLayout[0, 0], out var CoordinateSet))
    {
        CoordinateSet.GridRow = 0;
        CoordinateSet.GridColumn = 0;
    }

    // Check the watchlist
    if (WatchList.TryGetValue(GridLayout[0, 1], out CoordinateSet))
    {
        CoordinateSet.GridRow    = 0;
        CoordinateSet.GridColumn = 1;
    }

    // Check the watchlist
    if (WatchList.TryGetValue(GridLayout[1, 0], out CoordinateSet))
    {
        CoordinateSet.GridRow    = 1;
        CoordinateSet.GridColumn = 0;
    }

    // Fill the top edge
    for(int Column = 2; Column < GridSize; Column++)
    {
        // Get the Neighbors of the StartLight except the Previous Light
        var ThisLight  = GridLayout[0, Column - 1];
        var PrevLight  = GridLayout[0, Column - 2];
        var Neighbors  = Grid[ThisLight].Except([PrevLight]).ToList();

        // There should be exactly 2 neighbors
        if (Neighbors.Count != 2)
            throw new InvalidOperationException($"Expected exactly 2 neighbor of {ThisLight} except {PrevLight} self, found {Neighbors.Count}");

        // Choose the neighbor with the lowest neighbor count (or the first if same)
        var choice = Grid[Neighbors[0]].Count <= Grid[Neighbors[1]].Count ? 0 : 1;

        var NextEdgeLight = Neighbors[choice];
        GridLayout[0, Column] = NextEdgeLight;

        // Check the watchlist
        if (WatchList.TryGetValue(NextEdgeLight, out var coordinates))
        {
            coordinates.GridRow    = 0;
            coordinates.GridColumn = Column;
        }

        if (Grid[NextEdgeLight].Count == 2)
        {
            // We reached the other corner
            break;
        }

        if (Grid[NextEdgeLight].Count != 3)
            throw new InvalidOperationException($"No neighbor of {NextEdgeLight} is an Edge Light");
    }

    // Fill the left Edge
    for(int Row = 2; Row < GridSize; Row++)
    {
        // Get the Neighbors of the StartLight except the Previous Light
        var ThisLight  = GridLayout[Row - 1, 0];
        var PrevLight  = GridLayout[Row - 2, 0];
        var Neighbors  = Grid[ThisLight].Except([PrevLight]).ToList();

        // There should be exactly 2 neighbors
        if (Neighbors.Count != 2)
            throw new InvalidOperationException($"Expected exactly 2 neighbor of {ThisLight} except {PrevLight} self, found {Neighbors.Count}");

        // Choose the neighbor with the lowest neighbor count (or the first if same)
        var choice = Grid[Neighbors[0]].Count <= Grid[Neighbors[1]].Count ? 0 : 1;

        var NextEdgeLight = Neighbors[choice];
        GridLayout[Row, 0] = NextEdgeLight;

        // Check the watchlist
        if (WatchList.TryGetValue(NextEdgeLight, out var coordinates))
        {
            coordinates.GridRow    = Row;
            coordinates.GridColumn = 0;
        }

        if (Grid[NextEdgeLight].Count == 2)
        {
            // We reached the other corner
            break;
        }

        if (Grid[NextEdgeLight].Count != 3)
            throw new InvalidOperationException($"No neighbor of {NextEdgeLight} is an Edge Light");
    }

    // Fill the rest of the Grid
    for(int Row = 1; Row < GridSize; Row++)
    {
        for(int Column = 1; Column < GridSize; Column++)
        {
            // Get the Neighbors of the StartLight except the Previous Light
            var LeftLight  = GridLayout[Row, Column - 1];
            var AboveLight = GridLayout[Row - 1, Column];
            var Intersect  = Grid[LeftLight].Intersect(Grid[AboveLight]).Except([GridLayout[Row - 1, Column - 1]]).ToList();

            // There should be exactly 2 neighbors
            if (Intersect is not [var next])
                throw new InvalidOperationException($"Expected exactly 1 common neighbor of {LeftLight} and {AboveLight}, found {Intersect.Count}");

            GridLayout[Row, Column] = next;

            // Check the watchlist
            if (WatchList.TryGetValue(next, out var coordinates))
            {
                coordinates.GridRow    = Row;
                coordinates.GridColumn = Column;
            }
        }
    }

    return GridLayout;
}



static void GetPosition(string Light, Dictionary<string, CoordinateMap> WatchList)
{
    // The grid has been layed out so RealX and RealY distances correspond to GridRow and GridColumn distances
    // Step 1 is to establish the relation between X,Y and Row, Column
    if (!WatchList.TryGetValue("1", out var Coordinates0) ||
        !WatchList.TryGetValue("2", out var Coordinates1)
    )
    {
        throw new InvalidOperationException($"Expected both LightId's '1' and '2' to be present in the watchList");
    }

    int DeltaX       = Coordinates0.RealX.Value      - Coordinates1.RealX.Value;
    int DeltaY       = Coordinates0.RealY.Value      - Coordinates1.RealY.Value;
    int DeltaRow     = Coordinates0.GridRow.Value    - Coordinates1.GridRow.Value;
    int DeltaColumn  = Coordinates0.GridColumn.Value - Coordinates1.GridColumn.Value;

    // Are the axis alligned?
    bool RowIsX = Math.Abs(DeltaX) == Math.Abs(DeltaRow);

    // Now calculate the real position of the given LightId
    if (!WatchList.TryGetValue(Light, out var TargetCoordinates))
    {
        throw new InvalidOperationException($"Expected both LightId '{Light}' to be present in the watchList");
    }

    // Recalculate the Grid distances
    int TargetDeltaRow    = Coordinates0.GridRow.Value    - TargetCoordinates.GridRow.Value;
    int TargetDeltaColumn = Coordinates0.GridColumn.Value - TargetCoordinates.GridColumn.Value;
    
    if (RowIsX)
    {
        // Any of the axis flipped?
        int FlipX = (DeltaX + DeltaRow)    == 0 ? -1 : 1;
        int FlipY = (DeltaY + DeltaColumn) == 0 ? -1 : 1;
        TargetCoordinates.RealX = Coordinates0.RealX - (TargetDeltaRow    * FlipX);
        TargetCoordinates.RealY = Coordinates0.RealY - (TargetDeltaColumn * FlipY);
    }
    else
    {
        int FlipX = (DeltaX + DeltaColumn) == 0 ? -1 : 1;
        int FlipY = (DeltaY + DeltaRow)    == 0 ? -1 : 1;
        TargetCoordinates.RealX = Coordinates0.RealX - (TargetDeltaColumn * FlipX);
        TargetCoordinates.RealY = Coordinates0.RealY - (TargetDeltaRow    * FlipY);
    }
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


record CoordinateMap(int? RealX, int? RealY, int? GridRow, int? GridColumn)
{
    public int? RealX { get; set; } = RealX;
    public int? RealY { get; set; } = RealY;
    public int? GridRow { get; set; } = GridRow;
    public int? GridColumn { get; set; } = GridColumn;
}
