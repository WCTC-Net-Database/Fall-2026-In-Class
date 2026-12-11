# Module 7 — Day 2 (Thursday): Generics meets Interfaces

**Session code:** `Module7_2`
**Date:** Thursday evening, Dec 3 (Week 7 Day 2)
**Pairs with:** M5P1 Discussion due today. No new M7 assignment. M6 Project phases are active.
**Total runtime:** ~2.5 hours of class, live demo roughly 60 min

---

## Where we are

Tuesday landed with JsonFileHelper<T> working for Books, names, and Pets. Same two methods, three completely different types. Generics did their job.

The problem that stays on screen: Main still knows "library.json" by name, and Main still calls JsonFileHelper directly. If next semester we wanted to swap to a SQL Server database, Main would have to change.

Tonight we introduce INTERFACES to solve that. A contract that says "whoever implements me can Save and Load books" without saying how. By the end of class, swapping JSON for a (fake) SQL backend is one line in Main.

Module 8 next Tuesday takes it one step further with interface injection: passing the repository in through a constructor so Main does not even know which implementation it is using.

---

## Lesson goal

By the end of tonight, each student can:

1. Explain what an interface is in one sentence: "a contract that says what methods a class will have without saying how."
2. Write a simple interface with two method signatures.
3. Write two classes that implement the same interface in completely different ways.
4. Swap one implementation for another at the call site with a one-line change.
5. Point at where this helps change happen faster.

---

## Thursday schedule (2.5 hours)

- 0:00 to 0:15 — M5P1 Discussion check-in (due today). Each student walks what they picked for weak points. Natural opening to check with Kimberlie.
- 0:15 to 1:15 — Interface demo, Sections A through D below.
- 1:15 to 1:30 — Break.
- 1:30 to 2:15 — M6 project work time. Students build on M6P1 (due Dec 8). You circulate.
- 2:15 to 2:30 — Wrap. Preview M6P1 + Discussion due Dec 8 and project presentations Dec 10.

---

## Pre-class checklist

- [ ] Open `code/Module7_2` in VS Code. Confirm Section A runs clean and prints "Loaded 20 books from disk."
- [ ] Have `Module7_1/Program.cs` open in a second window as the "before" picture.
- [ ] Have [Module7_2-reference.md](./Module7_2-reference.md) open as the backstop.
- [ ] Delete stale `library.json` from `Module7_2/bin/Debug/net10.0/` if first run should be clean.
- [ ] Check in with Kimberlie before class starts on M5P2/P3 status.

---

## Section A — Recap (~5 min)

Run the program. Watch:

```
=== Section A: Where we left off Tuesday ===
Library starts with 19 books.
After adding one: 20 books.
Saved via JsonFileHelper.
Loaded 20 books from disk.
```

Point at the two load/save lines in Main. Ask:

> "If we wanted to swap to a SQL Server database tomorrow, what in this code would change?"

They should point at:
- The `"library.json"` literal
- The `JsonFileHelper` by name
- Probably the `Load<List<Book>>` generic parameter

Setup for Section B: "Tonight we fix that. Main will stop knowing about JSON."

---

## Section B — Build IBookRepository (~20 min)

**Framing:**
> "An interface is a contract written in C#. It says what a class will do. It does not say how. Think of it like a promise."

Real-world analogy: a USB port. Your laptop does not care if you plug in a mouse, keyboard, or external drive. It knows the shape of the connection. Each device fills in the rest.

**Build live — create `IBookRepository.cs`:**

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

**Talking points while typing:**

- `interface` keyword instead of `class`
- `I` prefix on the name is a C# convention. Not required, but every experienced reader expects it.
- No method bodies. Just signatures.
- No `public` on the methods. Every interface method is automatically public.
- No fields, no state, no constructor.

**Discussion question:**

> "Can I just do `new IBookRepository()` right now?"

Try it. Watch the compiler refuse. An interface is a shape, not a thing. You need a class that implements it.

---

## Section C — Build JsonBookRepository (~20 min)

**Framing:**
> "An interface is a promise. Now we need a class that KEEPS the promise."

**Build live — create `JsonBookRepository.cs`:**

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

**Talking points:**

- `: IBookRepository` after the class name means "this class implements that interface"
- The compiler checks every method. Comment out `Load` and watch the error. The contract is enforced.
- `"library.json"` has MOVED. It is no longer in Main. It lives inside the repository that cares about it.
- `Save` and `Load` are one line each. The repository delegates the actual JSON work to `JsonFileHelper` from Tuesday. Two concerns, two files.

**Update Main to use the interface:**

```csharp
IBookRepository repo = new JsonBookRepository();

repo.Save(library.Books);

List<Book> fromRepo = repo.Load();
Console.WriteLine($"Loaded {fromRepo.Count} books via the repository.");
```

**Discussion question:**

> "Why did I declare `repo` as `IBookRepository` instead of `JsonBookRepository`?"

The answer is the whole point of the lesson: because Main does not need to know which repository is in use. It just needs something that honors the contract. Section D is about to prove that.

---

## Section D — Second implementation, one-line swap (~15 min)

**Build live — create `FakeSqlBookRepository.cs`:**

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

**Talking points:**

- `Fake` prefix is honest. We are not actually talking to a database.
- This class implements the SAME interface as `JsonBookRepository`. The compiler is happy.
- The bodies could not be more different. One writes a JSON file. The other prints what it would do.

**Now the magic. Change ONE LINE in Main:**

```csharp
// IBookRepository repo = new JsonBookRepository();
IBookRepository repo = new FakeSqlBookRepository();
```

Run. Watch:

```
[SQL] Would INSERT 20 rows into Books.
[SQL] Would SELECT * FROM Books.
Loaded 0 books via the repository.
```

Nothing else about the program moved. The entire storage backend swapped on one line.

**Pedagogical hook (land this clearly):**

> "This is why we care about interfaces. The code that uses the repository does not change. Only the choice of which repository to plug in changes. That is how real production systems swap databases, file formats, or external services without rewriting the app."

---

## Tease Module 8 (~5 min at the end of the demo)

Point at the line `IBookRepository repo = new JsonBookRepository();` in Main. Say:

> "Main still has to pick which repository to build. Next Tuesday we fix that. We pass the repository INTO Main through a constructor, so Main does not even know which implementation it is using. That technique is called interface injection, and it is how big systems stay flexible as they grow."

Keep it as a tease. Do not try to teach interface injection tonight. Tonight is about the interface itself.

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Added `public` to interface methods | Compiler warning or error | Interface methods are implicitly public |
| Tried to instantiate the interface | "Cannot create an instance of the abstract type or interface" | Instantiate the concrete class, assign to an interface variable |
| Class says `: IBookRepository` but forgot a method | Compile error naming the missing member | Add the method with the matching signature |
| Return type does not match the interface | Compile error about "no suitable method" | Signature must match exactly |
| Confused class inheritance (`: BaseClass`) with interface implementation (`: IName`) | Mental model confusion | Both use `:` but mean different things. A class can have one base class and many interfaces |

---

## If the demo runs long

- Cut the Module 8 tease at the end. The one-line swap is already the payoff. Save interface injection for Tuesday.
- If Section C runs long because of compiler errors, let the errors land. That is the compiler enforcing the contract, which is the whole point.

---

## What to carry into Module 8 (Dec 8)

Tonight's four files. `IBookRepository`, `JsonBookRepository`, `FakeSqlBookRepository`, and the Main that depends on the interface rather than any concrete class.

Tuesday Dec 8 takes that and shows interface injection: passing the repository through a constructor so even the `new` call moves out of Main.

---

## Post-class checklist

- [ ] Commit the completed Module7_2 folder
- [ ] Note any question worth remembering in `../notes.md`
- [ ] If Kimberlie made any commitments about M5P2/P3 timing, write them down so you can hold the follow-up
