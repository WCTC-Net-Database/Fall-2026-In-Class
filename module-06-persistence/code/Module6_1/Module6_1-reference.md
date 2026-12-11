# Module 6 — Day 1: Reference Code

> Reference only. The lesson flow and talking points are in [Module6_1.md](./Module6_1.md). This file holds just the finished code as a backstop if you get lost mid-demo.

---

## JsonFileHelper.cs (pre-built — the generic plumbing)

```csharp
using System.Text.Json;

namespace Module6_1
{
    // Single Responsibility: JSON <-> file. Nothing else.
    // Open/Closed: generic <T>; new types reuse this unchanged.
    // No try/catch: error strategy is a DOMAIN decision, lives in the caller.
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
            if (!File.Exists(path))
            {
                return default;
            }

            string json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(json, Options);
        }
    }
}
```

---

## Persistence.cs (the file built live in class)

```csharp
namespace Module6_1
{
    // Book-specific domain layer. Thin — delegates plumbing to JsonFileHelper
    // and applies ONE Book-specific decision (what empty/failure means).
    public static class Persistence
    {
        public static void SaveBooks(List<Book> books, string path)
        {
            JsonFileHelper.Save(books, path);
        }

        public static List<Book> LoadBooks(string path)
        {
            try
            {
                return JsonFileHelper.Load<List<Book>>(path) ?? new List<Book>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Could not parse library file: {ex.Message}");
                return new List<Book>();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Could not read library file: {ex.Message}");
                return new List<Book>();
            }
        }
    }
}
```

---

## Program.cs (final state after all four sections)

```csharp
namespace Module6_1
{
    public class Program
    {
        static void Main()
        {
            // =============================================================================
            // Module 6 — Day 1: File I/O and JSON Persistence
            // =============================================================================

            // ---- SECTION A: The Library forgets everything ----
            Console.WriteLine("=== Section A: The Library forgets everything ===");

            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            // ---- SECTION C: Load (moved up — must happen BEFORE we add) ----
            library.Books = Persistence.LoadBooks("library.json");
            Console.WriteLine($"Loaded {library.Books.Count} books from disk.");

            // Add a new book this run
            Book myBook = new Book { Title = "My Live-Demo Book", Author = "Mark", Pages = 150, Year = 2026 };
            library.Books.Add(myBook);
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            // ---- SECTION B: Save ----
            Persistence.SaveBooks(library.Books, "library.json");
            Console.WriteLine("Library saved. Check bin/Debug/net10.0/library.json.");

            // ---- SECTION D: already baked into Persistence.LoadBooks above ----
            // Demo it by corrupting library.json and re-running.
        }
    }
}
```

---

## The two-class call stack

```
Main
 └─ Persistence.LoadBooks("library.json")        ← Book-domain decisions, try/catch
     └─ JsonFileHelper.Load<List<Book>>(path)    ← JSON plumbing, throws on failure
         └─ JsonSerializer.Deserialize<T>(...)   ← .NET stdlib
```

Each layer has one reason to change. That's SRP in one picture.

---

## Section-by-section expected output

### First run (no library.json yet)
```
=== Section A: The Library forgets everything ===
Library starts with 19 books.
Loaded 0 books from disk.
After adding one: 1 books.
Library saved. Check bin/Debug/net10.0/library.json.
```

(First-run quirk: load replaces the 19 defaults with the empty-file result. That's a design choice — call it out so students see it.)

### Second run (library.json exists with 1 book)
```
=== Section A: The Library forgets everything ===
Library starts with 19 books.
Loaded 1 books from disk.
After adding one: 2 books.
Library saved. Check bin/Debug/net10.0/library.json.
```

### After deleting the opening `[` in library.json and re-running
```
=== Section A: The Library forgets everything ===
Library starts with 19 books.
Could not parse library file: 'J' is an invalid start of a value...
Loaded 0 books from disk.
After adding one: 1 books.
Library saved. Check bin/Debug/net10.0/library.json.
```

(The save at the end re-writes a VALID json, healing the file. Call that out too — a nice property of "save after load".)

---

## JSON file shape

After a run with Section B wired up, `bin/Debug/net10.0/library.json` looks like:

```json
[
  {
    "title": "Recursion",
    "author": "Blake Crouch",
    "publisher": "Unknown",
    "pages": 329,
    "year": 2020,
    "isCheckedOut": false
  },
  {
    "title": "Dark Matter",
    "author": "Blake Crouch",
    "publisher": "Unknown",
    "pages": 342,
    "year": 2016,
    "isCheckedOut": false
  }
]
```

Note camelCase property names (from `JsonSerializerDefaults.Web`) and every public property serialized (including the `Publisher = "Unknown"` default and `IsCheckedOut = false`).

---

## Why `{ get; init; }` on Pages still works

System.Text.Json (5.0+) can call `init` setters during deserialization — they're specifically settable during object construction, and the deserializer treats deserialization as a form of construction. No changes needed to Book.cs; `Pages` round-trips cleanly.

If a student's project has a `required` property with no corresponding JSON field, they'll get a `JsonException` on deserialize. That's actually desirable — required means required. Note it if it comes up.

---

## SOLID cheat sheet for the Q&A at the end

| If a student asks... | Answer in one sentence |
|---|---|
| "Why not put everything in one class?" | Then that class has two reasons to change — JSON options AND Book rules. Changing one risks breaking the other. |
| "What's the point of the generic `<T>`?" | So we can reuse JsonFileHelper for Pets, Players, or anything else next semester — no copy-paste. |
| "Why doesn't JsonFileHelper catch exceptions?" | Because catching = deciding what to do about the error, and that's a Book decision, not a JSON decision. The helper stays policy-free. |
| "Is this overkill for two small methods?" | For two methods, maybe. But look at the class names — they tell you what each file owns. Future-you will thank present-you when the app grows. |
| "Where does DIP fit in?" | Persistence depends on the `JsonFileHelper` abstraction, not on `JsonSerializer` directly. Swap the helper to use Newtonsoft.Json — Persistence doesn't change. That's DIP in miniature. |
