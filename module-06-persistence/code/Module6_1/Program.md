namespace Module6_1
{
    public class Program
    {
        static void Main()
        {
            // =============================================================================
            // Module 6 — Day 1: File I/O and JSON Persistence
            // Topic: Your Library "forgets" everything every time the program exits.
            //        Today we make it REMEMBER.
            //
            // Four sections:
            //   SECTION A — Recap: the forgetting problem
            //   SECTION B — Save to JSON     (File.WriteAllText + JsonSerializer.Serialize)
            //   SECTION C — Load from JSON   (File.ReadAllText  + JsonSerializer.Deserialize)
            //   SECTION D — Catch the failures (JsonException, IOException, missing file)
            // =============================================================================


            // -----------------------------------------------------------------------------
            // SECTION A — The problem: the Library forgets everything
            //
            // We built a 19-book Library in Module 5. Add a new book. Print the count.
            // Then exit and re-run. Count drops back to 19 — the new book is gone.
            // That's the problem persistence solves.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section A: The Library forgets everything ===");

            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            Book myBook = new Book { Title = "My Live-Demo Book", Author = "Mark", Pages = 150, Year = 2026 };
            library.Books.Add(myBook);

            Console.WriteLine($"After adding one: {library.Books.Count} books.");
            Console.WriteLine("Now exit and re-run. Watch the count drop back to 19.");
            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION B — Save to JSON  (TODO live)
            //
            // Two-layer design (SRP in action):
            //   - JsonFileHelper.cs  — the plumbing. Generic <T>, JSON options,
            //                          File.WriteAllText / File.ReadAllText.
            //                          Pre-built and ready to call.
            //   - Persistence.cs     — the domain layer. Book-specific decisions
            //                          (empty list default, error logging).
            //                          Built live tonight.
            //
            // Build Persistence.cs — mirrors Validate.cs as another static utility:
            //
            //   namespace Module6_1
            //   {
            //       public static class Persistence
            //       {
            //           public static void SaveBooks(List<Book> books, string path)
            //           {
            //               JsonFileHelper.Save(books, path);
            //           }
            //       }
            //   }
            //
            // Then in Main:
            //   Persistence.SaveBooks(library.Books, "library.json");
            //
            // File lands at: bin/Debug/net10.0/library.json  (current working directory)
            // Open it — you should see a human-readable indented JSON array.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section B: Save to JSON ===");

            // Persistence.SaveBooks(library.Books, "library.json");
            // Console.WriteLine("Library saved. Check bin/Debug/net10.0/library.json.");
            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION C — Load from JSON  (TODO live)
            //
            // Add to Persistence.cs:
            //
            //   public static List<Book> LoadBooks(string path)
            //   {
            //       return JsonFileHelper.Load<List<Book>>(path) ?? new List<Book>();
            //   }
            //
            // JsonFileHelper returns T? (could be null — missing file, empty file).
            // Persistence turns that into a sensible Book-domain default: an empty
            // list. The helper has no opinion; the domain does. That's SRP.
            //
            // Then in Main — load BEFORE adding the live-demo book:
            //   library.Books = Persistence.LoadBooks("library.json");
            //   Console.WriteLine($"Loaded {library.Books.Count} books from disk.");
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section C: Load from JSON ===");

            // library.Books = Persistence.LoadBooks("library.json");
            // Console.WriteLine($"Loaded {library.Books.Count} books from disk.");
            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION D — Catch the failures  (TODO live)
            //
            // JsonFileHelper propagates exceptions — it has no opinion about failure
            // strategy. Persistence (the domain layer) decides what to do:
            //
            //   public static List<Book> LoadBooks(string path)
            //   {
            //       try
            //       {
            //           return JsonFileHelper.Load<List<Book>>(path) ?? new List<Book>();
            //       }
            //       catch (JsonException ex)
            //       {
            //           Console.WriteLine($"Could not parse library file: {ex.Message}");
            //           return new List<Book>();
            //       }
            //       catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            //       {
            //           Console.WriteLine($"Could not read library file: {ex.Message}");
            //           return new List<Book>();
            //       }
            //   }
            //
            // Specific catches first (Module 5 Section C pattern). Each returns
            // new List<Book>() so the program keeps running with an empty library.
            //
            // DEMO the corrupt-file case live: open library.json in VS Code,
            // delete the opening `[`, save, re-run. Students see the JsonException
            // message and the program keeps running.
            //
            // SOLID hook: if we wanted a different failure strategy for Pets
            // (throw instead of return empty), we'd write a different Pet-domain
            // wrapper. JsonFileHelper doesn't change. That's OCP.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section D: Catch the failures ===");
        }
    }
}
