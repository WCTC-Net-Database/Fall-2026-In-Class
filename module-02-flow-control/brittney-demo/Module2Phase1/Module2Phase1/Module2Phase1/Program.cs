Console.WriteLine("Welcome to Hyrule!");
Console.WriteLine("Answer each question with Y for Yes or N for No.\n");

Console.Write("Do you bring a weapon and shield? (Y/N): ");
string weaponInput = Console.ReadLine() ?? "";

Console.Write("Do you explore the land before heading to your goal? (Y/N): ");
string exploreInput = Console.ReadLine() ?? "";

Console.Write("Do you take the risky path for a reward? (Y/N): ");
string riskInput = Console.ReadLine() ?? "";

bool hasWeapon = weaponInput != null && (weaponInput.Trim().ToLower() == "y" || weaponInput.Trim().ToLower() == "yes");
bool explores = exploreInput != null && (exploreInput.Trim().ToLower() == "y" || exploreInput.Trim().ToLower() == "yes");
bool takesRisk = riskInput != null && (riskInput.Trim().ToLower() == "y" || riskInput.Trim().ToLower() == "yes");

Console.WriteLine();

if (hasWeapon)
{
    if (explores)
    {
        if (takesRisk)
        {
            Console.WriteLine("You are the Champion of the Wilds!");
            Console.WriteLine("You are fully prepared, brave, and fearless as you roam through Hyrule.");
        }
        else
        {
            Console.WriteLine("You are a Brave Explorer!");
            Console.WriteLine("You prepare well and search the land carefully before moving on.");
        }
    }
    else
    {
        if (takesRisk)
        {
            Console.WriteLine("You are a Risk-Taker Hero!");
            Console.WriteLine("You carry the tools you need and charge straight into danger for glory.");
        }
        else
        {
            Console.WriteLine("You are a Prepared Survivor!");
            Console.WriteLine("You come ready for battle, but you prefer a direct and careful route.");
        }
    }
}
else
{
    if (explores)
    {
        if (takesRisk)
        {
            Console.WriteLine("You are a Clever Adventurer!");
            Console.WriteLine("You travel light and rely on your instincts while still chasing big rewards.");
        }
        else
        {
            Console.WriteLine("You are a Resourceful Traveler!");
            Console.WriteLine("You move carefully, adapt to the land, and avoid unnecessary danger.");
        }
    }
    else
    {
        if (takesRisk)
        {
            Console.WriteLine("You are a Bold Wanderer!");
            Console.WriteLine("You take big chances and trust your courage even without much preparation.");
        }
        else
        {
            Console.WriteLine("You are a Lone Scout!");
            Console.WriteLine("You travel with little gear and little fear, choosing the open road ahead.");
        }
    }
}
