Console.WriteLine("Math is fun!");

var x = 5;
var y = 10;

var x1 = "5";
var y1 = "10";

var sum = x + y;

var x2 = 10.5;
int y2 = 2;

Console.WriteLine("x + y = {x + y}");
Console.WriteLine($"x + y = {x + y}");
Console.WriteLine($"sum of x + y = {sum}");
Console.WriteLine("x + y = " + sum);
Console.WriteLine(x + y);
Console.WriteLine(x1 + y1);

Console.WriteLine($"x2 / y2 = {x2 / y2}");


double z = 10.5;
int a = (int)z;

Console.WriteLine($"z = {z}, a = {a}");

// variable
// - value
int? m = null;
// - reference
string s = null;

Console.WriteLine("Enter number 1: ");
var input1 = int.Parse(Console.ReadLine());
Console.WriteLine("Enter number 2: ");
var input2 = int.Parse(Console.ReadLine());

Console.WriteLine($"input1 + input2 = {input1 + input2}");