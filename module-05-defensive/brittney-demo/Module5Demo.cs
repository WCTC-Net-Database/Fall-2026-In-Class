ExceptionHandling();

void BasicInputValidation()
{
    // Defends against null
    // Will break if the user enters something we cannot parse as int
    // Exception output tells the user too much about our program structure
    Console.Write("Enter a number: ");

    int value = int.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine($"You entered {value}");
}

void BetterInputValidation()
{
    // Defends against nulls and empty string
    // Ensure that we do not move forward with an empty string
    string name = "";

    while (name == "")
    {
        Console.Write("Enter a name: ");
        name = (Console.ReadLine() ?? "").Trim();
    }

}

void BestInputValidation()
{
    // Defends against nulls, invalid input, and out of bounds
    // Ensure the code doesn't break when we cannot parse into int
    Console.Write("Enter your age: ");

    string input = Console.ReadLine() ?? "";
    int age;

    while (!int.TryParse(input, out age) || age < 0 || age > 120)
    {
        Console.WriteLine("Enter a whole number from 0 to 120.");
        input = Console.ReadLine() ?? "";
    }

    Console.WriteLine($"Your age is {age}");
}

void BasicUpgradedWithTryCatch()
{
    // Declare variable outside try if needed in catch or after try
    int value;

    try
    {
        Console.Write("Enter a number: ");

        value = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine($"You entered {value}");
    }
    catch (FormatException ex)
    {
        // If exception is thrown, we can control the messaging and input defaults
        Console.WriteLine(ex.Message);
        Console.WriteLine("Non-numeric data entered. Defaulting to 0.\n");
        value = 0;
    }
}

void ExceptionHandling()
{
    Player player1 = new()
    {
        Name = "Lexa"
    };
    Console.WriteLine("Welcome Player 1: Lexa");
    while (true)
    {
        try
        {
            // This try is for setting the level
            int level;
            Console.Write($"Enter {player1.Name}'s level: ");

            string input = Console.ReadLine() ?? "";

            while (!int.TryParse(input, out level))
            {
                Console.WriteLine("Please enter whole number.");
                Console.Write($"Enter {player1.Name}'s level: ");
                input = Console.ReadLine() ?? "";
            }

            player1.SetLevel(level);
            break;
        }
        catch (FormatException)
        {
            Console.WriteLine("Unable to set level.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    while (true)
    {
        try
        {
            // This try is for navigating the game
            string choice = "0";

            while (choice != "3")
            {
                Console.Write("""

                              1. Attack
                              2. Take Damage
                              3. Exit
                              Choice: 
                              """);

                choice = Console.ReadLine() ?? "3";
                Console.WriteLine();

                if (choice == "1")
                {
                    Console.WriteLine(player1.Attack());
                    Console.WriteLine(player1);
                }
                else if (choice == "2")
                {
                    Console.Write("Damage amount: ");
                    Console.WriteLine(player1.TakeDamage(int.Parse(Console.ReadLine() ?? "0")));
                    Console.WriteLine(player1);
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Closing application...");
                    break;
                }
                else
                {
                    Console.WriteLine("Incorrect input.");
                }
            }

            break;
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

internal class Player
{
    // init allows us to gain an initial value and not change it
    // required means you cannot construct an object without the data
    public required string Name { get; init; }
    // private set means it can change within the class, not outside of it
    public int Health { get; private set; } = 100;
    public int Level { get; private set; } = 1;
    
    public string TakeDamage(int damage)
    {
        if (damage > 0)
        { 
            // Rule: cannot inflict more than 50 pts of damange
            damage = int.Min(damage, 50);
            Health -= damage;
            
            // Rule: we don't want a negative health
            if (Health < 0)
                Health = 0;
            
            return $"Health decreased by {damage} points.";   
        }
            
        return $"No damage inflicted.";
    }
    
    public void SetLevel(int level)
    {
        if (level < 1 || level > 10)
        {
            throw new ArgumentOutOfRangeException(
                nameof(level), 
                "Level must be between 1 and 10."
            );
        }

        Level = level;
    }

    public string Attack()
    {
        if (Health == 0)
        {
            throw new InvalidOperationException(
                "A defeated player cannot attack."
            );
        }

        return "Player performs an attack";

    }

    public override string ToString()
    {
        return $"{Name} | Level: {Level} | Health: {Health}";
    }
}