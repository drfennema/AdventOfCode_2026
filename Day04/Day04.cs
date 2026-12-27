using System.Reflection.Metadata.Ecma335;

Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Advent Of Code 2026 - Day 4 - Perilous Pier           ====");
Console.WriteLine("===========================================================================\n");


Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Test cases                                            ====");
Console.WriteLine("===========================================================================\n");

TestMap[] Tests =
[
    new("rgbrgbrgbr", 3, "rgb"),
    new("?rv", 2, "vr"),
    new("o??v???y", 5, "o?yv?"),
    new("??bg?v??", 4, "?vbg"),
    new("??b?????", 1, "b"),
    new("???", 1, "?"), // but could be any instruction
    new("r?g", 3, "r?g"),
    new("ovb?r??y", 8, "ovb?r??y"),
    new("b?r?vv", 6, "b?r?vv"),
    new("abcdefghijklm", 13, "abcdefghijklm"),   // aditional test from me
    new("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16, "rrovbrgog?yy?vro") // Test for part 2
];


// Test the code generator
foreach(var test in Tests)
{
    var code = FindInstructions(test.Barcode);
    var Result = code == test.Expected ? "OK  " : "FAIL";
    Console.WriteLine($"Barcode: {test.Barcode}, Result: {Result}, Instructions': '{code}', Expected: {test.Expected}'");
}


// Test the puzzle solver
var ExampleInput =
@"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???";

var Answer = SolvePuzzle(ExampleInput.Split(Environment.NewLine));
Console.WriteLine($"Answer is: {Answer}");


Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle                                      =====");
Console.WriteLine("===========================================================================\n");


// Now do the actual puzzle input
string baseDir = AppContext.GetData("EntryPointFileDirectoryPath") as string
                 ?? Directory.GetCurrentDirectory();

string inputPath;
inputPath = Path.Combine(baseDir, "input.txt");
var Input = File.ReadAllLines(inputPath);

Answer = SolvePuzzle(Input);
Console.WriteLine($"Answer is: {Answer}");
// Answer is 7874


Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle - part 2                             =====");
Console.WriteLine("===========================================================================\n");

inputPath = Path.Combine(baseDir, "input.txt");
var SingleLine = string.Concat(File.ReadAllLines(inputPath));

Console.WriteLine($"Singleline Barcode length is {SingleLine.Length}");
var Code = FindInstructions(SingleLine);
Console.WriteLine($"Instruction (code) length is {Code.Length}");
Console.WriteLine($"Code is: {Code}");
// Answer is 1772




static long SolvePuzzle(string[] Input)
{
    long Sum = 0;
    int Fails = 0;
    foreach(var Barcode in Input)
    {
        var Code = FindInstructions(Barcode);
        Sum += Code.Length;
        if (!IsCodeValid(Code, Barcode))
        {
            //Console.WriteLine($"Barcode: {Barcode}, Code: {Code}, Length; {Code.Length}");
            Fails++;
        }
    }
    Console.WriteLine($"Failed {Fails} times!");
    return Sum;
}


static bool IsCodeValid(string Code, string Barcode)
{
    int repeats = Barcode.Length + Code.Length -1 / Code.Length; // ceiling
    string CheckBarcode = string.Concat(Enumerable.Repeat(Code, repeats))[..Barcode.Length];
    for (var pos = 0; pos < Barcode.Length; pos++)
    {
        if (Barcode[pos] != '?')
        {
            if (CheckBarcode[pos] != Barcode[pos])
            {
                string filler = new(' ', pos);
                Console.WriteLine($"Code fails check at pos: {pos}");
                Console.WriteLine($"Barcode:   {Barcode}");
                Console.WriteLine($"CheckCode: {CheckBarcode}");
                Console.WriteLine($"           {filler}^\n");
                return false;
            }
        }
    }
    return true;
}

static string FindInstructions(string barcode)
{
    // Scan the barcode for instructions used and build an occurencemap
    // Only instructions in the barcode need to be considered for the patern
    var InstructionMap =  new Dictionary<char, List<int>>();
    for (int pos = 0; pos < barcode.Length; pos++)
    {
        char i = barcode[pos];
        if (i == '?') continue;
        {
            if(!InstructionMap.TryGetValue(i, out var positions))
            {
                // If the instruction is not yet in the dictionary add it with an empty positions list
                positions = new List<int>();
                InstructionMap[i] = positions;
            }
            // Add positions to the list
            positions.Add(pos);
        }
    }

    var minCodeLength = InstructionMap.Count;

    // If there are no actual instructions in the barcode (it is all ?)
    // then the code length = 1 and the code = '?'
    if (minCodeLength == 0)
    {
        return "?";
    }

//    Console.WriteLine($"Instructions used: {string.Concat(InstructionMap.Keys)}, Minimum code length: {minCodeLength}");

    for (var CodeLength = minCodeLength; CodeLength <= barcode.Length; CodeLength++)
    {
        if (TryBuildCode(InstructionMap, CodeLength, out char[] Code))
        {
            return new string(Code);
        }
    }

    return string.Empty;
}


static bool TryBuildCode(Dictionary<char, List<int>> InstructionMap, int CodeLength, out char[] Code)
{
    Code = new string('?', CodeLength).ToArray();
    foreach(var (Instruction, Positions) in InstructionMap)
    {
        foreach (var pos in Positions)
        {
            var PosInCode = pos % CodeLength;
            if (Code[PosInCode] == '?')
            {
                Code[PosInCode] = Instruction;
                // Conflict bail out to CodeLength loop
            }
            else if (Code[PosInCode] != Instruction)
            {
                return false;
            }
        }
    }
    return true;
}

record TestMap(string Barcode, int Length, string Expected);


