Console.Write("Enter player name: ");
string playerName = Console.ReadLine() ?? "";

// while playerName is blank, don't move on with bad data
while (playerName == "")
{
    Console.WriteLine("Name cannot be blank.");
    Console.Write("Enter player name: ");
    playerName = Console.ReadLine() ?? "";
}

// while ticket balance is 0 or less, keep prompting
int startingTickets;

while (true)
{
    Console.Write("Enter starting ticket balance: ");
    string input = Console.ReadLine() ?? "";

    if (int.TryParse(input, out startingTickets) && startingTickets >= 0)
    {
        // we have a valid number over 0
        break;
    }

    Console.WriteLine("Please enter a whole number that is 0 or greater.");
}

// We have good data to create a Player object
Player player = new()
{
    Name = playerName,
};

player.AddTickets(startingTickets);

// Create a List of Prize objects
List<Prize> prizes =
[
    new()
    {
        Name = "Taffy",
        TicketCost = 25
    },

    new()
    {
        Name = "Nintendo Switch",
        TicketCost = 10000
    },

    new()
    {
        Name = "Plush Bear",
        TicketCost = 200
    }
];

// Run the program, and allow the player to earn tickets
//      display prizes, redeem prize, or leave

bool running = true;

do
{
    Console.Write($"""
                      
                      {player.Name} | {player.Tickets} tickets
                      
                      1. Earn Tickets
                      2. View Prizes
                      3. Redeem Prize
                      4. Exit
                      
                      Choose an option: 
                      """);
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            // call function to earn tickets
            EarnTickets(player);
            break;
        case "2":
            // call function to display prizes
            DisplayPrizes(prizes);
            break;
        case "3":
            // call function to redeem a prize
            RedeemPrize(player, prizes);
            break;
        case "4":
            running = false;
            break;
        default:
            Console.WriteLine("Invalid menu choice.");
            break;
    }
} while (running);

Console.WriteLine($"You're leaving with {player.Tickets} tickets.");

// Local functions to encapsulate app logic
void EarnTickets(Player player)
{
    Console.Write("Enter # of tickets earned: ");
    string input = Console.ReadLine() ?? "";

    // Leave the function if we cannot parse the text as an int
    if (!int.TryParse(input, out int amount))
    {
        Console.WriteLine("Ticket amount must be a whole number");
        return;
    }
    
    // Attempt to add the tickets to the player
    try
    {
        player.AddTickets(amount);

        Console.WriteLine($"{amount} tickets added.");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

void DisplayPrizes(List<Prize> availablePrizes) 
{
    Console.WriteLine("Available Prizes:\n----------------");

    for (int i = 0; i < availablePrizes.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {availablePrizes[i]}");
    }
}

void RedeemPrize(Player player, List<Prize> prizes)
{
    DisplayPrizes(prizes);

    Console.Write("\nChoose prize number: ");
    string input = Console.ReadLine() ?? "";

    // Do not continue if we cannot parse the text input as a number
    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Please enter a whole number.");
        return;
    }

    // if they didn't choose a valid prize #, return to main menu
    if (choice < 1 || choice > prizes.Count)
    {
        Console.WriteLine("Please choose a valid prize number.");
        return;
    }
    
    // If we get here, we have a valid prize number
    //      but not an index (so, subtract 1)
    Prize selectedPrize = prizes[choice - 1];

    try
    {
        // Redeem a prize if player has enough tickets
        player.Redeem(selectedPrize);

        Console.WriteLine($"You redeemed {selectedPrize.Name}!");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

internal class Prize
{
    // We want to required Name
    // We want to never change Name, not even internally
    public required string Name { get; init; }
    public int TicketCost { get; init; }

    // We update the definition of ToString
    // To make the output of the object more meaningful in the context
    public override string ToString()
    {
        return $"{Name} - {TicketCost} tickets";
    }
}

internal class Player
{
    public required string Name { get; init; }
    public int Tickets { get; private set; }

    public void AddTickets(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Ticket amount must be 0 or greater."
            );
        }

        Tickets += amount;
    }

    public void Redeem(Prize prize)
    {
        if (Tickets < prize.TicketCost)
        {
            throw new InvalidOperationException(
                $"You need {prize.TicketCost} tickets, but only have {Tickets}."
            );
        }

        Tickets -= prize.TicketCost;
    }
}