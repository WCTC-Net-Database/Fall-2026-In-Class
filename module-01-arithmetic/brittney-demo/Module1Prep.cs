Console.WriteLine("Hello, World!");

var countStudents = 10;
int studentID = 12345;
const double INTEREST_RATE = 0.068;
int countDesks = 24;

Console.WriteLine($"Each of the {countStudents} can have {(double) countDesks / countStudents} desks.");

string college = "Waukesha County Technical College";
Console.WriteLine($"{college} has {college.Length} characters");
Console.WriteLine($"The second to last letter is: {college[^2]}");
Console.WriteLine($"The second to last word is: {college.Split(" ")[^2]}");


Console.WriteLine($"Interest Rate: {INTEREST_RATE:P1}");
Console.WriteLine($"Interest Rate: {INTEREST_RATE:00000.00%}");

double amount = 1205.0491;
Console.WriteLine($"Total: {amount:C2}");
Console.WriteLine($"Total: {amount:N1}");
Console.WriteLine($"Total: {amount:F}");
Console.WriteLine($"Total: {amount:P0}");
Console.WriteLine($"Total: {(int) amount:D6}");

Console.WriteLine($"""
                  
                  Total: {amount:C2}
                  Total: {amount:N1}
                  Total: {amount:F} 
                  Total: {amount:P0}
                  Total: {(int) amount:D6}
                  """);
                  
Console.Write("\nEnter your name: ");
var studentName = Console.ReadLine() ?? "Unknown";

Console.WriteLine($"Hello, {studentName}");
Console.WriteLine($"Your name has {studentName.Length} characters");
Console.WriteLine($"The third letter of your name is: {studentName[2]}");
Console.WriteLine($"The last letter of your name is: {studentName[^1]}");

Console.Write("Enter your GPA: ");
var studentGPA = double.Parse(Console.ReadLine() ?? "0");

Console.WriteLine($"{studentName} has a GPA of {studentGPA:N}");