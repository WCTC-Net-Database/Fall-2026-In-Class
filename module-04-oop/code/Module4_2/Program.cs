namespace Module4_2
{
    public class Program
    {
        static void Main()
        {
            // =========================================================
            // Module 4 — Day 2: Collections of Objects
            // Topic: Build many Books. Store them. Process them.
            //
            // Four sections:
            //   SECTION A — Recap: one Book, implicit ToString()
            //   SECTION B — Object initializer syntax (cleaner creation)
            //   SECTION C — List<Book>: many objects, one collection       (setup for M4P3)
            //   SECTION D — Process the collection: count / find / search  (bridge to M4P3)
            // =========================================================


            // ---------------------------------------------------------
            // SECTION A — Recap: one Book, implicit ToString()
            //
            // Rebuild the Book from Tuesday. Watch for something subtle:
            // notice we never type ".ToString()" anywhere.
            // ---------------------------------------------------------
            Console.WriteLine("=== Section A: Recap ===");

            Book book = new Book();
            book.Title = "Recursion";
            book.Author = "Blake Crouch";
            book.Pages = 329;
            book.Year = 2020;

            Console.WriteLine(book);                            // calls ToString() implicitly
            Console.WriteLine($"Currently reading: {book}");    // interpolation calls it too
            Console.WriteLine($"Hours to read: {book.CalculateHoursToRead():F2}");

            Console.WriteLine();


            // ---------------------------------------------------------
            // SECTION B — Object initializer syntax
            //
            // Setting four properties one line at a time is noisy.
            // Object initializer lets us construct AND configure in
            // one expression.
            // ---------------------------------------------------------
            Console.WriteLine("=== Section B: Object Initializer ===");

            List<string> myStrList = ["one", "two", "three"];

            Book nextBook = new()
            {
                Title = "Dark Matter",
                Author = "Blake Crouch",
                Pages = 342,
                Year = 2016
            };
            Console.WriteLine(nextBook);
            Console.WriteLine($"Hours to read: {nextBook.CalculateHoursToRead():F2}");

            Console.WriteLine();


            // ---------------------------------------------------------
            // SECTION C — List<Book>: many objects, one collection
            //
            // Question for the class: if a library owns 500 books, do we
            // really want book1, book2, ... book500 as separate variables?
            //
            // Same shape as List<string> or List<int> from Module 3 —
            // only the element type changes.
            // ---------------------------------------------------------
            Console.WriteLine("=== Section C: List of Books ===");

            Library library = new Library();

            // Question for the class: how do we print all the books in the library?
            foreach (var item in library.Books)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();


            // ---------------------------------------------------------
            // SECTION D — Process the collection: count / find / search
            //
            // M4P3 requires at least one meaningful operation on the
            // collection: summary, search, filter, count, or comparison.
            // We'll demo three so students can pick one they like.
            // ---------------------------------------------------------
            Console.WriteLine("=== Section D: Count / Find / Search ===");

            // Count the number of books in the library
            Console.WriteLine($"The library has {library.Books.Count} books.");

            // Output any book from the collection that has more than 300 pages
            Console.WriteLine("Books with more than 300 pages:");

            foreach (var item in library.Books)
            {
                if (item.Pages > 300)
                {
                    Console.WriteLine($"\t{item}");
                }
            }

            Console.WriteLine();

            // Find a specific book by title
            Console.Write("Enter title > ");
            var searchTitle = Console.ReadLine();

            foreach (var item in library.Books)
            {
                if (item.Title == searchTitle)
                {
                    Console.WriteLine($"Found {searchTitle}: {item}");
                }
            }

            // Find a book by author
            Console.Write("Enter author > ");
            var searchAuthor = Console.ReadLine();

            foreach (var item in library.Books)
            {
                if (item.Author == searchAuthor)
                {
                    Console.WriteLine($"Found {searchAuthor}: {item}");
                    break;
                }
            }

            Console.Write("Enter search string > ");
            var searchString = Console.ReadLine();
            var foundBook = library.FindBook(searchString);
            Console.WriteLine($"Found {searchString}: {foundBook}");
        }
    }
}
