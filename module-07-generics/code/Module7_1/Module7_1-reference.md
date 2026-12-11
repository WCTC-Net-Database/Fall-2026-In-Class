# Module 7 — Day 1: Reference Code

> Reference only. Lesson flow and talking points are in [Module7_1.md](./Module7_1.md). This file holds the finished code as a backstop if you lose the thread mid-demo.

---

## JsonFileHelper.cs (built live in Section D, if time allows)

```csharp
using System.Text.Json;

namespace Module7_1
{
    public static class JsonFileHelper
    {
        private static readonly JsonSerializerOptions Options =
            new(JsonSerializerDefaults.Web) { WriteIndented = true };

        public static void Save<T>(T data, string path)
        {
            string json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(path, json);
        }

        public static T? Load<T>(string path)
        {
            if (!File.Exists(path)) return default;
            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return default;
            return JsonSerializer.Deserialize<T>(json, Options);
        }
    }
}
```

---

## Program.cs — final state after all four sections

```csharp
using System.Text.Json;

namespace Module7_1
{
    public class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Section A: Where we left off (Module 6 state) ===");

            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            Book myBook = new Book { Title = "My Live-Demo Book", Author = "Mark", Pages = 150, Year = 2026 };
            library.Books.Add(myBook);
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            // Section B and C: generic Save / Load
            JsonFileHelper.Save(library.Books, "library.json");
            Console.WriteLine("Saved!");

            List<Book> loaded = JsonFileHelper.Load<List<Book>>("library.json") ?? new List<Book>();
            Console.WriteLine($"Loaded {loaded.Count} books from disk.");

            // Proof it's really generic: save and load a List<string>
            var names = new List<string> { "Mark", "Isaiah", "Kimberlie" };
            JsonFileHelper.Save(names, "names.json");

            List<string> loadedNames = JsonFileHelper.Load<List<string>>("names.json") ?? new List<string>();
            foreach (var n in loadedNames)
            {
                Console.WriteLine(n);
            }
        }
    }
}
```

---

## The before-and-after side by side

### Before (Module 6 state, Nov 24)

```csharp
public static void SaveData(List<Book> books)
{
    JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    string json = JsonSerializer.Serialize(books, Options);
    File.WriteAllText("library.json", json);
}

public static void LoadData()
{
    JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    string json = File.ReadAllText("library.json");
    var books = JsonSerializer.Deserialize<List<Book>>(json, Options);
    // ...
}
```

Works only for `List<Book>`. Adding `List<Pet>` means another pair of methods.

### After (Module 7 state, Dec 1)

```csharp
public static void Save<T>(T data, string path) { ... }
public static T? Load<T>(string path) { ... }
```

Works for any `T`. `List<Book>`, `List<Pet>`, `List<string>`, a single `Book`, a `Dictionary<string, int>`. Same two methods.

---

## Expected run output

```
=== Section A: Where we left off (Module 6 state) ===
Library starts with 19 books.
After adding one: 20 books.
Saved!
Loaded 20 books from disk.
Mark
Isaiah
Kimberlie
```

If `library.json` exists from a prior run, the loaded count will reflect that state.

---

## Why `List<T>` and `T` are different

When Save is `Save<T>(T data, string path)`:
- Pass a `Book`, T becomes `Book`, you save one Book
- Pass a `List<Book>`, T becomes `List<Book>`, you save a list of Books

When Save is `Save<T>(List<T> data, string path)`:
- Pass a `List<Book>`, T becomes `Book`, you save a list of Books
- Pass a `Book`, won't compile (not a list)

The Module 7 helper uses the first form (`T data`). It's more flexible. The second form would also work, but only for lists.

---

## SOLID callback (don't belabor in class)

The generic extraction lands two SOLID principles without needing to name them:

- **SRP**: JsonFileHelper is responsible for JSON<->file conversion. Program is responsible for wiring things up. Library is responsible for being a library. Three concerns, three places.
- **OCP** (preview of Thursday): The helper is open to new types (any T works) and closed to modification (we don't change JsonFileHelper to add Pet support, we just call it with Pet).

Full DIP/OCP story lands Thursday with interfaces.
