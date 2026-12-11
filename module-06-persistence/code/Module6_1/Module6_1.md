# Module 6 — Day 1 (Tuesday): File I/O and JSON Persistence

**Session code:** `Module6_1`
**Date:** Tuesday evening (only class of Module 6 — Thanksgiving break Thursday)
**Pairs with:** M6P1 (persistence added to the Module 4/5 program, due following week)
**Total runtime:** ~2.5 hours of class, live demo is roughly 60–75 min

---

## Where we are

Module 5 landed with a four-file project that validates input and throws/catches exceptions for rule violations:

- **Book.cs** — `{ get; init; }` on `Pages`, `{ get; set; }` on `Year`, `IsCheckedOut`, `TrySetYear` (polite), `SetYear` (throws `ArgumentOutOfRangeException`).
- **Library.cs** — 19-book preloaded collection, `CheckOutBook` (throws `ArgumentException` for not-found, `InvalidOperationException` for already-checked-out), `FindBook`.
- **Validate.cs** — static utility: `AskForString(ref string, ...)`, `PassValue`, `PassReference`.
- **Program.cs** — exercises the above.

All four files carry forward verbatim. Module 6 adds two new files:

- **JsonFileHelper.cs** — generic, type-agnostic JSON<->file plumbing. Pre-built as class infrastructure.
- **Persistence.cs** — Book-specific domain layer that USES the helper. Built live tonight.

The two-file split is the SOLID lesson for this module — see the "Why two classes" section below before Section B.

---

## Lesson goal

By the end of tonight, each student can:

1. Explain in one sentence why their Module 5 program "forgets everything" between runs.
2. Serialize a `List<T>` to a JSON file with `JsonSerializer.Serialize` and `File.WriteAllText`.
3. Deserialize a JSON file back into a `List<T>` with `File.ReadAllText` and `JsonSerializer.Deserialize<T>`.
4. Catch `JsonException`, `IOException`, and `UnauthorizedAccessException` so a bad file doesn't crash the program.
5. Name **two** SOLID principles applied by the `JsonFileHelper` / `Persistence` split (SRP + OCP minimum; DIP is a stretch).

This session gives students everything they need for **M6P1**: add save/load to their Module 4/5 project so their data survives program restart.

---

## Why we're doing this now

Modules 1–4 taught "make it work." Module 5 taught "make it safe." Module 6 teaches "make it last."

Everything our Library does today — adding books, checking books out — happens in RAM and evaporates when the process exits. That was fine when the lesson was about objects and validation. But a program that can't remember isn't a useful program; it's a math problem with pretty output.

Persistence also gives us a natural proving ground for Module 5's exception work. File I/O throws its own family of exceptions. We don't have to invent reasons to use try/catch anymore — the operating system hands them to us.

---

## Thanksgiving-week cadence reminder

No Thursday class this week. That means:
- M6P1 due date shifts to the following week (Monday Dec 1 or the next class)
- Tonight carries the full module — no safety net of a second night to catch up
- If something runs long, trim Section D, not A/B/C. A/B/C is the assignment.

---

## Pre-class checklist

- [ ] Open `Module6_1/` in VS Code — all four Module 5 files carry forward, Section A runs out of the box
- [ ] `dotnet run` once to confirm Section A prints the "19 → 20 → re-run and poof" message
- [ ] Have Canvas open to the M6P1 page
- [ ] Have `Module5_2/Program.cs` open in a second window as a reference for the try/catch patterns we're about to reuse
- [ ] Have [Module6_1-reference.md](./Module6_1-reference.md) open in a second window as backstop

---

## Why two classes — the SOLID frame (~5 min, before Section B)

Before building anything, open `JsonFileHelper.cs` and walk through it. Ask:

> "What does this class know about Books? Libraries? Pets? Players?"

Answer: **nothing**. It's generic over `<T>`. It handles JSON options and file I/O. That's it.

Now open `Persistence.cs` (empty — we're about to build it). Say:

> "This class is going to know about Books. It's going to make Book-specific decisions: what should `LoadBooks` return if the file is missing? Is a missing file an error, or is it fine? That's a BOOK question, not a JSON question. So we're going to put it here, not there."

Pull SOLID back into the frame — students saw SRP/OCP/LSP/ISP/DIP in Modules 3–5.

| Principle | How this split demonstrates it |
|---|---|
| **S**RP | JsonFileHelper has ONE reason to change (JSON library behavior). Persistence has ONE reason to change (Book domain rules). If both lived in one class, changing either would force us to touch the other. |
| **O**CP | JsonFileHelper is generic `<T>`. Adding Pet persistence doesn't modify it — you write a new `PetPersistence` layer. **O**pen to extension (new types), **c**losed to modification (helper stays as-is). |
| **D**IP (lightly) | Persistence depends on `JsonFileHelper.Save/Load<T>` — a higher-level abstraction — not directly on `System.Text.Json.JsonSerializer`. If we swap to Newtonsoft.Json tomorrow, only the helper changes. |

**Pedagogical hook:** *"SOLID isn't just an acronym we memorize for the midterm. It's a shape you can feel when you're designing. When you catch yourself thinking 'wait, this class is doing two different things,' that's SRP talking. The fix is almost always: split."*

**Keep it tight.** This is a 5-minute framing conversation, not a lecture. Move into Section B before students zone out on theory.

---

## Section A — Recap: the forgetting problem (~5 min)

Section A is pre-built. Run it, read the output together:

```
=== Section A: The Library forgets everything ===
Library starts with 19 books.
After adding one: 20 books.
Now exit and re-run. Watch the count drop back to 19.
```

Exit (Ctrl+C or let it finish). Re-run. Count prints as 19 again. The added book is gone.

**Discussion question:**
> "Where did that book live? Why didn't it survive?"

Answer: RAM. The `List<Book>` is a chunk of memory owned by our running process. When the process exits, the OS reclaims that memory. Nothing is written to disk unless we explicitly write it.

**Setup for Section B:** *"To survive restart, data has to leave RAM and land on disk. Tonight we learn the standard .NET way to do that."*

---

## Section B — Save to JSON (~15 min)

**Framing:**
> "There are lots of ways to write data to a file. Plain text, CSV, binary, XML, JSON. Today we're learning JSON — it's the most common data format on the modern web, it's human-readable, and .NET has first-class support for it."

Open `JsonFileHelper.cs` and walk the three lines that do the actual work:

```csharp
private static readonly JsonSerializerOptions Options =
    new(JsonSerializerDefaults.Web) { WriteIndented = true };

public static void Save<T>(T data, string path)
{
    string json = JsonSerializer.Serialize(data, Options);
    File.WriteAllText(path, json);
}
```

**Talking points:**
- `using System.Text.Json;` at the top — the JSON library is built into .NET, no NuGet package
- `static class` — same pattern as `Validate.cs`. Utility methods, no state, no `new`
- `JsonSerializerDefaults.Web` — sets camelCase keys and case-insensitive matching (the modern default)
- `WriteIndented = true` — pretty-printed output; non-negotiable for learning, optional for production
- `JsonSerializer.Serialize(data, Options)` — turns the whole object into one big string
- `File.WriteAllText(path, json)` — writes the string to disk, overwriting whatever was there
- `<T>` — generic. The helper doesn't care if it's a List of Books, a single Pet, or a Dictionary of CoffeeOrders. Same code.

**Now build Persistence.cs live** — a new static utility class that uses the helper:

```csharp
namespace Module6_1
{
    public static class Persistence
    {
        public static void SaveBooks(List<Book> books, string path)
        {
            JsonFileHelper.Save(books, path);
        }
    }
}
```

**Discussion question:**
> "This is a one-line method. Why don't we just call JsonFileHelper.Save directly from Main?"

Answer: because the method NAME is doing work. `Persistence.SaveBooks` tells the reader what kind of save this is. If next week we decide to encrypt the file, or add a timestamp, or validate the list before saving — all of that lives IN this method, not scattered across every call site. The thin wrapper buys us a stable API that can grow.

**Then in Main — call it after the `Books.Add`:**

```csharp
Persistence.SaveBooks(library.Books, "library.json");
Console.WriteLine("Library saved. Check bin/Debug/net10.0/library.json.");
```

Run. Then open `bin/Debug/net10.0/library.json` in VS Code. Students see:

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
  ...
]
```

**Pedagogical hook:** *"Notice every property of Book is in there — even `isCheckedOut`, even `publisher` with its default 'Unknown'. The serializer walks every public property. Private fields and methods are invisible to it."*

**Where did the file go?** The current working directory, which for `dotnet run` is `bin/Debug/net10.0/`. This trips up every student at some point. Say it twice.

---

## Section C — Load from JSON (~15 min)

**Framing:**
> "Saving is only half of persistence. If we save but don't load, the file sits on disk doing nothing. The whole point is that the NEXT run of the program picks up where the last one left off."

Open `JsonFileHelper.cs` and walk the `Load<T>` method students haven't seen yet:

```csharp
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
```

**Talking points:**
- Two guard clauses: file doesn't exist → `default`; file exists but is empty → `default`
- `T?` and `default` — generic null. For reference types (like `List<Book>`) that's `null`. The caller decides what to do with it.
- `JsonSerializer.Deserialize<T>(json, Options)` — the `<T>` is the shape the serializer expects to read

**Now build the Book-specific wrapper live — add to `Persistence.cs`:**

```csharp
public static List<Book> LoadBooks(string path)
{
    return JsonFileHelper.Load<List<Book>>(path) ?? new List<Book>();
}
```

**Discussion question:**
> "The helper returns `List<Book>?` — which could be null. Where did we decide that null means 'empty list'?"

Answer: right here, in `LoadBooks`. That's a Book-domain decision. For some domains, a missing file might be a hard error. For a Pet app you might want to prompt the user. For our Library, 'no save file yet' is just 'first run' — empty list is the sensible answer.

**Pedagogical hook:** *"Notice how little code is in LoadBooks. The helper does the heavy lifting; the domain layer just applies the ONE Book-specific decision — what does 'no data' mean to us? THAT's SRP: each class has one axis of change. If next semester we want to change the failure strategy to 'crash loudly,' we change this one line. If we want to switch to XML, we change the helper. Nothing bleeds across the boundary."*

**Then in Main — load BEFORE adding the live-demo book:**

```csharp
Library library = new Library();
library.Books = Persistence.LoadBooks("library.json");
Console.WriteLine($"Loaded {library.Books.Count} books from disk.");
```

Run once. Count prints 20 — the book we saved last run is BACK.

**Pedagogical hook:** *"This is the moment persistence happens. Our program just picked up where it left off last time. Our 20th book remembered itself across a process restart."*

**Discussion question:**
> "What happens if I delete library.json and run again?"

Try it. Count prints 0. That's Section A's starting state but worse — we also skipped the 19 default books because the loaded list REPLACED them.

Acknowledge this is a real design choice — do you preserve the default books, or does the saved file win? In this demo the saved file wins. In M6P1 students can pick either way.

---

## Section D — Catch the failures (~15 min)

**Framing:**
> "File I/O is the most dangerous thing we've done in this class. Three things can go wrong that we haven't handled yet."

**Build live — show each failure one at a time.**

### Failure 1: Corrupt JSON

With `library.json` present and valid, run the program. Works fine. Now:
1. Open `library.json` in VS Code
2. Delete the opening `[`
3. Save
4. Re-run

Program crashes with an unhandled `JsonException`. Point at the type.

### Failure 2: File locked by another process

Harder to demo on Windows, but describe it: if Word or another process has the file open with an exclusive lock, `File.ReadAllText` throws `IOException`. Same category: `UnauthorizedAccessException` if the user doesn't have read permission.

### Fix: try/catch in the DOMAIN layer, not the helper

**Discussion question before typing:**
> "Where should the try/catch go — in JsonFileHelper or in Persistence? Why?"

Answer: in `Persistence`. The helper doesn't know what to do when parsing fails. Returning an empty list is a BOOK decision. For a different app (a banking ledger, say), swallowing a corrupt-file error and returning empty would be catastrophic — you'd want to crash loudly. SOLID again: error strategy is a separate responsibility, and it lives in the domain.

**Build live — wrap the helper call in Persistence.LoadBooks:**

```csharp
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
```

**Talking points:**
- This is the SAME try/catch shape from Module 5 Day 2 — the only new thing is which exception types to catch
- `when (ex is IOException or UnauthorizedAccessException)` — the `when` keyword adds a filter; catches only if the type matches one of those
- Each catch returns an empty list — the program keeps running with no books rather than crashing
- We log the real `ex.Message` so a student debugging later knows what actually failed
- JsonFileHelper THROWS the exception. Persistence CATCHES it and applies Book-domain policy. Clean separation.

Re-run with the corrupt file. Instead of crashing, we see:
```
Could not parse library file: 'J' is an invalid start of a value...
Loaded 0 books from disk.
```

Program continues. That's the whole point.

**Pedagogical hook:** *"Module 5 taught us to throw. Module 6 teaches us what a program looks like when the exceptions aren't ours — when the OS or a parsing library throws at us, and we're the ones catching."*

---

## Bridge to M6P1 (~10 min at the end)

Open Canvas M6P1 and walk through the requirements with the class. The typical shape of M6P1 is:

- Add save/load to your Module 4/5 project
- Pick a data format (JSON is recommended)
- Save on program exit (or on demand via a menu option)
- Load on program start
- Handle the "file doesn't exist on first run" case gracefully
- Handle at least one error path (corrupt file, IO error) without crashing

**Realistic per-student targets:**

- **Isaiah:** his `BicycleTournament` has a `List<Bicycle>`. Natural save/load: `Persistence.SaveBicycles(tournament.Bicycles, "bicycles.json")` on exit, `LoadBicycles` on start. His validation stays intact — `Bicycle` already protects itself at construction time, so loaded data goes through the same gates.
- **Kimberlie:** her `List<CoffeeOrder>`. Natural save/load: the same shape. Her `Price` validation needs to stay honest — if a corrupt file has a negative price, the deserializer will assign it (no setter validation), so she may want a post-load sweep that rejects invalid orders. Good M6P3 material if it exists.

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| "The file didn't save" | Looking in project root; file is in `bin/Debug/net10.0/` | Current working directory is where `dotnet run` puts the binary |
| `JsonException: 'J' is an invalid start of a value` | Malformed JSON, or file is open in another editor that corrupted it | Check the file contents; close other editors |
| Deserialize returns an empty list even though file has data | `Deserialize<Book>` instead of `Deserialize<List<Book>>` | The generic parameter must match the file's shape |
| Properties with `{ get; init; }` don't deserialize | Actually they DO — `init` setters are callable during JSON construction | No fix needed; just mention it so students aren't surprised |
| Forgot `using System.Text.Json;` | `CS0246: The type or namespace name 'JsonSerializer' could not be found` | Add the using at the top of Persistence.cs |
| Catches `Exception` broadly | Hides parse bugs as "IO problems" | Specific types first: `JsonException`, then `IOException` family |
| Running from a different working directory and getting different file behavior | `dotnet run` vs running the .exe directly resolves differently | Use `Path.Combine(AppContext.BaseDirectory, "library.json")` if it matters |

---

## Adaptations from Brittney's demo (`Module6Prep.cs`)

Brittney uses a `Pet` class (Name, Age) in a menu-driven app with Add/Remove/List/Save/Exit. Her patterns:
- `JsonSerializerOptions` with `WriteIndented` — same as ours
- `LoadPets()` with guard clauses for file-missing and empty-string — same as ours
- `catch (JsonException)` and `catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)` — same as ours

We swapped Pet for Book/Library to maintain continuity with Modules 4–5. The bigger adaptation: Brittney's demo keeps everything in one place (JSON options, file I/O, and domain logic all in `LoadPets`/`SavePets`). We split it into `JsonFileHelper` (generic plumbing) + `Persistence` (Book domain) to give students a concrete SOLID example. Same end behavior, better shape.

If a student asks about Brittney's menu-driven pattern (Add/Remove/List/Save/Exit loop), that's a good M6P1 extension target — the four-section demo tonight shows the mechanics; the menu is just a wrapper around them.

---

## Optional extension: Save on exit via a menu

If time allows (likely tight because of Thanksgiving-week single class), add to Main:

```csharp
do
{
    Console.WriteLine("1. Add Book  2. List  3. Save  4. Quit");
    string choice = Console.ReadLine() ?? "";
    // ...
    if (choice == "4")
    {
        Persistence.SaveBooks(library.Books, "library.json");
        break;
    }
}
while (true);
```

Saves on quit so no work is lost. Good bridge to how most real apps handle it.

---

## What to carry into Module 7 and the midterm

Module 7 is midterm review week. The midterm program (M8) is a bigger version of what students have been building: a themed object collection with validation, exceptions, persistence, and basic analysis. Everything from Modules 1–6 shows up.

Nothing to remove tonight. Everything carries forward.

---

## Post-class checklist

- [ ] Commit the completed Module6_1 folder (including Persistence.cs)
- [ ] Note any question worth remembering in `../notes.md`
- [ ] Check in with both students one-on-one about M6P1 scope — single class + Thanksgiving makes this the tightest week; better to call out a scope cut early than let them silently struggle
- [ ] If anyone asked a SOLID question tonight, note it — this is the first time they've seen SRP applied inside the SAME feature (vs. across unrelated classes). Worth revisiting in midterm review.
