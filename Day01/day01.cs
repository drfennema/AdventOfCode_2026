using System.IO;

Console.WriteLine("Advent Of Code 2026 - Day 1 - Dusty Shed");

string baseDir = AppContext.GetData("EntryPointFileDirectoryPath") as string
                 ?? Directory.GetCurrentDirectory();

string inputPath;
inputPath = Path.Combine(baseDir, "example_input.txt");
inputPath = Path.Combine(baseDir, "input.txt");

var inputData = File.ReadAllLines(inputPath);

var IDCounts   = new Dictionary<int, int>();
var HighestIDs = new (int ID, int Count)[3] { (0, int.MinValue), (0, int.MinValue), (0, int.MinValue) };
var LowestIDs  = new (int ID, int Count)[3] { (0, int.MaxValue), (0, int.MaxValue), (0, int.MaxValue) };

foreach (var line in inputData)
{
    var id    = int.Parse(line);

    if (IDCounts.ContainsKey(id))
    {
        IDCounts[id]++;
    }
    else
    {
        IDCounts.Add(id, 1);
    }
}

Console.WriteLine($"Total IDs: {IDCounts.Count}");

// Print out the IDs and their counts
foreach (var kvp in IDCounts)
{
    Console.WriteLine($"ID: {kvp.Key}, Count: {kvp.Value}");
}

// Find the three highest counts and their IDs
foreach (var count in IDCounts)
{
    // work from the lowest to the highest, so not in the highest can be determined with one compare
    // test up to find it's position in the highscore list then mode the rest down
    if (count.Value > HighestIDs[2].Count)
    {
        if (count.Value > HighestIDs[1].Count)
        {
            if (count.Value > HighestIDs[0].Count)
            {
                HighestIDs[2] = HighestIDs[1];
                HighestIDs[1] = HighestIDs[0];
                HighestIDs[0] = (count.Key, count.Value);
            }
            else 
            {
                HighestIDs[2] = HighestIDs[1];
                HighestIDs[1] = (count.Key, count.Value);
            }
        }
        else 
        {
            HighestIDs[2] = (count.Key, count.Value);
        }
    }
}

// Print out the highest IDs and their counts
foreach (var (ID, Count) in HighestIDs)
{
    Console.WriteLine($"Highest ID: {ID}, Count: {Count}");
}

double HighestIDsMultiplied = HighestIDs[0].ID * HighestIDs[1].ID * HighestIDs[2].ID;

// Answer for sample input should be   186276
// Answer for actual input should be 43206436
Console.WriteLine($"Highest ID's Multiplied: {HighestIDsMultiplied}");

// Find the three lowest counts and their IDs
foreach (var count in IDCounts)
{
    // The IDs are in the list lowest on top [0] and highest on the bottom [2]
    // work from the highest (bottom) to the lowest (top), so not in the lowscore list can be determined with one compare
    // test up to find it's position in the lowscore list then move the rest down
    if (count.Value < LowestIDs[2].Count)
    {
        if (count.Value < LowestIDs[1].Count)
        {
            if (count.Value < LowestIDs[0].Count)
            {
                LowestIDs[2] = LowestIDs[1];
                LowestIDs[1] = LowestIDs[0];
                LowestIDs[0] = (count.Key, count.Value);
            }
            else 
            {
                LowestIDs[2] = LowestIDs[1];
                LowestIDs[1] = (count.Key, count.Value);
            }
        }
        else 
        {
            LowestIDs[2] = (count.Key, count.Value);
        }
    }
}

// Print out the lowest IDs and their counts
foreach (var (ID, Count) in LowestIDs)
{
    Console.WriteLine($"Lowest ID: {ID}, Count: {Count}");
}

// Answer for sample input should be 69086280
double LowestIDsMultiplied = LowestIDs[0].ID * LowestIDs[1].ID * LowestIDs[2].ID;

Console.WriteLine($"Lowest ID's Multiplied: {LowestIDsMultiplied}");