using System.Text.Json;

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
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section B: Save to JSON ===");

            library.Books.Add(new Book() { Title = "Stones Remembered", Author = "MM McArthey", Pages = 478, Year = 2027 });

            // Assume we want to update the following book in the file:
                //   {
                //     "title": "The Road",
                //     "author": "Cormac McCarthy",
                //     "publisher": "Unknown",
                //     "pages": 287,
                //     "year": 2006,
                //     "isCheckedOut": false
                //   },            
            
            // How to update a specific book?
            // We have the List<Book>: var books = library.Books;
            
            // Step 1: Find the book (how? author? title?)
            // Step 2: Which property are we updating? (pages? year?)
            // Step 3: Update the value <- update the specific entry in the List<Book>
            // Step 4: Write the update
                // a. writing the whole file with the updated List<Book>

            SaveData(library.Books);

            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION C — Load from JSON  (TODO live)
            //
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section C: Load from JSON ===");

            // LoadData();

            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION D — Catch the failures  (TODO live)
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section D: Catch the failures ===");
        }

        public static void SaveData(List<Book> books)
        {
            JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)  { WriteIndented = true };

            string json = JsonSerializer.Serialize(books, Options);

            // Console.WriteLine(json);

            File.WriteAllText("library.json", json);
            Console.WriteLine("Saved!");
       }

        public static void LoadData()
        {
            JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)  { WriteIndented = true };

            try
            {
                string json = File.ReadAllText("library.json");
    
                var books = JsonSerializer.Deserialize<List<Book>>(json, Options);
    
                foreach (var book in books)
                {
                    Console.WriteLine(book);
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Unable to parse the JSON: {ex.Message}");
            }
        }
    }
}
