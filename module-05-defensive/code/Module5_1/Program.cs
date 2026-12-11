namespace Module5_1
{
    public class Program
    {
        static void Main()
        {
            // pass by value example
            var originalValue = 10;
            var value = Validate.PassValue(originalValue);
            Console.WriteLine($"Original value after passing to method: {originalValue}");
            Console.WriteLine($"Value after passing to method: {value}");

            // pass by reference example
            var origValue = 10;
            Validate.PassReference(ref origValue);
            Console.WriteLine($"Original value after passing to method: {origValue}");
            

            Library library = new Library();

            var books = library.Books;

            // OPTION 1: Using a while loop to validate user input
            // Priming the LOOP
            Console.Write("(1) Enter title:");
            var title = Console.ReadLine();
            var isTitleValid = !string.IsNullOrWhiteSpace(title);

            // Validate.AskForString(ref title, "Title cannot be empty. Please enter a valid title.");

            // LOOP until the user enters a valid title
            while (!isTitleValid)
            {
                Console.WriteLine("Title cannot be empty. Please enter a valid title.");

                Console.Write("(1) Enter title:");
                title = Console.ReadLine();
                isTitleValid = !string.IsNullOrWhiteSpace(title);
            }

            // OPTION 2: alternative way to write the same loop using a do-while loop
            do
            {
                Console.Write("(2) Enter title:");
                title = Console.ReadLine();
                isTitleValid = !string.IsNullOrWhiteSpace(title);

                if (!isTitleValid)
                {
                    Console.WriteLine("Title cannot be empty. Please enter a valid title.");
                    continue; // skip the rest of the loop and go back to the beginning
                }

                break; // exit the loop if the title is valid

            }
            while (!isTitleValid);

            var author = "";
            Validate.AskForString(ref author, "Enter Author: ", "Author cannot be empty. Please enter a valid author.");
            Console.WriteLine($"Author is: {author}");

            var isPagesValid = false;
            do
            {
                Console.Write("Enter pages:");
                var pages = Console.ReadLine();
                isPagesValid = int.TryParse(pages, out int pagesInt);

                if (isPagesValid)
                {
                    Console.WriteLine($"You entered {pagesInt} pages.");
                    break; // exit the loop if the pages are valid
                }
                Console.WriteLine("Pages must be a valid integer. Please enter a valid number of pages.");

            }
            while (!isPagesValid);

            // Console.Write("Enter year:");
            // var year = int.Parse(Console.ReadLine());

            // books.Add(new Book() { Title = title, Author = author, Pages = pages, Year = year });


            foreach (var book in books)
            {
                Console.WriteLine(book);
            }



        }
    }
}