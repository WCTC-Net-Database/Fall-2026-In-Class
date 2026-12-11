using System.Text.Json;

namespace Module7_1
{
    public class Program
    {
        static void Main()
        {
            // =========================================================================
            // Module 7 — Generics
            //
            // Where we are: at the end of Module 6 we have a Library that saves
            // and loads itself from JSON. The SaveData and LoadData methods work,
            // but they only work for List<Book>. If we wanted a List<Pet> or a
            // List<CoffeeOrder>, we'd be copy-pasting the same code with a
            // different type each time. Generics let us write the methods once
            // and reuse them for any type.
            //
            // Four sections:
            //   SECTION A — Recap: Save and Load work for List<Book>
            //   SECTION B — The problem: duplication when we want more types
            //   SECTION C — Generic methods: SaveData<T>, LoadData<T>
            //   SECTION D — Extract to JsonFileHelper (if time allows)
            // =========================================================================


            // -----------------------------------------------------------------------
            // SECTION A — Where we left off Nov 24
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section A: Where we left off (Module 6 state) ===");

            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            Book myBook = new Book { Title = "My Live-Demo Book", Author = "Mark", Pages = 150, Year = 2026 };
            library.Books.Add(myBook);
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            // SaveData(library.Books);
            JsonFileHelper.Save(library.Books, "library.json");
            Console.WriteLine("Loading back from disk:");
            var books = JsonFileHelper.Load<List<Book>>("library.json");
            // LoadData<Book>();

            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION B — The duplication problem  (TODO live)
            //
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section B: The duplication problem ===");
            
            // Create and save names to a persistent file
            var nameList = new List<string> { "Mark", "Megan", "Molly" };
            // SaveData(names);
            JsonFileHelper.Save(nameList, "names.json");

            // What if we wanted to call like this?
            // Data.Save(nameList, "names.json");
            // Data.Load<List<string>>("names.json");

            // Load the names back from the persistent file and print them to the console
            var names = JsonFileHelper.Load<List<string>>("names.json");
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION C — Generic methods  (TODO live)
            //
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section C: Generic methods ===");

            var petList = new List<Pet>
            {
                new Pet { Name = "Fido", Species = "Dog", Age = 5 },
                new Pet { Name = "Whiskers", Species = "Cat", Age = 3 }
            };

            // SaveData(pets);
            JsonFileHelper.Save(petList, "pets.json");
            Console.WriteLine("Loading back from disk:");
            // LoadData<Pet>();
            var pets = JsonFileHelper.Load<List<Pet>>("pets.json");
            foreach (var pet in pets)
            {
                Console.WriteLine(pet);
            }
            Console.WriteLine();


            // -----------------------------------------------------------------------
            // SECTION D — Extract to JsonFileHelper  (TODO live, if time allows)
            //
            // -----------------------------------------------------------------------
            Console.WriteLine("=== Section D: Extract to JsonFileHelper ===");
        }


        // The Module 6 methods we're about to make generic.

        // public static void SaveData(List<Book> books)
        // {
        //     JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
        //     string json = JsonSerializer.Serialize(books, Options);
        //     File.WriteAllText("library.json", json);
        //     Console.WriteLine("Saved!");
        // }

        // public static void SaveData<T>(List<T> items)
        // {
        //     JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
        //     string json = JsonSerializer.Serialize(items, Options);
        //     File.WriteAllText("items.json", json);
        //     Console.WriteLine("Saved!");
        // }

        // public static void LoadData()
        // {
        //     Console.WriteLine("Calling non-generic LoadData() method");
        //     // 1. setting the options
        //     JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
        //     try
        //     {
        //         // 2. loading the json file
        //         // string json = File.ReadAllText("library.json");
        //         // var books = JsonSerializer.Deserialize<List<Book>>(json, Options);
        //         // if (books == null) return;

        //         // 3. printing out the books
        //         // foreach (var book in books)
        //         // {
        //         //     Console.WriteLine(book);
        //         // }
        //     }
        //     catch (JsonException ex)
        //     {
        //         Console.WriteLine($"Unable to parse the JSON: {ex.Message}");
        //     }
        // }

        // public static void LoadData<T>()
        // {
        //     Console.WriteLine("Calling generic LoadData() method");

        //     // 1. setting the options
        //     JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
        //     try
        //     {
        //         // 2. loading the json file
        //         string json = File.ReadAllText("items.json");
        //         var items = JsonSerializer.Deserialize<List<T>>(json, Options);
        //         if (items == null) return;

        //         // 3. printing out the items
        //         foreach (var item in items)
        //         {
        //             Console.WriteLine(item);
        //         }
        //     }
        //     catch (JsonException ex)
        //     {
        //         Console.WriteLine($"Unable to parse the JSON: {ex.Message}");
        //     }
        // }
    }
}
