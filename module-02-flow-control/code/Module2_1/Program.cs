// Ask the user for their favorite color, animal, and season, and respond with a message based on their input.

bool exit = false;
while (!exit)
{
    //loop until the user types "exit"

    var input1 = AskQuestion("Do you like blue or red?");
    //while (input1.ToLower() != "blue" && input1.ToLower() != "red")
    while (!(input1.ToLower() == "blue" || input1.ToLower() == "red"))
    {
        Console.WriteLine("Please enter 'blue' or 'red'.");
        input1 = AskQuestion("Do you like blue or red?");
    }

    var input2 = AskQuestion("Do you like cats or dogs?");
    var input3 = AskQuestion("Do you like summer or winter?");

    // Use switch expressions to determine the response based on the user's input.
    var input1answer = input1 switch
    {
        "blue" => "You like blue!",
        "red" => "You like red!",
        _ => "You didn't choose blue or red."
    };

    var input2answer = input2 switch
    {
        "cats" => "You like cats!",
        "dogs" => "You like dogs!",
        _ => "You didn't choose cats or dogs."
    };

    var input3answer = input3 switch
    {
        "summer" => "You like summer!",
        "winter" => "You like winter!",
        _ => "You didn't choose summer or winter."
    };

    // Print the responses to the console.
    Console.WriteLine(input1answer);
    Console.WriteLine(input2answer);
    Console.WriteLine(input3answer);

    // Ask the user if they want to exit the program.
    var exitInput = AskQuestion("Do you want to exit the program? (yes/no)");
    if (exitInput.ToLower() == "yes")
    {
        exit = true;
        Console.WriteLine("Exiting the program.");
    }
}

// method to ask a question and return the user's input
string AskQuestion(string question)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(question);
    Console.ResetColor();

    return Console.ReadLine();
}