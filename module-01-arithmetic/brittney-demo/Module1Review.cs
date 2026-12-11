/*
 * Module 1 Review
 * Brittney Schultz
 * 08/26/2026
*/

// Read the user name and greet them
Console.Write("Enter your name: ");
// var: implied data type, we could have used a specific type (string, int, double, char)
// studentName: variable, we named it
// Console: class, blueprint for how to build something
// ReadLine(): method, a block of code that does something routine & repeatable
var studentName = Console.ReadLine();

// ensure that we read data (Module 2)
// if studentName is empty (null) or blank (""), then assign as "Student" or leave alone
// the long way
// if (string.IsNullOrWhiteSpace(studentName))
// {
//     studentName = "Student";
// }
// else
// {
//     studentName = studentName.Trim();
// }

// condensed, using the ternary operator (conditional operator)
studentName = string.IsNullOrWhiteSpace(studentName) ? "Student" : studentName.Trim();

Console.WriteLine($"Hello, {studentName}! Welcome to C#");

// read values for x and y, convert them from string to int
Console.Write("Enter a value for x: ");
var input = Console.ReadLine();
var x = int.Parse(input);

Console.Write("Enter a value for y: ");
// reuse variable input to read a new line from the user
input = Console.ReadLine();
var y = int.Parse(input);

// print the values and their sum: 2 + 4 = 6
// use the variables, don't hardcode values
// anything in {} is treated like code, not text
Console.WriteLine($"{x} + {y} = {x + y}");
Console.WriteLine($"{x} - {y} = {x - y}");
Console.WriteLine($"{x} * {y} = {x * y}");
Console.WriteLine($"{x} / {y} = {(double) x / y}");
Console.WriteLine($"{x} % {y} = {x % y}");