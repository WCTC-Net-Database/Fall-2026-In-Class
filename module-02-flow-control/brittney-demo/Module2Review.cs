string runAgain;

do
{
    Console.WriteLine("Study Session Recommender");
    Console.WriteLine("-------------------------");

    Console.Write("How many days until the assignment is due? ");
    string input = Console.ReadLine() ?? "";

    int daysUntilDue;

    while (!int.TryParse(input, out daysUntilDue) || daysUntilDue < 0)
    {
        Console.WriteLine("Invalid input. Please enter a whole number that is 0 or greater.");
        Console.Write("How many days until the assignment is due? ");
        input = Console.ReadLine() ?? "";
    }

    string urgency;

    if (daysUntilDue <= 1)
    {
        urgency = "High";
    }
    else if (daysUntilDue <= 3)
    {
        urgency = "Medium";
    }
    else
    {
        urgency = "Low";
    }

    Console.Write("How confident do you feel? Enter low, medium, or high: ");
    string confidence = (Console.ReadLine() ?? "").ToLower();

    while (confidence != "low" && confidence != "medium" && confidence != "high")
    {
        Console.WriteLine("Invalid input. Please enter low, medium, or high.");
        Console.Write("How confident do you feel? Enter low, medium, or high: ");
        confidence = (Console.ReadLine() ?? "").ToLower();
    }

    string confidenceMessage = confidence switch
    {
        "low" => "Start with guided practice and review examples.",
        "medium" => "Try solving a similar problem, then check your work.",
        "high" => "Challenge yourself by explaining the solution out loud.",
        _ => "Confidence level not recognized."
    };

    Console.Write("How many study sessions do you want to plan? ");
    input = Console.ReadLine() ?? "";

    int sessionCount;

    while (!int.TryParse(input, out sessionCount) || sessionCount < 1)
    {
        Console.WriteLine("Invalid input. Please enter a whole number that is 1 or greater.");
        Console.Write("How many study sessions do you want to plan? ");
        input = Console.ReadLine() ?? "";
    }

    Console.WriteLine();
    Console.WriteLine("Recommendation Summary");
    Console.WriteLine("----------------------");
    Console.WriteLine($"Urgency: {urgency}");
    Console.WriteLine($"Confidence: {confidence}");
    Console.WriteLine(confidenceMessage);

    Console.WriteLine();
    Console.WriteLine("Study Plan:");

    for (int i = 1; i <= sessionCount; i++)
    {
        Console.WriteLine($"Session {i}:");

        if (i > 1)
        {
            Console.WriteLine("\tReview the content from the previous study session.");
        }

        Console.WriteLine($"\tComplete {(i == 1 ? "one part" : i == sessionCount ? "the remainder" : "another part")} of the assignment.");

        if (i == sessionCount)
        {
            Console.WriteLine("\tCelebrate! You are done studying!");
        }
    }

    Console.WriteLine();
    Console.Write("Would you like to create another study plan? Enter yes or no: ");
    runAgain = (Console.ReadLine() ?? "").ToLower();

    while (runAgain != "yes" && runAgain != "no")
    {
        Console.WriteLine("Invalid input. Please enter yes or no.");
        Console.Write("Would you like to create another study plan? Enter yes or no: ");
        runAgain = (Console.ReadLine() ?? "").ToLower();
    }

    Console.WriteLine();

} while (runAgain == "yes");

Console.WriteLine("Goodbye. Remember to test, debug, fix, and repeat.");