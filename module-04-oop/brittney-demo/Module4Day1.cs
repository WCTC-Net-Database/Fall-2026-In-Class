// Create a new instance of a Book
Book book = new();
// Update the data using the set method
book.Title = "Ninth House";
book.Pages = 458;

// Access the data using the get method
Console.WriteLine($"{book.Title}, {book.Pages} pages.");
// Call the method through our object and don't forget parentheses
Console.WriteLine($"You can finish this book in {book.CalculateHoursToRead()} hours.");

// Create a new instance of Book using the object initializer syntax
Book nextBook = new()
{
    Title = "Dark Matter",
    Pages = 401
};

// Call DisplayInfo() to print the data for me
Console.WriteLine();
nextBook.DisplayInfo();

Console.WriteLine();
book.DisplayInfo();

Console.WriteLine(book);
Console.WriteLine();
Console.WriteLine(nextBook);

BubbleWrap sheet = new()
{
    Protect = "Wrap around object and use tape to secure.",
    Pop = false,
    Weight = .002,
    Size = 12.25
};

Console.WriteLine();
Console.WriteLine(sheet);

if (sheet.Pop)
{
    Console.WriteLine("How dare you!");
}
else
{
    Console.WriteLine("Still intact");
}

// Convention to put classes at the bottom of file
// No access modifier means that this class has internal access
class Book
{
    // Public properties
    // Optionally provide a default value
    public string Title { get; set; } = "Unknown";
    public int Pages { get; set; }

    public double CalculateHoursToRead()
    {
        // Pages * words per page / words per minute / 60 minutes
        double wpp = 300, wpm = 250;
        return ((Pages * wpp) / wpm) / 60.0;
    }

    public void DisplayInfo()
    {
        // void methods do not have a return statement
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Pages: {Pages}");
        Console.WriteLine($"# Hours to Read: {CalculateHoursToRead()}");
    }

    public override string ToString()
    {
        return $"""
                Title: {Title}
                Pages: {Pages}
                # Hours to Read: {CalculateHoursToRead()}
                """;
    }
}

class BubbleWrap
{
    public string Protect { get; set; }
    public bool Pop { get; set; }
    public double Weight { get; set; }
    public double Size { get; set; }

    public override string ToString()
    {
        return $"""
                Directions: {Protect}
                Weight: {Weight}
                Size: {Size}
                """;
    }
}