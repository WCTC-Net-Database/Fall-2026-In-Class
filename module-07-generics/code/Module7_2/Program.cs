namespace Module7_2
{
    public class Program
    {
        static void Main()
        {
            // =========================================================================
            // Module 7 — Day 2: Generics meets Interfaces
            //
            // Where we left off Tuesday: JsonFileHelper.Save<T> and Load<T> work
            // for any type. We saved and loaded Books, names, and Pets with the
            // same two methods.
            //
            // The problem that remains: Main still knows we are using JSON.
            // The literal "library.json" lives right here in Main. If we wanted
            // to swap to a SQL Server database tomorrow, Main would have to
            // change.
            //
            // Today we introduce INTERFACES to fix that. A contract that says
            // "whoever implements me can Save and Load books" without saying
            // HOW. One class saves to JSON. Another could save to SQL. Main
            // does not care which.
            //
            // Four sections:
            //   SECTION A — Recap: JsonFileHelper works for any type
            //   SECTION B — What is an interface? Build IBookRepository
            //   SECTION C — Build JsonBookRepository (implements the contract)
            //   SECTION D — Add FakeSqlBookRepository and swap in one line
            // =========================================================================


            // -----------------------------------------------------------------------
            // SECTION A — Where we left off Tuesday
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section A: Where we left off Tuesday ===");

            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            Book myBook = new Book { Title = "My Live-Demo Book", Author = "Mark", Pages = 150, Year = 2026 };
            library.Books.Add(myBook);
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            JsonFileHelper.Save(library.Books, "Files/library.json");
            Console.WriteLine("Saved via JsonFileHelper.");

            var loaded = JsonFileHelper.Load<List<Book>>("Files/library.json") ?? new List<Book>();
            Console.WriteLine($"Loaded {loaded.Count} books from disk.");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION B — What is an interface?  (TODO live)
            //
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section B: What is an interface? ===");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION C — Build JsonBookRepository  (TODO live)
            //
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section C: Build JsonBookRepository ===");

            IBookRepository repo = new JsonBookRepository();

            library.Books.Add(new Book { Title = "My Second Live-Demo Book", Author = "Mark", Pages = 200, Year = 2026 });
            repo.Save(library.Books);

            var loadedBooksFromJson = repo.Load();
            Console.WriteLine($"Loaded {loadedBooksFromJson.Count} books from disk via IBookRepository.");


            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION D — Second implementation, one-line swap  (TODO live)
            //
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section D: FakeSqlBookRepository and the one-line swap ===");

            IBookRepository repo2 = new FakeSqlBookRepository();

            // None of the below has to change. Main does not care HOW the books are saved or loaded.
            repo2.Save(library.Books);

            var loadedBooks = repo2.Load();
            Console.WriteLine($"Loaded {loadedBooks.Count} books from disk via IBookRepository.");

            foreach (var book in loadedBooks)
            {
                Console.WriteLine($"- {book.Title} by {book.Author}");
            }

            Console.WriteLine();
        }
    }
}
