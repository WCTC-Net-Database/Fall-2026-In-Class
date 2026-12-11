# Module 4 — Day 1 (Tuesday): Classes and Objects

**Session code:** `Module4_1`
**Date:** Tuesday evening (first class of Module 4)
**Pairs with:** M4P1 (Data Tracker, Phase 1) — due Saturday
**Total runtime:** ~2.5 hours of class, live demo is roughly 45–60 min

---

## Lesson goal

By the end of tonight, each student can:

1. Explain what a class is and what an object is, in their own words.
2. Write a class with properties and at least one method.
3. Create an object from that class and call a method on it.
4. Explain why the classic C# layout (`namespace` + `public class Program` + `static void Main`) exists — it's not magic, it's the entry point.

This session sets them up to complete **M4P1** on their own by Saturday: one class, properties, one method, display the object clearly.

---

## Why we're moving to the classic layout tonight

Modules 1–3 used top-level statements (no `namespace`, no `Main`). That was fine for tiny scripts. Starting Module 4, the programs grow — multiple classes, multiple files. The classic layout:

```csharp
namespace Module4_1;

public class Program
{
    public static void Main(string[] args)
    {
        // code
    }
}
```

...buys us three things:

- **Students can SEE where the program starts.** `Main` is right there.
- **`Program` is just another class.** Puts Program next to Book and reinforces that everything in OOP is a class.
- **Multiple files are natural.** One class per file, same namespace, compiler stitches them.

Say this out loud in class: *"The top-level style we've been using is a shortcut. The compiler was writing all this scaffolding for us. Tonight we write it ourselves so we can see how it works."*

---

## Pre-class checklist

- [ ] Open `Module4_1/` in VS Code so both `Program.cs` and `Book.cs` are visible in the explorer pane
- [ ] Run `dotnet run` once empty to show it compiles (prints the three section headers, nothing else)
- [ ] Have `Module4Day1.cs` from Brittney's demo open in a second window if you want to show her top-level version for contrast
- [ ] Have the M4P1 Canvas page open in a browser tab — you'll pull it up at the end

---

## Section A — Why OOP: procedural vs object-oriented (~10 min)

**Stub output when you run the project:**
```
=== Section A: Procedural vs OO ===
```

**Build live:**
```csharp
double wpp = 300, wpm = 250;
double hoursProc = ((pagesProc * wpp) / wpm) / 60.0;
Console.WriteLine($"{titleProc} ({pagesProc} pages) — {hoursProc:F1} hours");
```

**Discussion question:**
> "What if we add Author, Genre, Format? What if we track 50 books?"

You want the class to say: "We'd need 50 copies of every variable, and the hours-to-read function would keep taking more and more arguments." That pain is why OOP exists.

**Key framing:** OOP bundles data and the behavior that operates on it into one thing. Procedural splits them apart.

---

## Section B — Define the Book class (~20 min)

Open `Book.cs` alongside `Program.cs`.

**Build live in Book.cs first:**
```csharp
public string Title { get; set; } = "Unknown";
public int Pages { get; set; }

public double CalculateHoursToRead()
{
    double wpp = 300, wpm = 250;
    return ((Pages * wpp) / wpm) / 60.0;
}
```

**Talking points while typing:**
- `public` → anything outside the class can read/write this
- `{ get; set; }` → auto-property; compiler writes the backing field
- `= "Unknown"` → default value if caller never assigns one
- `CalculateHoursToRead()` uses `Pages` directly — no arguments needed. The object knows its own data.

**Then jump to Program.cs Section B and type:**
```csharp
Book book = new Book();
book.Title = "Ninth House";
book.Pages = 458;
Console.WriteLine($"{book.Title}, {book.Pages} pages.");
Console.WriteLine($"Finish in {book.CalculateHoursToRead():F1} hours.");
```

**Discussion question during the build:**
> "Notice I didn't pass any arguments to `CalculateHoursToRead()`. Why does it still work?"

Answer: because `book` already knows its own `Pages`. The method is a verb attached to the object.

**Expected output:**
```
Ninth House, 458 pages.
Finish in 9.2 hours.
```

---

## Section C — Object initializer + void method (~15 min)

**Build live in Book.cs — add DisplayInfo():**
```csharp
public void DisplayInfo()
{
    Console.WriteLine($"Title: {Title}");
    Console.WriteLine($"Pages: {Pages}");
    Console.WriteLine($"Hours to read: {CalculateHoursToRead():F1}");
}
```

**Then in Program.cs Section C:**
```csharp
Book nextBook = new Book { Title = "Dark Matter", Pages = 401 };
Console.WriteLine($"{nextBook.Title} takes {nextBook.CalculateHoursToRead():F1} hours");
nextBook.DisplayInfo();
```

**Discussion question:**
> "What's the difference between `CalculateHoursToRead` and `DisplayInfo`? When would you use each one?"

Answer:
- `CalculateHoursToRead` **returns a value** (double) → the caller decides how to use/format it
- `DisplayInfo` **returns void** → the method does its own printing

Pick the shape that matches the job. Calculations tend to return values. Display methods tend to be void.

**Expected output for Section C:**
```
Dark Matter takes 8.0 hours
Title: Dark Matter
Pages: 401
Hours to read: 8.0
```

---

## Bridge to M4P1 (~10 min at the end)

Open the Canvas M4P1 page. Walk through the requirements with the class:

- Create a class that represents a real-world object or concept
- Use properties to store information
- Create **at least one** method that displays, summarizes, or calculates
- Display the object's information clearly

Then say: *"Everything you need to complete Phase 1 is on your screen right now. Pick an object that isn't a Book — a Car, a Recipe, a Pet, a Song. Decide 2–4 properties and one method. That's Phase 1."*

Point out M4P1 explicitly forbids:
- Inheritance
- Interfaces
- Abstract classes
- LINQ
- Complex constructors

So they stay in the exact shape we built tonight. The Copilot Plan prompt will suggest more; they should push back and keep it beginner-shaped.

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Forgetting `public` on properties | `error CS0122: 'Book.Title' is inaccessible due to its protection level` | Add `public` keyword |
| Omitting `{ get; set; }` | Compiler treats it as a field, not a property | Explain property vs field |
| Calling instance method with class name | `Book.CalculateHoursToRead()` → compiler error | Call on the object: `book.CalculateHoursToRead()` |
| Forgetting `()` on method call | `book.DisplayInfo` prints a weird reference | Add the parentheses |
| Using `new()` without target type | Only works where the type can be inferred | Prefer `new Book()` for clarity in teaching |
| Mixing file-scoped and block namespace | Confusion when Book.cs has block `namespace Module4_1 { }` and Program.cs has `namespace Module4_1;` | Pick one style and stick with it |

---

## Adaptations from Brittney's demo (`Module4Day1.cs`)

Brittney's demo uses top-level statements with `Book` and `BubbleWrap` declared at the bottom of a single file. Mark's version:

- Uses the classic `namespace` + `public class Program` + `static void Main` layout
- Puts `Book` in its own file (`Book.cs`), same namespace
- Drops the `BubbleWrap` second class — stays focused on one example tonight
- Saves `ToString()` for Day 2 (Module4_2) — it's cleaner paired with collections of objects
- Leaves the object-initializer form for Section C so students see both styles

---

## What to carry into Day 2

Next class (Thursday, `Module4_2`):
- `ToString()` override (bridges to M4P2)
- `List<Book>` with filtering/counting (bridges to M4P3)

Day 2 starts with a quick recap of the Book class — you'll reuse the same Book.cs structure with one method added.

---

## Post-class checklist

- [ ] Commit the completed Module4_1 folder so students can reference it later
- [ ] Note any student question you want to remember in `../notes.md`
- [ ] Note any adaptation you made on the fly so Day 2 can mirror the pacing
