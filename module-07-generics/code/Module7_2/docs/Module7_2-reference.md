# Module 7 — Day 2: Reference Code

> Reference only. Lesson flow and talking points are in [Module7_2.md](./Module7_2.md). This file holds the finished code as a backstop if you lose the thread mid-demo.

---

## IBookRepository.cs (built live in Section B)

```csharp
namespace Module7_2
{
    public interface IBookRepository
    {
        void Save(List<Book> books);
        List<Book> Load();
    }
}
```

---

## JsonBookRepository.cs (built live in Section C)

```csharp
namespace Module7_2
{
    public class JsonBookRepository : IBookRepository
    {
        private readonly string _path = "library.json";

        public void Save(List<Book> books)
        {
            JsonFileHelper.Save(books, _path);
        }

        public List<Book> Load()
        {
            return JsonFileHelper.Load<List<Book>>(_path) ?? new List<Book>();
        }
    }
}
```

---

## FakeSqlBookRepository.cs (built live in Section D)

```csharp
namespace Module7_2
{
    public class FakeSqlBookRepository : IBookRepository
    {
        public void Save(List<Book> books)
        {
            Console.WriteLine($"[SQL] Would INSERT {books.Count} rows into Books.");
        }

        public List<Book> Load()
        {
            Console.WriteLine("[SQL] Would SELECT * FROM Books.");
            return new List<Book>();
        }
    }
}
```

---

## Program.cs (final state after all four sections)

```csharp
namespace Module7_2
{
    public class Program
    {
        static void Main()
        {
            // Change this ONE line to switch storage.
            IBookRepository repo = new JsonBookRepository();
            // IBookRepository repo = new FakeSqlBookRepository();

            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            Book myBook = new Book { Title = "My Live-Demo Book", Author = "Mark", Pages = 150, Year = 2026 };
            library.Books.Add(myBook);
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            repo.Save(library.Books);

            List<Book> fromRepo = repo.Load();
            Console.WriteLine($"Loaded {fromRepo.Count} books via the repository.");
        }
    }
}
```

---

## Expected run output

### With JsonBookRepository

```
Library starts with 19 books.
After adding one: 20 books.
Loaded 20 books via the repository.
```

A `library.json` file lands in `bin/Debug/net10.0/`.

### With FakeSqlBookRepository (one line change)

```
Library starts with 19 books.
After adding one: 20 books.
[SQL] Would INSERT 20 rows into Books.
[SQL] Would SELECT * FROM Books.
Loaded 0 books via the repository.
```

No JSON file is touched. The fake SQL repository just prints what it would do.

---

## The call stack after Day 2

```
Main
 └─ repo.Save(library.Books)           ← interface call, Main does not know the concrete type
     └─ JsonBookRepository.Save(books) ← chosen at the "new" call
         └─ JsonFileHelper.Save<T>(...) ← Tuesday's generic plumbing
             └─ JsonSerializer.Serialize(...) ← .NET stdlib
```

Each layer has one job. Change one, the others stay put.

---

## Before / after comparison

### End of Module 7 Day 1

```csharp
JsonFileHelper.Save(library.Books, "library.json");
List<Book> loaded = JsonFileHelper.Load<List<Book>>("library.json") ?? new List<Book>();
```

Main knows JSON, knows the filename, knows the helper.

### End of Module 7 Day 2

```csharp
IBookRepository repo = new JsonBookRepository();
repo.Save(library.Books);
List<Book> fromRepo = repo.Load();
```

Main knows a repository exists. Nothing else. Swap storage with one line.

---

## Tease for Module 8 (Dec 8)

```csharp
// Today's version: Main picks the repository
IBookRepository repo = new JsonBookRepository();

// Next Tuesday's version: the repository is passed in
public class Program
{
    private readonly IBookRepository _repo;

    public Program(IBookRepository repo)
    {
        _repo = repo;
    }

    public void Run() { ... }
}

// Somewhere else chooses which repository to build:
var program = new Program(new JsonBookRepository());
program.Run();
```

Main stops picking the implementation. Something higher up decides and injects it. That is called interface injection, and it is how most production C# codebases wire themselves together.
