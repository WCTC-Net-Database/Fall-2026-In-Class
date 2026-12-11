# Module 5 — Day 1: Reference Code

> Reference only — do NOT keep `.cs` files in this folder before class. Build `Program.cs` from scratch in front of students, using this file as a backstop if you get lost mid-demo.

The lesson flow and talking points are in [Module5_1.md](./Module5_1.md). This file holds just the finished code.

---

## Program.cs (final state after all four sections)

```csharp
namespace Module5_1
{
    public class Program
    {
        static void Main()
        {
            // =========================================================
            // Module 5 — Day 1: Input Validation + Encapsulation
            // =========================================================

            // ---- Section A: Recap — Book/Library works with good data ----
            Library library = new Library();

            Console.WriteLine("=== Section A: Library (starting state) ===");
            foreach (Book b in library.Books)
            {
                Console.WriteLine(b);
            }

            // ---- Section B: The problem — unvalidated input gets in ----
            Console.WriteLine();
            Console.WriteLine("=== Section B: Sketchy book slips through ===");

            // We're going to revert this after Section D so the final state is clean,
            // but RUN IT during Section B to show students the bad values are accepted.
            // Book sketchy = new Book
            // {
            //     Title = "",
            //     Author = "",
            //     Pages = -500,
            //     Year = 9999
            // };
            // library.Books.Add(sketchy);
            // foreach (Book b in library.Books) { Console.WriteLine(b); }

            // ---- Section C: Validate at input time ----
            Console.WriteLine();
            Console.WriteLine("=== Section C: Validated user input ===");

            Console.Write("Title: ");
            string title = (Console.ReadLine() ?? "").Trim();
            while (title == "")
            {
                Console.Write("Title cannot be empty. Try again: ");
                title = (Console.ReadLine() ?? "").Trim();
            }

            Console.Write("Pages: ");
            int pages;
            string input = Console.ReadLine() ?? "";
            while (!int.TryParse(input, out pages) || pages < 1 || pages > 10000)
            {
                Console.Write("Pages must be a whole number between 1 and 10000. Try again: ");
                input = Console.ReadLine() ?? "";
            }

            // ---- Section D: Encapsulation — route the write through Book ----
            Book userBook = new Book { Title = title, Author = "User", Year = 2026 };
            if (!userBook.TrySetPages(pages))
            {
                Console.WriteLine("Rejected: pages must be 1-10000");
            }
            else
            {
                library.Books.Add(userBook);
                Console.WriteLine($"Added: {userBook}");
            }
        }
    }

    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Pages { get; private set; }     // ← private set is the move
        public int Year { get; set; }

        public bool TrySetPages(int pages)
        {
            if (pages < 1 || pages > 10000)
            {
                return false;
            }

            Pages = pages;
            return true;
        }

        public override string ToString() => $"{Title}, {Author} {Pages} pages";
    }

    public class Library
    {
        public List<Book> Books { get; } = new()
        {
            new Book { Title = "Recursion", Author = "Blake Crouch", Year = 2020 },
            new Book { Title = "Dark Matter", Author = "Blake Crouch", Year = 2016 },
            new Book { Title = "1984", Author = "George Orwell", Year = 1949 }
        };

        public Library()
        {
            // Seed pages via TrySetPages so even the sample data goes through validation
            Books[0].TrySetPages(329);
            Books[1].TrySetPages(342);
            Books[2].TrySetPages(328);
        }
    }
}
```

---

## Section-by-section walkthrough

### Section A — starting state
```csharp
Library library = new Library();
foreach (Book b in library.Books)
{
    Console.WriteLine(b);
}
```
Expected output:
```
Recursion, Blake Crouch 329 pages
Dark Matter, Blake Crouch 342 pages
1984, George Orwell 328 pages
```

### Section B — the problem
Add the sketchy book, run, show the bad values are silently accepted:
```
, -500 pages
```

### Section C — validate at input
The `while (!int.TryParse(...) || pages < 1 || pages > 10000)` pattern is the core validation idiom. The three failure modes (not a number, too small, too large) all route to the same retry prompt.

### Section D — encapsulate with private set
After changing `Pages` to `{ get; private set; }`:
- Main's `new Book { Pages = pages }` **stops compiling** — that's the teaching moment
- Add `TrySetPages(int)` to Book — returns `bool`, never throws
- Main routes writes through it

The `Library` constructor also has to seed pages through `TrySetPages` because the public initializer property syntax no longer works for `Pages`.

---

## Expected final interactive session

```
=== Section A: Library (starting state) ===
Recursion, Blake Crouch 329 pages
Dark Matter, Blake Crouch 342 pages
1984, George Orwell 328 pages

=== Section B: Sketchy book slips through ===
[... live demo of bad values being accepted ...]

=== Section C: Validated user input ===
Title: 
Title cannot be empty. Try again: The Martian
Pages: abc
Pages must be a whole number between 1 and 10000. Try again: -5
Pages must be a whole number between 1 and 10000. Try again: 369
Added: The Martian, User 369 pages
```
