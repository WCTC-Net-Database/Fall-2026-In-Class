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
            // and two implementations (JsonBookRepository, FakeSqlBookRepository).
            // Main still had to PICK which implementation to use:
            //
            //   IBookRepository repo = new JsonBookRepository();
            //   repo.Save(library.Books);
            //   var loaded = repo.Load();
            //
            // That is better than hardcoding JsonFileHelper everywhere. But Main
            // is still tangled up in the DECISION. If every class that needs a
            // repository has to pick one, every class has to change when the
            // decision changes.
            //
            // Tonight we introduce INTERFACE INJECTION. The decision moves to
            // ONE PLACE at the very top of the program. Every other class just
            // receives an IBookRepository through its constructor and uses it.
            //
            // Three sections:
            //   SECTION A — Recap: Thursday's state still has Main making the pick
            //   SECTION B — Build LibraryApp that receives IBookRepository
            //   SECTION C — Main becomes the composition root: one line, one choice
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
            // Create a new class: LibraryApp
            // It should:
            //   - Hold a private readonly IBookRepository _repo
            //   - Take an IBookRepository through its constructor
            //   - Have a Run() method that uses _repo to Save and Load
            //
            // The key idea: LibraryApp does not know which concrete repository
            // it got. It only knows it got "some IBookRepository." That is
            // injection: the dependency comes IN, not created inside.
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section B: Build LibraryApp with injection ===");

            IBookRepository jsonRepo = new JsonBookRepository();
            var libraryApp = new LibraryApp(jsonRepo);
            libraryApp.Run();

            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION C — Main becomes the composition root  (TODO live)
            //
            // The "composition root" is a name for the ONE place in a program
            // that decides which concrete types get wired together. For us,
            // that is Main. Tonight it is two lines:
            //
            //   IBookRepository repo = new JsonBookRepository();
            //   var app = new LibraryApp(repo);
            //   app.Run();
            //
            // Then flip the storage with ONE line, exactly like Thursday:
            //
            //   IBookRepository repo = new FakeSqlBookRepository();
            //
            // LibraryApp never changes. Main is the only place that moves.
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section C: Composition root ===");

            IBookRepository ourRepo = new FakeSqlBookRepository();
            var libraryApp2 = new LibraryApp(ourRepo);
            libraryApp2.Run();
        }
    }
}
