// target-typed new expression vs traditional instantiation expression
// Book book = new Book();
// avoid repeating class type, cannot use var, preferred for reading types left-to-right
Book book = new()
{
    Title = "Ninth House",
    Author = "Leigh Bardugo",
    Pages = 458,
    Genre = "Fiction"
};

// setter is automatically called when assignment operator is used
book.Genre = "Fantasy";

// manually access properties to print underlying data
Console.WriteLine($"Today's book: {book.Title}\n");

//override ToString() to update default printing behavior
Console.WriteLine(book);
Console.WriteLine($"You can finish {book.Title} in {book.CalculateHoursToRead():F1} hours");

Book book1 = new()
{
    Title = "Hell Bent"
};

Console.WriteLine(book1);

List<Book> books = new()
{
    book,
    book1,
    new()
    {
        Title = "Upgrade",
        Pages = 341
    }
};

Peppermint altoids = new()
{
    Name = "Altoids",
    Description = "Curiously strong mints",
    Flavor = "Wintergreen",
    IsSugarFree = false,
    MentholLevel = 9
};

Peppermint tictac = new()
{
    Name = "Tic Tac",
    Description = "Basically just candy",
    Flavor = "Orange",
    IsSugarFree = true,
    MentholLevel = 1
};

List<Candy> candy = new()
{
    altoids,
    tictac,
    new()
    {
        Name = "Laffy Taffy"
    }
};

foreach (var piece in candy)
{
    Console.WriteLine(piece.Name);
}

// when access modifier is omitted, the default is internal
class Book
{
    public required string Title { get; init; }
    public string Author { get; set;} = "";
    public string Genre { get; set; } = "";
    public string Format { get; set; } = "Paperback";
    public int Pages { get; set; }

    public double CalculateHoursToRead()
    {
        // (pages * words per page / reading speed) / 60 min
        if (Format == "Hardcover")
            return ((Pages * 300) / 250.0) / 60.0;
        
        return ((Pages * 250) / 250.0) / 60.0;
        
    }

    public override string ToString() =>
        $"""
         {Title}, by {Author}
         Genre: {Genre}
         Format: {Format}
         Pages: {Pages:N0}
         Avg Time to Read: {CalculateHoursToRead():F1}
         """;
}

abstract class Item
{
    public string Name { get; set; }
    public string Description { get; set; }
}

class Candy : Item
{
    public string Flavor { get; set; }
    public bool IsSugarFree { get; set; }
}

class Peppermint : Candy
{
    public int MentholLevel { get; set; }
}