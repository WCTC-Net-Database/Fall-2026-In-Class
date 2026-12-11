var number1 = 1;
var result1 = number1++;

var number2 = 1;
var result2 = ++number2;

Console.WriteLine($"number1: {number1}, number2: {number2}");
Console.WriteLine($"result1: {result1}, result2: {result2}");


int count = 1;
while (count <= 5)
{
    // Increment count with postfix notation
    // Prints count, then increases by 1
    Console.WriteLine($"Iteration #{++count}");
}

for (int i = 1; i <= 5; i++)
{
    // Increment count with prefix notation
    // Increases by 1, then prints count
    Console.WriteLine($"Iteration #{i}");
}

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"i: {i}");
    for (int j = 1; j <= 3; j++)
    {
        if (i == j) break;

        Console.WriteLine($"\tj: {j}");

    }
}


string greeting = "Hello";
char firstChar = greeting[0];
Console.WriteLine($"The first character of '{greeting}' is '{firstChar}'.");
foreach (char c in greeting)
{
    Console.WriteLine($"Character: {c}");
}

while (true)
{
    Console.WriteLine("Enter a number between 1 and 10 (or type 'exit' to quit):");
    var userInput = Console.ReadLine();
    
    // var input = userInput.IsNullOrEmpty() ? "exit" : userInput;
    var input = String.IsNullOrWhiteSpace(userInput) ? "exit" : userInput;

    if (input.ToLower() == "exit")
    {
        Console.WriteLine("Exiting the program.");
        break;
    }
    Console.WriteLine($"You entered: {input}");
}
