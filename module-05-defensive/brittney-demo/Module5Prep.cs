Console.WriteLine("Welcome Player 1: Lexa");
while (true)
{
    try
    {
        Player player1 = new()
        {
            Name = "Lexa"
        };

        int level;
        Console.Write($"Enter {player1.Name}'s level: ");

        string input = Console.ReadLine() ?? "";

        while (!int.TryParse(input, out level))
        {
            Console.WriteLine("Please enter whole number.");
            input = Console.ReadLine() ?? "";
        }

        player1.SetLevel(level);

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

            if (choice == "1")
            {
                Console.WriteLine(player1.Attack());
                Console.WriteLine(player1);
            }
            else if (choice == "2")
            {
                Console.Write("Damage amount: ");
                player1.TakeDamage(int.Parse(Console.ReadLine() ?? "0"));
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
    catch (FormatException)
    {
        Console.WriteLine("Unable to set level.");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

class Player
{
    public required string Name { get; init; }
    public int Health { get; private set; } = 100;
    public int Level { get; private set; } = 1;

    public string TakeDamage(int damage)
    {
        if (damage > 0)
        {
            Health -= damage;
            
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
                "Level must be between 1 and 10"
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