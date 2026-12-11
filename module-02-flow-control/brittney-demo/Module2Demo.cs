int value1 = 4, value2 = 7;

if (value1 > value2)
{
    Console.WriteLine($"{value1} is greater than {value2}");
}
else
{
    Console.WriteLine($"{value1} is not greater than {value2}");
}

if (value1 <= value2)
{
    Console.WriteLine($"{value1} is less than or equal to {value2}");
}
else
{
    Console.WriteLine($"{value1} is not less than or equal to {value2}");
}

bool studentDiscount = false;

Console.Write("Enter your grade: ");
int grade = int.Parse(Console.ReadLine());

if (grade >= 95)
{
    studentDiscount = true;
    Console.WriteLine("You qualify for our student discount");
}

// if (studentDiscount)
// {
//     Console.WriteLine("You get 15% off your purchase");
// }

// rewrite previous if with conditional operator ( ? : )
Console.WriteLine(studentDiscount ? "You get 15% off your purchase" : "No discount applied.");

// we could have done this without the variables
// do this if you don't need to store the values for later
// if (int.Parse(Console.ReadLine()) >= 95)
// {
//     Console.WriteLine("You qualify for our student discount");
//     Console.WriteLine("You get 15% off your purchase");
// }

int salary = 70000, years = 3;

if (salary >= 50000 && years >= 2)
{
    Console.WriteLine("Qualified");
}
else
{
    Console.WriteLine("Disqualified");
}

Console.Write("""
              1. Addition
              2. Subtraction
              3. Exit
              Choice: 
              """);
              
string choice = Console.ReadLine() ?? "3";

if (choice == "1")
{
    Console.WriteLine($"{value1} + {value2} = {value1 + value2}");
}
else if (choice == "2")
{
    Console.WriteLine($"{value1} - {value2} = {value1 - value2}");
}
else if (choice == "3")
{
    Console.WriteLine("Goodbye!");
}
else
{
    Console.WriteLine("Invalid input...");
}

// rewrite logic as a switch expression
string message = choice switch
{
    "1" => $"{value1} + {value2} = {value1 + value2}",
    "2" => $"{value1} - {value2} = {value1 - value2}",
    "3" => "Goodbye!",
    _ => "Invalid input..."
};

Console.WriteLine(message);

// increased from 4 to 5
value1++; // value1 = value1 + 1;

// increased from 5 to 6, then printed
Console.WriteLine(++value1);

while (value1 > 0)
{
    Console.WriteLine($"The value is: {value1}");
    // must updated loop control variable
    value1--;
}

Console.WriteLine(value1);