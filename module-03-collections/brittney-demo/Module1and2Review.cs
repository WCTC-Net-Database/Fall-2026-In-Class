// Review

/*
    Ask the user if they want to run the program
    Print a menu
    Read in an option
    Perform a task
    Ask the user if they want to run the program again
*/

// we have the user enter run to start
// 'run' is our sentinel
Console.Write("Enter 'run' to begin: ");

// we store text data as a string
var run = Console.ReadLine();

// loop to keep running the program as long as the user wants to
while (run.ToLower() == "run")
{
    // New lines
    // option 1: use \n
    // Console.WriteLine("1. Addition\n2. Subtraction\n");

    // option 2: use individual Console.WriteLine() calls
    // Console.WriteLine("1. Addition");
    // Console.WriteLine("2. Subtraction");
    
    // option 3. use a multi-line string
    // print a menu
    Console.Write("""
                  1. Addition
                  2. Subtraction
                  3. Multiplication
                  4. Exit
                  Option: 
                  """);

    int option;
    
    // input validation: ensure that we read a number
    while (!int.TryParse(Console.ReadLine(), out option))
    {
        // if I get here, then we have text
        Console.WriteLine("Invalid option.");
        
        Console.Write("""
                      1. Addition
                      2. Subtraction
                      3. Multiplication
                      4. Exit
                      Option: 
                      """);
    }
    
    // we have a number
    if (option >= 1 && option <= 3)
    {
        int first, second;

        // prompt for first number and store it
        // TryParse stores a zero if the input cannot be parsed
        Console.Write("Enter your first number: ");
        int.TryParse(Console.ReadLine(), out first);
        
        Console.Write("Enter your second number: ");
        int.TryParse(Console.ReadLine(), out second);

        if (option == 1)
        {
            Console.WriteLine($"{first} + {second} = {first + second}");
        } else if (option == 2)
        {
            Console.WriteLine($"{first} - {second} = {first - second}");
        }
        else
        {
            // it's option 3
            Console.WriteLine($"{first} * {second} = {first * second}");
        }
    }

    // if they intentionally do not want to leave, prompt to re-run
    if (option != 4)
    {
        Console.Write("Enter 'run' to run application again: ");
        run = Console.ReadLine() ?? "";
    }
}

Console.WriteLine("Closing application...");