# Module 4 — Day 2 (Thursday): Collections of Objects

**Session code:** `Module4_2`
**Date:** Thursday evening (second class of Module 4)
**Pairs with:** M4P2 (due Saturday) and M4P3 (due Monday) — double-phase night
**Total runtime:** ~2.5 hours of class, live demo is roughly 60–75 min

---

## Lesson goal

By the end of tonight, each student can:

1. Explain that `Console.WriteLine(obj)` and `$"{obj}"` both call `ToString()` implicitly — nothing magic, just the default string conversion.
2. Use object initializer syntax to create and configure an object in one expression.
3. Build a `List<T>` where `T` is their own class.
4. Loop over that list and perform at least one operation: count, find, or search.

This session sets them up for **M4P2** (ToString + implicit display, due Saturday) and **M4P3** (multiple objects in a collection with one meaningful operation, due Monday).

---

## What's different from the originally-planned Day 2

Day 1 ended up covering more than planned. Students already saw:

- `ToString()` override
- `CalculateHoursToRead()` with a private `DifficultyLevel()` helper method
- Methods calling other methods

So tonight's job is **not** to teach ToString from scratch — it's to reinforce the subtle part (implicit calls), add object initializer syntax, and then push into collections. If a student missed Tuesday, 5 minutes in Section A will catch them up.

---

## Thursday cadence reminder

Thursdays are a double-phase night. P2 is due Saturday, P3 due Monday. Section A reinforces M4P2's "implicit display" requirement. Sections C and D are what students need for M4P3. If you run long, trim B — the object initializer can be introduced in Section C when students are building the List.

---

## Pre-class checklist

- [ ] Open `Module4_2/` in VS Code — `Program.cs` should be the only `.cs` file
- [ ] Run `dotnet run` once — Section A already works out of the box, output confirms the recap
- [ ] If red squiggles appear on `Book`, `Ctrl+Shift+P` → `.NET: Restart Language Server` (same fix as Tuesday)
- [ ] Have Canvas open to both M4P2 and M4P3 pages
- [ ] Have `Module4_1/Program.cs` from Tuesday open as reference

---

## Section A — Recap: implicit ToString() (~10 min)

**Already built in the stub — no live typing needed.** Run it, then walk through the output together.

Expected output:
```
=== Section A: Recap ===
Recursion, Blake Crouch 329 pages
Currently reading: Recursion, Blake Crouch 329 pages
Hours to read: 16.45
```

**Discussion question:**
> "Look at line 19 in Program.cs — `Console.WriteLine(book);`. Nowhere do we type `book.ToString()`. So why does our ToString() method run?"

Answer: every class in C# inherits from `object`, which defines a default `ToString()` that returns the type name. `Console.WriteLine` and string interpolation both call `ToString()` on whatever you give them — they ask the object "describe yourself" and print whatever comes back. Because we **overrode** ToString() on Tuesday, our version runs instead of the default.

**Reinforcement line for M4P2:** *"If your Phase 1 program used a `Display()` method with a bunch of `Console.WriteLine` calls, your Phase 2 upgrade is replacing all that with a single ToString() override — because then `Console.WriteLine(book)` IS the display."*

---

## Section B — Object initializer syntax (~15 min)

**Build live:**
```csharp
Book nextBook = new Book
{
    Title = "Dark Matter",
    Author = "Blake Crouch",
    Pages = 342,
    Year = 2016
};
Console.WriteLine(nextBook);
Console.WriteLine($"Hours to read: {nextBook.CalculateHoursToRead():F2}");
```

**Talking points while typing:**
- Same result as the `book.Title = ...` four-line pattern from Section A, written as one expression
- The `{ }` block runs after the constructor — properties get set before the variable `nextBook` is bound
- Each property-set line ends with `,` not `;` (it's a comma-separated list inside braces)
- The `{ }` is optional — `new Book()` still works for zero properties — but useful whenever you want to set multiple

**Discussion question:**
> "Which feels clearer to read — this, or the four-line version from Section A?"

Both work. Verbose form is clearer for learners; initializer is cleaner for real code. Students can pick either for M4P1/M4P2/M4P3.

**Expected output for Section B:**
```
Dark Matter, Blake Crouch 342 pages
Hours to read: 17.10
```

---

## Section C — List<Book> (~15 min)

**Build live — use object initializer to add five books:**
```csharp
library.Add(new Book { Title = "Recursion",             Author = "Blake Crouch",     Pages = 329, Year = 2020 });
library.Add(new Book { Title = "Dark Matter",           Author = "Blake Crouch",     Pages = 342, Year = 2016 });
library.Add(new Book { Title = "Project Hail Mary",     Author = "Andy Weir",        Pages = 476, Year = 2021 });
library.Add(new Book { Title = "Fahrenheit 451",        Author = "Ray Bradbury",     Pages = 249, Year = 1953 });
library.Add(new Book { Title = "The Old Man and the Sea", Author = "Ernest Hemingway", Pages = 127, Year = 1952 });

foreach (Book b in library)
{
    Console.WriteLine(b);
}
```

**Discussion question:**
> "This is the same `List<T>` we used in Module 3. What changed?"

Answer: the element type. In Module 3 we used `List<string>` and `List<int>`. Now `T` is `Book` — our own class. Everything else about lists works identically: `.Add()`, `.Count`, `foreach`, index access.

**Pedagogical hook:** *"A list doesn't care what's in it. It works for every type — the ones that ship with C# and the ones you write yourself."*

**Pedagogical hook #2 (bringing ToString back in):** *"Notice I'm writing `Console.WriteLine(b)` — not `Console.WriteLine(b.ToString())`. The foreach doesn't care either. It just prints whatever each book's ToString() returns."*

**Expected output:**
```
Recursion, Blake Crouch 329 pages
Dark Matter, Blake Crouch 342 pages
Project Hail Mary, Andy Weir 476 pages
Fahrenheit 451, Ray Bradbury 249 pages
The Old Man and the Sea, Ernest Hemingway 127 pages
```

---

## Section D — Count / Find / Search (~15 min, bridges to M4P3)

M4P3 requires: multiple objects stored in a collection, with **at least one** meaningful operation (summary, search, filter, count, or comparison). Demo three patterns so students can pick one.

**Pattern 1 — COUNT (filter + counter):**
```csharp
int longBookCount = 0;
foreach (Book b in library)
{
    if (b.Pages > 300)
    {
        longBookCount++;
    }
}
Console.WriteLine($"Books over 300 pages: {longBookCount}");
```

Expected output: `Books over 300 pages: 3`

**Pattern 2 — FIND (max by property):**
```csharp
Book longest = library[0];
foreach (Book b in library)
{
    if (b.Pages > longest.Pages)
    {
        longest = b;
    }
}
Console.WriteLine($"Longest: {longest}");
```

Expected output: `Longest: Project Hail Mary, Andy Weir 476 pages`

**Discussion question:**
> "Why do I start `longest = library[0]` instead of `null`?"

Answer: so the comparison on the first iteration has something to compare against. Starting with null would need an extra null-check inside the loop.

**Pattern 3 — SEARCH (by author):**
```csharp
string query = "Blake Crouch";
Console.WriteLine($"Books by {query}:");
foreach (Book b in library)
{
    if (b.Author == query)
    {
        Console.WriteLine($"  {b}");
    }
}
```

Expected output:
```
Books by Blake Crouch:
  Recursion, Blake Crouch 329 pages
  Dark Matter, Blake Crouch 342 pages
```

**Explicitly avoid `.Where()`, `.Count()`, `.OrderBy()`, `.First()` — anything LINQ.** M4P3 excludes LINQ. The `foreach` + `if` form is what students should use.

---

## Bridge to M4P2 and M4P3 (~10 min at the end)

Open Canvas M4P2 and walk through:
- Revise your class to include a `ToString()` method ← **they already did this Tuesday if they followed along**
- Use `ToString()` to return a clear text description
- Display the object using `ToString()` **implicitly** (i.e., `Console.WriteLine(obj)` or `$"{obj}"`)
- Keep Phase 1 functionality

Then M4P3:
- Create **multiple** objects from your class
- Store them in a **collection**
- Use each object's behavior while processing the collection
- Include **at least one** summary/search/filter/count/comparison

**Say explicitly:** *"Your class from Phase 1 doesn't change. Add (or verify) ToString() for P2. Then add a List and one operation for P3. Don't rewrite — add."*

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Missing `override` keyword | `hides inherited member — use new or override` warning | Add `override` |
| Wrong return type on ToString | `error CS0508: return type must be 'string'` | Must be `string`, not `void` |
| Object initializer uses `;` instead of `,` between properties | `error CS1003: ',' expected` | Properties inside `{ }` are comma-separated |
| Calling `.ToString()` explicitly everywhere | `Console.WriteLine(book.ToString())` | Works, but implicit is the P2 goal — show both, then let implicit win |
| Using LINQ because Copilot suggested it | `.Where()`, `.Count(x => ...)` showing up | Rewrite with foreach + if. P3 explicitly forbids LINQ. |
| Red squiggles on `Book` or `List<Book>` | VS Code language server lag | `Ctrl+Shift+P` → `.NET: Restart Language Server` |
| Nullable warnings on properties | `CS8618: Non-nullable property must contain a non-null value` | Either initialize with `= ""` or ignore the warning for now — not worth derailing class |

---

## Adaptations from Brittney's demo (`Module4Prep.cs`)

Brittney's demo covers ToString and introduces inheritance + abstract classes with the Candy/Peppermint example. **We're skipping all inheritance work tonight** because:

- M4P1 / M4P2 / M4P3 explicitly forbid inheritance, interfaces, and abstract classes
- The AI-first course design means students need to resist Copilot's temptation to use advanced features
- Tuesday already covered the ToString portion, so tonight can focus on collections

Tonight stays single-class. `Book` extends nothing. Students build one class with properties, a method, and a ToString override, then process a list of them. That's the Phase 2/3 shape.

---

## What to carry into Module 5

Next Tuesday starts Module 5 (defensive design). The Book class and List<Book> pattern carry forward. Students will layer validation on top — `if (pages < 0) throw...`, bounds-checking in setters, guard clauses in methods.

Nothing to remove tonight. Everything we built is foundation Module 5 builds on.

---

## Post-class checklist

- [ ] Commit the completed Module4_2 folder
- [ ] Note any question worth remembering in `../notes.md`
- [ ] Spot-check that both students have M4P1 submitted (it was due Saturday — any gaps become M4P2 blockers)
- [ ] Message anyone who was quiet during Section D — that's the one that trips people up
