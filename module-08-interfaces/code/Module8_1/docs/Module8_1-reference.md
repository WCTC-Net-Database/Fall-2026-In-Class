# Module 8 — Interface Injection: Reference Code

> Reference only. Lesson flow and talking points are in [Module8_1.md](./Module8_1.md). This file holds the finished code as a backstop if live coding goes sideways mid-demo.

---

## LibraryApp.cs (built live in Section B)

```csharp
namespace Module8_1
{
    public class LibraryApp
    {
        private readonly IBookRepository _repo;

        public LibraryApp(IBookRepository repo)
        {
            _repo = repo;
        }

        public void Run()
        {
            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            library.Books.Add(new Book
            {
                Title = "Injected Demo",
                Author = "Mark",
                Pages = 100,
                Year = 2026
            });
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            _repo.Save(library.Books);

            List<Book> loaded = _repo.Load();
            Console.WriteLine($"Loaded {loaded.Count} books via the injected repository.");

            foreach (var book in loaded)
            {
                Console.WriteLine($"- {book.Title} by {book.Author}");
            }
        }
    }
}
```

---

## Program.cs (final state after Section C)

```csharp
namespace Module8_1
{
    public class Program
    {
        static void Main()
        {
            // The composition root: the ONE place that picks which implementation.
            IBookRepository repo = new JsonBookRepository();
            // IBookRepository repo = new FakeSqlBookRepository();

            LibraryApp app = new LibraryApp(repo);
            app.Run();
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
Loaded 20 books via the injected repository.
- Recursion by Blake Crouch
- Dark Matter by Blake Crouch
... (18 more)
- Injected Demo by Mark
```

`Files/library.json` contains the 20 books.

### With FakeSqlBookRepository (one line change in Main)

```
Library starts with 19 books.
After adding one: 20 books.
[SQL] Pretending to INSERT 20 rows into Books table.
[SQL] Pretending to SELECT * FROM Books.
Loaded 2 books via the injected repository.
- Fake SQL Book 1 by Author 1
- Fake SQL Book 2 by Author 2
```

No JSON file touched. LibraryApp did not move. Main is the only file that changed.

---

## The call stack after Module 8

```
Main                                     ← picks the concrete type (composition root)
 └─ new LibraryApp(repo)                 ← hands the dependency in
     └─ app.Run()
         └─ _repo.Save(library.Books)    ← uses the INTERFACE, not the type
             └─ JsonBookRepository.Save  ← chosen at the "new" call in Main
                 └─ JsonFileHelper.Save<T>
                     └─ JsonSerializer.Serialize
```

LibraryApp has no idea which concrete repository is below it. That ignorance is the feature.

---

## Before / after comparison

### End of Module 7 Day 2 (Thursday)

```csharp
static void Main()
{
    IBookRepository repo = new JsonBookRepository();
    Library library = new Library();
    library.Books.Add(new Book { ... });
    repo.Save(library.Books);
    var loaded = repo.Load();
}
```

Main picks the repo AND does the work. Any other class that wants to save books has to make the same `new JsonBookRepository()` decision.

### End of Module 8 (tonight)

```csharp
static void Main()
{
    IBookRepository repo = new JsonBookRepository();
    LibraryApp app = new LibraryApp(repo);
    app.Run();
}
```

Main picks the repo once and hands it in. LibraryApp (and any future class that takes `IBookRepository`) does the work without knowing which concrete type arrived.

---

## Why the field is `private readonly`

```csharp
private readonly IBookRepository _repo;
```

- `private`: nothing outside `LibraryApp` touches it.
- `readonly`: assigned exactly once, in the constructor. Nothing can swap it later.
- Underscore prefix: C# convention for private fields.

The combination says: "I was handed this at construction and I will use it for life. Do not try to replace it mid-run."

---

## Guardrails you could add (mention, do not build)

```csharp
public LibraryApp(IBookRepository repo)
{
    _repo = repo ?? throw new ArgumentNullException(nameof(repo));
}
```

Real production code often adds this null-check in constructors. Worth naming for the students. Not worth building tonight; it distracts from the shape.

---

## C# 102 preview — same shape, more layers

```csharp
// ASP.NET Core controller. Same injection pattern, different framework.
public class BookController : ControllerBase
{
    private readonly IBookRepository _repo;
    private readonly ILogger<BookController> _logger;

    public BookController(IBookRepository repo, ILogger<BookController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("Fetching all books");
        return Ok(_repo.Load());
    }
}
```

Three things to point at without teaching them:

1. The controller takes TWO things through its constructor. Dependencies stack.
2. `ILogger<BookController>` is also an interface. The framework decides what concrete logger shows up.
3. The controller never creates either dependency. Something higher up (the ASP.NET Core "service container," a bigger version of our Main) hands them in.

---

## Testing preview — the fake pays off

```csharp
// This is what a unit test looks like. The fake repository from Thursday
// is now doing real work: standing in for the real database in a test.

[Fact]
public void LibraryApp_SavesBooks_ThroughRepository()
{
    var fakeRepo = new FakeSqlBookRepository();
    var app = new LibraryApp(fakeRepo);

    app.Run();

    // Assertions here about what the fake saw.
}
```

When they get to a testing framework (xUnit, NUnit, MSTest), this is what unit tests of injected classes look like. The injection pattern is what makes testing possible without a real database.
