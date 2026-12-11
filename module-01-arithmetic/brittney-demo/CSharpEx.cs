/*
 * Introductory C# demo
 *
 * Covers: comments, variables, types, input/output, conditionals,
 * loops, functions, lists, and dictionaries.
 */

Console.Write("Enter your name: ");
var studentName = Console.ReadLine();
studentName = string.IsNullOrWhiteSpace(studentName) ? "Student" : studentName.Trim();
Console.WriteLine($"Hello, {studentName}! Welcome to C#.\n");

var x = GetNumber("X");
var y = GetNumber("Y");

Console.WriteLine($"x = {x}, y = {y}, x + y = {x + y}");

if (x % y == 0)
    Console.WriteLine($"{x} is divisible by {y}");
else
    Console.WriteLine($"{x} is not divisible by {y}");

Console.WriteLine("\nCounting from 1 to 5:");

for (var i = 1; i <= 5; i++)
{
    Console.Write(i + " ");
}

Console.WriteLine();
return;

int GetNumber(string valueName)
{
    Console.Write($"Enter a value for {valueName}: ");
    return int.Parse(Console.ReadLine() ?? "");
}