using System.Reflection;

Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Advent Of Code 2026 - Day 5 - Rhythmic Factory        ====");
Console.WriteLine("===========================================================================\n");



Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Test single Button presses                            ====");
Console.WriteLine("===========================================================================\n");


Test[] Tests =
[
    new(0, "[3]", 3),
    new(0, "[*11]", 0),
    new(123, "[*11]", 1353),
    new(118, "[/7]", 16),
    new(16, "[/7]", 2),
    new(101, "[1->8]", 808),
    new(123, "[oct]", 173),
    new(173, "[oct]", 255),
    new(26, "[bksp]", 2),
    new(2, "[bksp]", 0)
];


string value;
foreach(var test in Tests)
{
    value = PressButton(test.Startvalue.ToString(), test.Button);
    var Result = value == test.ExpectedResult.ToString() ? "OK  " : "FAIL";
    Console.WriteLine($"Startvalue: {test.Startvalue}, Button: {test.Button}, Resultvalue: {value}, Testresult: '{Result}', Expectedvalue: {test.ExpectedResult}'");
}



Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             Test single Button press combinations                 ====");
Console.WriteLine("===========================================================================\n");

Test[] CombiTests =
[
    //new(0, "", 0), //  no buttons pushed
    new(0, "[9][oct][bksp]", 1),
    new(0, "[9][/2][/2]", 2),
    new(0, "[9][/2]", 4),
    new(0, "[9][oct][/2]", 5),
    new(0, "[9][*9][bksp]", 8),
    new(0, "[9]", 9),
    new(0, "[9][oct]", 11),
    new(0, "[9][oct][oct]", 13),
    new(0, "[9][/2][*9]", 36),
    new(0, "[9][*9][/2]", 40),
    new(0, "[9][9][/2]", 49),
    new(0, "[9][*9]", 81),
    new(0, "[9][*9][1->9]", 89),
    new(0, "[9][9]", 99),
    new(0, "[9][oct][9]", 119),
    new(0, "[9][*9][oct]", 121),
    new(0, "[9][9][oct]", 143),
    new(0, "[9][*9][*9]", 729),
    new(0, "[9][*9][9]", 819),
    new(0, "[9][9][*9]", 891),
    new(0, "[9][9][9]", 999)
];


foreach(var test in CombiTests)
{
    value = test.Startvalue.ToString();
    foreach(var button in test.Button.Replace("][", "],[").Split(','))
    {
        value = PressButton(value, button);
    }
    var Result = value == test.ExpectedResult.ToString() ? "OK  " : "FAIL";
    Console.WriteLine($"Startvalue: {test.Startvalue}, Button: {test.Button}, Resultvalue: {value}, Testresult: '{Result}', Expectedvalue: {test.ExpectedResult}'");
}



Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle - part 1                             =====");
Console.WriteLine("===========================================================================\n");


// 1 out 9 => 9
// 2 out 9 => 72
// 3 out 9 => 504
// Total 585 permutations works for now, could explode in part 2 :-(
var input = "[*5] [6] [0->9] [/3] [1->9] [bksp] [oct] [*6] [7]";

// Transform input into indexable array
var inputMap  = input.Replace("] [", "],[").Split(',');
var outputMap = new List<string>();
// Try all permutation s of 1, 2 and 3 button presses

for(var i1 = 0; i1 < inputMap.Length; i1++)
{
    // Permutations of 1
    value = PressButton("0", inputMap[i1]);
    if (!outputMap.Contains(value))
    {
        outputMap.Add(value);
    }

    for(var i2 = 0; i2 < inputMap.Length; i2++)
    {
        // Permutations of 2
        value = PressButton("0", inputMap[i1]);
        value = PressButton(value, inputMap[i2]);
        if (!outputMap.Contains(value))
        {
            outputMap.Add(value);
        }

        for(var i3 = 0; i3 < inputMap.Length; i3++)
        {
            // Permutations of 3
            value = PressButton("0", inputMap[i1]);
            value = PressButton(value, inputMap[i2]);
            value = PressButton(value, inputMap[i3]);
            if (!outputMap.Contains(value))
            {
                outputMap.Add(value);
            }
        }
    }
}

Console.WriteLine($"Number of values found: {outputMap.Count}");

long sum = 0;
foreach(var val in outputMap)
{
    sum += long.Parse(val);
}
Console.WriteLine($"Sum of values found: {sum}");
// Correct answer is: 23691


Console.WriteLine("\n===========================================================================");
Console.WriteLine("====             The real puzzle - part 2                             =====");
Console.WriteLine("===========================================================================\n");

// 1 out 9 => 9
// 2 out 9 => 72
// 3 out 9 => 504
// Total 585 permutations works for now, could explode in part 2 :-(
// 4 out 9 => 3024
// 5 out 9 => 15120
// 6 out 9 => 60480
// 7 out 9 => 181440
// 8 out 9 => 362880
// 9 out 9 => 362880
// Total of 986409 should be do-able :-)
// But paret 2 does not specify a max sequence length! so could be much bigger :-( 


// Create a results HashSet 
var ResultSet = new HashSet<string>();

// And a work queue
var WorkQueue = new Queue<string>();

// Create the buttonMap (again)
var ButtonMap  = input.Replace("] [", "],[").Split(',');

// seed the work queue with the start value
WorkQueue.Enqueue("0");

// Now loop over the resultMap until every value is processed
while(WorkQueue.TryDequeue(out var StartValue))
{
    // With value process every button, if it produces a new not seen value
    // add it to both the result and the queue
    for(var b = 0; b < ButtonMap.Length; b++)
    {
        var NewValue = PressButtonLimited(StartValue, ButtonMap[b]);
        if (NewValue != StartValue)
        {
            if (ResultSet.Add(NewValue))
            {
                WorkQueue.Enqueue(NewValue);
            }
        }
    }
}


Console.WriteLine($"Number of values found: {ResultSet.Count}");

sum = 0;
foreach(var val in ResultSet)
{
    sum += long.Parse(val);
}
Console.WriteLine($"Sum of values found: {sum}");
// Correct answer is: 41317490




// Max 4 digit wrapper for part 2
static string PressButtonLimited(string value, string button)
{
    var newValue = PressButton(value, button);
    if (newValue.Length > 4) { return value; } else { return newValue; }
}


static string PressButton(string value, string button)
    {
        var b = button.Trim('[', ']');
        switch(b[0])
        {
            case 'b': //bksp
                if (value.Length == 1) return "0";
                else return value[0..^1];
            case 'o': // oct
                return Convert.ToString(long.Parse(value), 8);
            case '*':
                return (long.Parse(value) * long.Parse(b[1..])).ToString();
            case '/':
                return (long.Parse(value) / long.Parse(b[1..])).ToString();
            case char digit1 and >= '0' and <= '9':
                var i = b.IndexOf("->");
                if (i >= 0)
                {
                    if (char.IsDigit(b[i + 2]))
                    {
                        var digit2 = b[i + 2];
                        return value.Replace(digit1, digit2);
                    }
                    else throw new FormatException($"Expected a digit at position {i + 2} in button '{b}', got '{b[i + 2]}'");
                }
                else
                {
                    if (long.Parse(value) == 0) return digit1.ToString();
                    else return value + digit1;
                }
            default:
                throw new FormatException($"Failed to parse Button '{button}'");
        };
    }



record Test(int Startvalue, string Button, int ExpectedResult);
