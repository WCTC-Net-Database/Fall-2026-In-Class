# Module 8 — Interface Injection (Last Class Before Presentations)

**Session code:** `Module8_1`
**Date:** Tuesday evening, Dec 8 (final content class of the semester)
**Pairs with:** M6 Project phases wrapping up. Dec 10 is presentations.
**Total runtime:** ~2.5 hours. Light demo (~45 min), long work time (~75 min), semester wrap (~15 min).

---

## Where we are

Thursday (Module 7 Day 2) landed with `IBookRepository` and two implementations. Main still had to pick one:

```csharp
IBookRepository repo = new JsonBookRepository();
repo.Save(library.Books);
var loaded = repo.Load();
```

That is better than hardcoding `JsonFileHelper` everywhere, but Main is still making the storage decision inline with the business logic. Any class that wants to save books would have to make the same decision. The choice is scattered.

Tonight we move the decision to one place: the top of Main, called the **composition root**. Every other class receives an `IBookRepository` through its constructor and uses it without knowing which implementation it got. That is **interface injection** (also called constructor injection or dependency injection).

This is the last content class of the semester. The payoff beyond the lesson itself is the handoff to C# 102: every ASP.NET Core, Entity Framework, logging, and configuration pattern they will see next semester is built on exactly this idea.

---

## Lesson goal

By the end of tonight, each student can:

1. Explain interface injection in one sentence: "a class receives its dependency through its constructor instead of creating it itself."
2. Write a class that takes an `IBookRepository` as a constructor parameter and stores it in a `private readonly` field.
3. Point at the composition root in Main and explain what it does.
4. Connect this pattern to what they will see in C# 102 and in any real C# codebase.

---

## Tuesday schedule (2.5 hours)

- 0:00 to 0:10 — Settle in, confirm M6P1 submissions landed, flag any M5 carryover for Kimberlie.
- 0:10 to 0:55 — Interface injection demo (Sections A–C below).
- 0:55 to 1:00 — Bridge to C# 102: name what they just built and what it unlocks.
- 1:00 to 1:15 — Break.
- 1:15 to 2:15 — M6 work time + Dec 10 presentation prep. You circulate.
- 2:15 to 2:30 — Semester wrap, celebrate, confirm Dec 10 presentation logistics.

Tight on demo time by design. The point tonight is to open the door to injection, not drill every edge case. Work time matters more because Dec 10 presentations are closing.

---

## Pre-class checklist

- [ ] Open `code/Module8_1` in VS Code. Confirm Section A runs clean and prints "Loaded 20 books via the repository (Thursday pattern)."
- [ ] Have Thursday's [Module7_2 Program.cs](../../module-07-generics/code/Module7_2/Program.cs) open in a second window as the "before" picture.
- [ ] Have [Interfaces.drawio](../../module-07-generics/code/Module7_2/docs/Interfaces.drawio) ready to extend if you want to draw the composition-root box live.
- [ ] Have [Module8_1-reference.md](./Module8_1-reference.md) open as the backstop in case live coding goes sideways.
- [ ] Delete stale `library.json` from `Module8_1/Files/` if first run should be clean.

---

## Section A — Recap Thursday (~5 min)

Run the program. Section A should print:

```
=== Section A: Where we left off Thursday ===
Loaded 20 books via the repository (Thursday pattern).
```

Point at the four lines of Section A in Main:

```csharp
IBookRepository repo = new JsonBookRepository();
Library library = new Library();
library.Books.Add(new Book { ... });
repo.Save(library.Books);
var loaded = repo.Load();
```

Ask:

> "Imagine three more classes in this program that all need to save books. Where does the `new JsonBookRepository()` call have to go?"

Answer they should land on: in every one of those classes, or passed around manually. The decision is not centralized.

Setup for Section B: "Tonight we fix that. One place picks. Everybody else just receives."

---

## Section B — Build LibraryApp (~20 min)

**Framing:**
> "An injected class is one that gets its tools handed to it instead of grabbing them itself. The USB analogy from Thursday still applies, but tonight the laptop does not reach for a USB device. Someone else plugs one in."

**Build live — create `LibraryApp.cs` in the project root:**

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

            _repo.Save(library.Books);

            List<Book> loaded = _repo.Load();
            Console.WriteLine($"Loaded {loaded.Count} books via the injected repository.");
        }
    }
}
```

**Talking points while typing:**

- `private readonly IBookRepository _repo;` is the field that holds whatever gets handed in. `readonly` says it is set once in the constructor and never reassigned.
- The constructor parameter is the INTERFACE (`IBookRepository`), not a concrete class. That is the whole point. LibraryApp has no idea whether it got JSON, SQL, or a fake.
- Inside `Run()`, every save and load goes through `_repo`. The underscore prefix is a C# convention for private fields.
- Compare visually: last Thursday, Main had `new JsonBookRepository()` inline. Tonight, LibraryApp has no `new` for a repository anywhere. It just uses what was given.

**Discussion question:**

> "What if we forgot to pass a repository? What would the constructor do?"

Answer: `repo` would be null and `_repo.Save(...)` would NullReferenceException on first use. Real production code often adds `_repo = repo ?? throw new ArgumentNullException(nameof(repo));`. Mention it, do not build it. The point tonight is the shape, not every guardrail.

---

## Section C — Composition root (~15 min)

**Framing:**
> "Composition root is a fancy name for 'the one place in the program that decides which concrete types get built.' For us tonight, that is Main."

**Rewrite Main to this shape:**

```csharp
static void Main()
{
    IBookRepository repo = new JsonBookRepository();
    LibraryApp app = new LibraryApp(repo);
    app.Run();
}
```

Three lines. The first picks the concrete type. The second builds the app and hands it in. The third runs.

**Now the payoff. Change ONE line:**

```csharp
// IBookRepository repo = new JsonBookRepository();
IBookRepository repo = new FakeSqlBookRepository();
```

Run. Watch:

```
Library starts with 19 books.
[SQL] Pretending to INSERT 20 rows into Books table.
[SQL] Pretending to SELECT * FROM Books.
Loaded 2 books via the injected repository.
```

LibraryApp did not move. The interface did not move. The repositories did not move. Only Main changed, and only by one line.

**Pedagogical hook (land this clearly):**

> "This is the pattern that holds almost every production C# codebase together. The thing that decides which database, which logger, which API client to use lives in ONE place. Every class that needs one of those things takes it through its constructor and uses the interface."

---

## Bridge to C# 102 (~5 min)

Spend five minutes naming where this pattern reappears. Keep it short. Do not teach these — just show the shape.

**Open a quick file or sketch on the board:**

```csharp
// This is what you will see on day one of C# 102, or in any real
// C# codebase. The pattern tonight is the pattern there.

public class BookController
{
    private readonly IBookRepository _repo;
    private readonly ILogger<BookController> _logger;

    public BookController(IBookRepository repo, ILogger<BookController> logger)
    {
        _repo = repo;
        _logger = logger;
    }
}
```

Say:

> "The controller does not create a repository. It does not create a logger. ASP.NET Core picks them and hands them in. Same shape as what we just built, just with a framework doing the composition root work instead of Main."

Mention but do not detail:
- Entity Framework's `DbContext` arrives the same way
- Testing: the `FakeSqlBookRepository` we built Thursday is the exact pattern a unit test uses when it wants to test code that normally hits a database. Inject the fake, run the test, no database needed.
- The thing framework people call "the DI container" is a bigger version of our Main. It reads configuration and decides which concrete types to hand out.

Close the demo:

> "Everything you have done in this course so far was leading to this pattern. You have classes, you have interfaces, you have a program that works. The last move was learning how to connect them without any one class knowing too much. You have now done that."

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Created `new JsonBookRepository()` inside `LibraryApp.Run()` | Compiles and runs, but defeats the point | Reach for the field. The dependency is `_repo`, already injected. |
| Forgot `readonly` on the field | Works, but a future bug can reassign it | Not a correctness issue tonight. Mention it as a style guard. |
| Tried `LibraryApp app = new LibraryApp()` with no argument | Compile error: no parameterless constructor | That is the compiler helping. The constructor requires the dependency. |
| Confused the field name with the parameter name (`_repo = _repo`) | Compile error or silent null | Parameter is `repo`, field is `_repo`. Assign one to the other. |
| Tried to inject `JsonBookRepository` (the class) instead of `IBookRepository` (the interface) | Works for one implementation, breaks the swap | The constructor takes the INTERFACE so any implementation can be injected. |

---

## M6 work time + Dec 10 prep (~60 min)

This is the biggest block tonight. Circulate.

For each student, aim for:
- M6P1 is in or being submitted
- They have a working plan for M6P2 and M6P3
- They know what their Dec 10 presentation will cover (3–5 minutes on their M6 project, what they built, what they would change)

Isaiah: already way ahead. His M6 work is nearly done. Help him refine the presentation angle. His ID-collision-prevention and interface-ahead-of-the-lesson stories are both worth highlighting.

Kimberlie: last two modules have had late P2/P3 submissions. Check in gently on M6 scope. If she is running tight, help her trim to what will actually land before Dec 10.

---

## Semester wrap (~15 min)

End of class. Final 15 minutes.

Walk the semester arc at a high level. One minute per module is fine:

- M1: variables, operators, console I/O
- M2: flow control, if/else, loops, switches
- M3: collections, LINQ, iteration patterns
- M4: OOP, classes, properties, methods, ToString
- M5: defensive programming, validation, exceptions, try/catch
- M6: files and JSON, serialization, loading state across runs
- M7: generics, interfaces as contracts
- M8 (tonight): injection, composition roots, how production code wires itself

Say something true about each student's trajectory. They will remember it.

Confirm Dec 10 logistics:
- 3–5 minute presentation per student
- Show the M6 project, walk what it does
- Reflect on one thing they would do differently with another week
- Celebrate what they learned

Point at what they can do next:
- C# 102 if they want more depth
- Their own projects if they want to apply it

That is the semester. Good class.

---

## Post-class checklist

- [ ] Commit the completed Module8_1 folder
- [ ] Update `../notes.md` with anything worth remembering for next semester
- [ ] Note any Dec 10 presentation prep each student committed to
