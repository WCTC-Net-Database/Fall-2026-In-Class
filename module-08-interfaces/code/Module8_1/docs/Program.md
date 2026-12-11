```csharp
namespace Module8_1
{
    public class Program
    {
        static void Main()
        {
            // =========================================================================
            // Module 8 — Interface Injection
            //
            // Where we left off Thursday (Module 7 Day 2): we built IBookRepository
            // and two implementations. Main still had to PICK which implementation.
            //
            // Tonight: the decision moves to ONE PLACE at the top of Main. Every
            // other class just receives an IBookRepository through its constructor.
            // =========================================================================


            // -----------------------------------------------------------------------
            // SECTION A — Where we left off Thursday
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section A: Where we left off Thursday ===");

            IBookRepository repo = new JsonBookRepository();

            Library library = new Library();
            library.Books.Add(new Book { Title = "Pre-Injection Demo", Author = "Mark", Pages = 100, Year = 2026 });
            repo.Save(library.Books);

            var loaded = repo.Load();
            Console.WriteLine($"Loaded {loaded.Count} books via the repository (Thursday pattern).");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION B — Build LibraryApp  (TODO live)
            //
            // Create a new file in the project root: LibraryApp.cs
            //
            //   namespace Module8_1
            //   {
            //       public class LibraryApp
            //       {
            //           private readonly IBookRepository _repo;
            //
            //           public LibraryApp(IBookRepository repo)
            //           {
            //               _repo = repo;
            //           }
            //
            //           public void Run()
            //           {
            //               Library library = new Library();
            //               library.Books.Add(new Book { ... });
            //               _repo.Save(library.Books);
            //
            //               List<Book> loaded = _repo.Load();
            //               Console.WriteLine($"Loaded {loaded.Count} books via injection.");
            //           }
            //       }
            //   }
            //
            // Talking points while typing:
            //   - "private readonly IBookRepository _repo;" holds whatever gets
            //     handed in. "readonly" means set once in the constructor.
            //   - The parameter is the INTERFACE, not a concrete class. That is
            //     the whole point. LibraryApp has no idea which implementation
            //     it got.
            //   - Inside Run(), everything flows through _repo. Underscore prefix
            //     is the C# convention for private fields.
            //
            // Discussion question:
            //   "What if we forgot to pass a repository?"
            //   Answer: _repo would be null, first use would NRE. Real production
            //   code often adds: _repo = repo ?? throw new ArgumentNullException(...);
            //   Mention. Do not build. The shape matters more tonight.
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section B: Build LibraryApp with injection ===");
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION C — Main becomes the composition root  (TODO live)
            //
            // Rewrite Main:
            //
            //   IBookRepository repo = new JsonBookRepository();
            //   LibraryApp app = new LibraryApp(repo);
            //   app.Run();
            //
            // Three lines. The first picks the concrete type. The second builds
            // the app and hands the dependency in. The third runs it.
            //
            // Then flip storage with ONE line, exactly like Thursday:
            //
            //   IBookRepository repo = new FakeSqlBookRepository();
            //
            // Run. "[SQL] Pretending to INSERT 20 rows" prints. LibraryApp did
            // not move. The interface did not move. Only Main changed.
            //
            // Pedagogical hook:
            //   "This is the pattern that holds almost every production C# codebase
            //    together. The thing that decides which database, which logger,
            //    which API client to use lives in ONE place. Every class that
            //    needs one of those things takes it through its constructor and
            //    uses the interface."
            //
            // Bridge to C# 102 (5 min at the end):
            //   Open a quick ASP.NET Core-style file or sketch on the board:
            //
            //     public class BookController
            //     {
            //         private readonly IBookRepository _repo;
            //         private readonly ILogger<BookController> _logger;
            //
            //         public BookController(IBookRepository repo, ILogger<BookController> logger)
            //         {
            //             _repo = repo;
            //             _logger = logger;
            //         }
            //     }
            //
            //   Say: "Same shape as what we just built. A framework does the
            //   composition root work instead of Main. Entity Framework's
            //   DbContext arrives the same way. Testing: the FakeSqlBookRepository
            //   you built Thursday is the exact pattern a unit test uses."
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section C: Composition root ===");
        }
    }
}
```
