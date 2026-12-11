/*
 * Brittney Schultz
 * Intro to C#, Module 1 Day 1 Demo
 * 08/19/2026
 */

// comments are ignored by the compiler, meant for documentation
Console.WriteLine("Hello, World!");

var countStudents = 10;

// cw + Tab
Console.WriteLine(countStudents);
// string concatenation with the + operator
Console.WriteLine("Count of Students: " + countStudents + ". It's the same as 5 + 5 = " + (5 + 5) + ".");
// string interpolation: formatting strings
// allows you to put executable code inside {}
Console.WriteLine($"Count of Students: {countStudents}. It's the same as 5 + 5 = {5 + 5}.");

int studentID = 12345;
const double INTEREST_RATE = 0.068;
int countDesks = 24;
// if performing division with int variables, you have to cast one operand as a double
double studentDesks = countDesks / (double) countStudents;

Console.WriteLine($"Each of the {countStudents} students can have {(double) countDesks / countStudents} desks.");
Console.WriteLine($"Each of the {countStudents} students can have {studentDesks} desks.");

// single quotes for character data
char grade = 'A';

Console.WriteLine(grade);

// string holds onto a string of text in double quotes
string college = "Waukesha County Technical College";
// .Length will give us the size of the string, or number of characters
// .Length is a property, so no ()
Console.WriteLine($"{college} has {college.Length} characters.");
// [] can be used to isolate a single character in a string
// use an index, or value that represents a location of a character (0-based)
Console.WriteLine($"The first letter in {college} is {college[0]}");
// to move backwards, use the ^ symbol (1-based)
Console.WriteLine($"The last letter in {college} is {college[^1]}");
// use .Split() to get a string[]
Console.WriteLine($"The second to last word is {college.Split(" ")[^2]}");

// format your output in a formatted string
Console.WriteLine($"Interest Rate: {INTEREST_RATE:P1}");

double total = 1205.0491;
Console.WriteLine("Total: " + total);
Console.WriteLine($"Total: {total}\n\n");
Console.WriteLine($"Total: {total:C2}");
Console.WriteLine($"Total: {total:N1}");
Console.WriteLine($"Total: {total:F}");

string quote = """
               Good morning!
                    Here is another sentence!
                And another!
               """;

Console.WriteLine(quote);

Console.Write("Enter your name: ");

// ?? will assign a value if we read a null value from the console
var studentName = Console.ReadLine() ?? "Student";

Console.WriteLine($"Hello, {studentName}");
Console.WriteLine($"Your name has {studentName.Length} characters");

Console.Write("Enter your GPA: ");
// to store the console text as a number, use the .Parse() method
// each data type has a .Parse()
double studentGPA = double.Parse(Console.ReadLine() ?? "0");

Console.WriteLine($"{studentName} has a GPA of {studentGPA}");