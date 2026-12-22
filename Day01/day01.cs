using System.IO;

Console.WriteLine("Advent Of Code 2026 - Day 1 - Dusty Shed");

string inputPath = @"C:\Users\drfen\Repos\AdventOfCode\2026\Day01\example_input.txt";

var inputData = File.ReadAllLines(inputPath);

var IDCounts = new Dictionary<int, int>();
    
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
