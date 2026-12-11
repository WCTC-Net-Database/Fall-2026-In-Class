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

            JsonFileHelper.Save(library.Books, "library.json");
            Console.WriteLine("Saved via JsonFileHelper.");

            var loaded = JsonFileHelper.Load<List<Book>>("library.json") ?? new List<Book>();
            Console.WriteLine($"Loaded {loaded.Count} books from disk.");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION B — What is an interface?  (TODO live)
            //
            // Create a new file: IBookRepository.cs
            //
            //   namespace Module7_2
            //   {
            //       public interface IBookRepository
            //       {
            //           void Save(List<Book> books);
            //           List<Book> Load();
            //       }
            //   }
            //
            // Talking points while typing:
            //   - "interface" keyword instead of "class"
            //   - The "I" prefix on the name is a C# convention
            //   - No method bodies, just signatures
            //   - No "public" on the methods — they are automatically public
            //   - You CANNOT do: new IBookRepository()
            //     An interface describes shape only. Something has to implement it.
            //
            // Analogy to drop: a USB port does not care what you plug into it.
            // The port and the device both agree on the shape of the connection.
            // Everything else is up to the device.
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section B: What is an interface? ===");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION C — Build JsonBookRepository  (TODO live)
            //
            // Create a new file: JsonBookRepository.cs
            //
            //   namespace Module7_2
            //   {
            //       public class JsonBookRepository : IBookRepository
            //       {
            //           private readonly string _path = "library.json";
            //
            //           public void Save(List<Book> books)
            //           {
            //               JsonFileHelper.Save(books, _path);
            //           }
            //
            //           public List<Book> Load()
            //           {
            //               return JsonFileHelper.Load<List<Book>>(_path) ?? new List<Book>();
            //           }
            //       }
            //   }
            //
            // Talking points:
            //   - ": IBookRepository" after the class name means "this class
            //     implements that interface"
            //   - The compiler enforces the contract. Comment out Save or Load
            //     and watch it refuse to build.
            //   - The hardcoded "library.json" now lives INSIDE the repository,
            //     not in Main. Main no longer needs to know that detail.
            //   - The body of each method is thin. It delegates to JsonFileHelper
            //     (which we built Tuesday). The repository class is about Books,
            //     the helper class is about JSON plumbing. Two concerns, two files.
            //
            // Update Main to use it through the INTERFACE:
            //
            //   IBookRepository repo = new JsonBookRepository();
            //   repo.Save(library.Books);
            //   var fromRepo = repo.Load();
            //   Console.WriteLine($"Loaded {fromRepo.Count} books via the repository.");
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section C: Build JsonBookRepository ===");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION D — Second implementation, one-line swap  (TODO live)
            //
            // Create a new file: FakeSqlBookRepository.cs
            //
            //   namespace Module7_2
            //   {
            //       public class FakeSqlBookRepository : IBookRepository
            //       {
            //           public void Save(List<Book> books)
            //           {
            //               Console.WriteLine($"[SQL] Would INSERT {books.Count} rows into Books.");
            //           }
            //
            //           public List<Book> Load()
            //           {
            //               Console.WriteLine("[SQL] Would SELECT * FROM Books.");
            //               return new List<Book>();
            //           }
            //       }
            //   }
            //
            // Both classes implement the SAME interface. The compiler is happy.
            // The bodies are completely different. One writes a JSON file. The
            // other prints what it would do.
            //
            // Now the payoff. Change ONE LINE in Main:
            //
            //   // IBookRepository repo = new JsonBookRepository();
            //   IBookRepository repo = new FakeSqlBookRepository();
            //
            // Run again. Watch "[SQL] Would INSERT..." print. Nothing else about
            // the program changed, yet the storage backend swapped entirely.
            //
            // Tease Module 8 (next Tuesday): right now Main still hardcodes the
            // "new" call. Next class we pass the repository IN through a
            // constructor, so Main does not even have to know JsonBookRepository
            // or FakeSqlBookRepository exist. That is called interface injection.
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section D: FakeSqlBookRepository and the one-line swap ===");
        }
    }
}
