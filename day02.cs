using System;
using System.Text;

Console.WriteLine("Advent Of Code 2026 - Day 2 - Fulminating Farmland");

var pattern = new char[] { 'r', 'o', 'y', 'g', 'b', 'v' };

var program = "roygbv";  // distance = 11
//program = "vbgyor";  // distance = 30
//program = "vvvvvv";  // distance = 35
program = "vobbovyoybbvvryoyovbbrrbvvbbbyvyrboybyoovbybvbbborroovvvbvoyvovoybyybooybyyovvbbyoyroyobryryryyobovbbvyoyyyovorooyorbyobybrovbovoryrybbvvvbrbyoboyrroyybyrbvoorbovvbbryyoobovrobovrbyyyyvbrorryyorroryoyroobrvoyrbrybobbbbrvrrbbvrvvvorrvrovbrrbbrovvyrbovborbrrorybrvrvroyyboobroroorbovrvbrbvvbbooryoyryyvoobrboybvyyrbvyyyobvborvroovyyrybbrrbvobbbbrvrbroybbyyoybvboooobrovrorybovbbyybvvybrrbrbvyrrboboyroyoyybybrbyyrvroyrbrbovbbbbvoyoyrrrybbybbbbybbrrorbobooyoyryybbobobbbbrbbyyvbybrrovybvbrobybbyrvyobyyvrobybroboobrrbyobbvbvbrorvovyobvvovorvbovoroboboyyrobbrvvrbvbovyyoyvboobryyoorboyooybybyoroybobvyorybbrrboboobvobvrrybyvvobrybrrrbbybbyybbvborbbvbbbbvrybbvbrovyvyybroooyoyyrrvoybobybyyobbyvvobobbyyrbbrbvyrbyybboobvrbovyovvboyboyoybboyrvooorboobbboybvyrorryovrbyborrroorrvryyobyyoorvrbyvvyvbovvobvbrryyyybbrbrrybyvrbvrrrryoybrrrbyyvorybrryyobvbbvryryyroyrroooybrybbroovryovbyobybbbbboyrbovyrbrrbryrryrorbbrobbybyobvoybybvbrbyyyyryboobvyyvyy";

Console.WriteLine($"Program: {program}");
Console.WriteLine($"Waypoint on starting position is: {pattern[0]}");

long distance = 0;
// Answer for the real input 3368

distance = Part1_Solution1(program, pattern);
Console.WriteLine($"Distance: {distance}");

distance = Part1_Solution2(program, pattern);
Console.WriteLine($"Distance: {distance}");

// Test the Part2 implementation
// Should print rrbbyy
Console.WriteLine($"New program: {Part2_Solution1("rybryb", pattern)}");
// Should print rvvvbg
Console.WriteLine($"New program: {Part2_Solution1("vrvbvg", pattern)}");
// Should result in distance 55
Console.WriteLine($"New program: {Part2_Solution1("groovyyoyo", pattern)}");
// Should result in distance 103
Console.WriteLine($"New program: {Part2_Solution1("roygbvroygbvroygbv", pattern)}");

// Should result in distance 5629
Console.WriteLine($"New program: {Part2_Solution1(program, pattern)}");


static long Part1_Solution1(string program, char[] pattern)
{
    // Find the next waypoint in the pattern based on the instruction
    // Use the base pattern counting wrap around to find the next waypoint in the pattern based on the instruction
    // Robot is at pos 0 so testing starts at pos 1
    int wraps = 0;
    var pos = 0;
    foreach (var instruction in program)
    {
        // Find the next waypoint in the pattern based on the instruction
        do 
        {
            // Move to the next position in the pattern array, wrapping around if necessary and counting the wraps
            if (++pos >= pattern.Length)
            {
                pos = 0;
                wraps++;
            }
        }
        while (pattern[pos] != instruction);

        //Console.WriteLine($"Instruction: {instruction}, Wraps: {wraps}, Position: {pos}, Waypoint: {pattern[pos]}");
    }
    return pos + (wraps * pattern.Length);
}



static long Part1_Solution2(string program, char[] pattern)
{
    // Do the above again with the virtual waypoints map
    var pos = 0;
    var waypoints = new Waypoints(pattern);

    foreach (var instruction in program)
    {
        // Find the next waypoint in the pattern based on the instruction
        do
        { 
        }
        while (waypoints[++pos] != instruction);

        //Console.WriteLine($"Instruction: {instruction}, Wraps: {wraps}, Position: {pos}, Waypoint: {waypoints[pos]}");
    }
    return pos;
}



static string Part2_Solution1(string program, char[] pattern)
{
    // Count occurence per instruction in the program
    var instructionCounts = new Dictionary<char, int>();
    foreach (var instruction in program)
    {
        if (instructionCounts.ContainsKey(instruction))
        {
            instructionCounts[instruction]++;
        }
        else
        {
            instructionCounts.Add(instruction, 1);
        }
    }

    // Print out the instruction counts
    foreach (var kvp in instructionCounts)
    {
        Console.WriteLine($"Instruction: {kvp.Key}, Count: {kvp.Value}");
    }

    var waypoints = new Waypoints(pattern);
    var newProgram = new StringBuilder();

    long pos, nextPos = 0;
    do {
        pos = nextPos;
        // For the current position find which instruction that moves the furthest is available
        // Start checking for an instruction that moves a complete patern length 
        // if no more instructions of that type are available, decrement the step and check again
        // until an instruction is found that is available
        for (int step = waypoints.PatternLength; step > 0; step--)
        {
            var instruction = waypoints[pos + step];
            if (instructionCounts.ContainsKey(instruction) && instructionCounts[instruction] > 0)
            {
                // Use this instruction and decrement the count
                instructionCounts[instruction]--;
                nextPos = pos + step;
                newProgram.Append(instruction);
                //Console.WriteLine($"Found instruction: {instruction}, Step: {step}, next Position: {nextPos}");
                break;  // Found an instruction, break out of the loop and start again from the new position
            }
        }
    }
    while (nextPos > pos);

    Console.WriteLine($"Final position: {nextPos}, Program length: {newProgram.Length}");
    return newProgram.ToString();
}



// Waypoints class acts as a virtual (unlimited) map of the repeated patern
// it is initialized with the patern
// it can be indexed with a position to get the waypoint at that position
class Waypoints(char[] pattern)
{
    public int PatternLength => pattern.Length;
    
    public char this[long index]
    {
        get
        {
            // Wrap the index around the pattern length to get the correct waypoint
            return pattern[index % pattern.Length];
        }
    }
}