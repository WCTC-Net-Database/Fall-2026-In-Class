# Module 5 — Day 1 (Tuesday): Input Validation and Encapsulation

**Session code:** `Module5_1`
**Date:** Tuesday evening (first class of Module 5)
**Pairs with:** M5P1 (Defensive Objects — identify weak points, due Saturday)
**Total runtime:** ~2.5 hours of class, live demo is roughly 45–60 min

---

## Lesson goal

By the end of tonight, each student can:

1. Identify at least three weak points in their Module 4 program where invalid or unreasonable input could cause problems.
2. Validate user input at the point of entry using `TryParse`, a `while` loop, and bounds checks.
3. Protect object data by changing a property from `{ get; set; }` to `{ get; private set; }` and routing all writes through a validating method.
4. Explain what "encapsulation" means in a single sentence: *the class controls what gets stored in its properties.*

This session sets them up to complete **M5P1** on their own by Saturday: they'll review their own M4 project, identify weak points, document what happens when they feed it bad input, and explain why validation or exception handling is needed.

---

## Why we're doing this now

Modules 1–4 taught "make it work." Module 5 teaches "make it safe." The gap is real:

- Isaiah's M4P1 Bicycle class has `private string _color = Program.AskUserString(...)` — he already validates at input (strings + Any(char.IsDigit) + negative speed check) but the Bicycle class itself has no protection; if someone set `bicycle._color = "red2"` from outside (if it were public), nothing would stop them.
- Kimberlie's M4P3 CoffeeOrder has `Price = -5.00m` as a legal assignment. Her filter would treat a negative-priced coffee as valid data.

The whole point of properties with `{ get; set; }` is that we CAN add logic between the caller and the backing field. Module 4 didn't. Module 5 does.

---

## Teaching narrative

Walk the three stages of defense explicitly:

1. **Catch it before it enters the program.** Validate at `Console.ReadLine()` with `TryParse` + bounds check in a `while` loop.
2. **Catch it before it reaches the object.** Validate in Main before calling `new Book { Pages = x }`.
3. **Let the object defend itself.** Change `public int Pages { get; set; }` to `{ get; private set; }` + add `public bool TrySetPages(int p)` that returns false for bad input.

Stages 1 and 2 are "defense in depth" — the input loop and the Main-level check protect the object, but the object STILL shouldn't trust them. Stage 3 is encapsulation.

Say explicitly: *"The user entering bad data isn't the only threat. Future-you writing a bug, or a new teammate not reading the whole file — THAT'S what encapsulation defends against."*

---

## Pre-class checklist

- [ ] Open `Module5_1/` in VS Code
- [ ] Make sure the folder is empty of `.cs` files — you'll build from scratch tonight
- [ ] Have [Module5_1-reference.md](./Module5_1-reference.md) open in a second window as backstop
- [ ] Have Canvas open to the M5P1 page
- [ ] Have Isaiah's M4P1 and Kimberlie's M4P1 open in third/fourth windows — you'll call back to specific lines during Section B

---

## Section A — Set the stage: Book/Library recap (~10 min)

Create a new `Program.cs` in the Module5_1 folder. Build the baseline file together:

```csharp
namespace Module5_1
{
    public class Program
    {
        static void Main()
        {
            Library library = new Library();

            foreach (Book b in library.Books)
            {
                Console.WriteLine(b);
            }
        }
    }

    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Pages { get; set; }
        public int Year { get; set; }

        public override string ToString() => $"{Title}, {Author} {Pages} pages";
    }

    public class Library
    {
        public List<Book> Books { get; } = new()
        {
            new Book { Title = "Recursion", Author = "Blake Crouch", Pages = 329, Year = 2020 },
            new Book { Title = "Dark Matter", Author = "Blake Crouch", Pages = 342, Year = 2016 },
            new Book { Title = "1984", Author = "George Orwell", Pages = 328, Year = 1949 }
        };
    }
}
```

Run it. Three books print. All's well.

**Transition line:** *"This works. Now let's break it."*

---

## Section B — The problem: unvalidated input (~15 min)

In Main, after the `foreach`, add:

```csharp
Console.WriteLine();
Console.WriteLine("=== Adding a sketchy book ===");

Book sketchy = new Book
{
    Title = "",
    Author = "",
    Pages = -500,
    Year = 9999
};

library.Books.Add(sketchy);

foreach (Book b in library.Books)
{
    Console.WriteLine(b);
}
```

Run it. You get:

```
, -500 pages
```

**Discussion question:**
> "What just went wrong? C# accepted every single one of those values. A book with no title, no author, negative pages, and a year 7,000 years in the future is now in our library. Who's responsible for stopping this?"

The three answers, in order:
1. The person entering the data (user)
2. The code that READS the data (Main)
3. The Book class itself

Any ONE of those three could have caught it. Tonight we're going to add all three.

---

## Section C — Fix pattern 1: validate at the input (~15 min)

Replace the sketchy-book block with an interactive prompt that validates:

```csharp
Console.WriteLine();
Console.WriteLine("=== Adding a new book (validated) ===");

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

Book userBook = new Book { Title = title, Author = "User", Pages = pages, Year = 2026 };
library.Books.Add(userBook);
Console.WriteLine($"Added: {userBook}");
```

**Talking points while typing:**
- The `while` loop keeps asking until the user gives valid input — "allow the user to correct the invalid input" is literally in the M5P2 Canvas spec
- `TryParse` is the safe way to parse — returns `false` instead of throwing
- The combined condition `!int.TryParse(...) || pages < 1 || pages > 10000` catches all three failure modes in one loop

**Test it live:** enter "abc" → "0" → "-5" → "99999" → "200". Watch the loop handle each case.

---

## Section D — Fix pattern 2: encapsulate with private set (~15 min)

Now the key move. Change Book's `Pages` property:

```csharp
public int Pages { get; private set; }
```

Try to compile. Three errors — all the places in Main that set `Pages` directly now fail. That's the point.

**Discussion question:**
> "The compiler is helping us. It's saying: 'You said only Book itself can set Pages, but your Main code tries to set it from outside.' How do we fix this correctly?"

Answer: Book needs a public method for setting Pages — a method that validates. Add this to Book:

```csharp
public bool TrySetPages(int pages)
{
    if (pages < 1 || pages > 10000)
    {
        return false;
    }

    Pages = pages;
    return true;
}
```

Now Main can route all writes through it:

```csharp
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
```

**Pedagogical hook:** *"Notice the rule lives on Book now, not in Main. Every future caller — a web form, a file import, a test — has to go through TrySetPages. The rule travels with the data."*

**Why `Try` prefix?** C# convention: `TryXxx` methods return `bool` and never throw. The caller decides what to do about the failure. (Teaser: *"Tomorrow we'll see when throwing is the right answer instead."*)

---

## Bridge to M5P1 (~10 min at the end)

Open the Canvas M5P1 page. Walk through the requirements with the class:

- Review your completed Module 4 project
- Identify **at least three** places where invalid, missing, or unexpected data could cause problems
- **Test** the program with invalid/missing/extreme/unusual values
- Document what happened

Then say: *"For Saturday, you're not fixing anything yet. You're doing what we just did in Section B — feeding your OWN program bad data and documenting what it accepts that it shouldn't. Three weak points minimum. We'll fix them in Phase 2 next week."*

Point out the Canvas spec examples:
- Blank text values
- Invalid categories or choices
- Negative numbers
- Unusually large numbers
- Searching for something that does not exist
- Running a summary when the collection is empty
- Values that are technically accepted but logically do not make sense

**For Isaiah specifically:** his AskUserString/AskUserDouble already validate — but what about `BicycleTournament.FilterByColor` when `_bicycles.Count == 0`? What about his constructor accepting any speed? What if the user types a color that doesn't exist?

**For Kimberlie specifically:** her CoffeeOrder accepts negative `Price`. Her size filter doesn't validate the input size is one of the known sizes. Her extraShot asks a yes/no but what if someone types "YES PLEASE"?

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Changed to `private set` and now Main won't compile | `CS0272: The property or indexer 'Book.Pages' cannot be used in this context because the set accessor is inaccessible` | That's the GOAL. Route through a public method. |
| TryXxx method returns void | Can't check if validation passed | Return `bool` by convention |
| Validation only in Main, property still public | Main validates once; a different caller can still set garbage | Encapsulation pushes the rule into the class itself |
| Forgetting the `?? ""` null coalesce on Console.ReadLine | CS8602 warnings | Always `(Console.ReadLine() ?? "")` for strings |
| Combining `!TryParse` with bounds in a `while` | Order matters — `pages` is undefined if TryParse fails | Use short-circuit: `!TryParse || pages < 1 || pages > 10000` |

---

## What to carry into Day 2

Thursday's `Module5_2` picks up with:
- Throwing `ArgumentOutOfRangeException` instead of returning `false`
- `try/catch` at the call site
- `InvalidOperationException` for state-based rule violations (can't check out an already-checked-out book)
- `required` keyword + `init` for construction-time safety

Save `required`/`init` for Day 2. Tonight is enough.

---

## Post-class checklist

- [ ] Commit the completed Module5_1 folder so students can reference it
- [ ] Note any question worth remembering in `../notes.md`
- [ ] Spot-check that both students have M4P3 graded and comments posted so they know their baseline before M5 starts
