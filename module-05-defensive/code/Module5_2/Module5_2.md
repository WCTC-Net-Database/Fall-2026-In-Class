# Module 5 — Day 2 (Thursday): Throwing and Catching Exceptions

**Session code:** `Module5_2`
**Date:** Thursday evening (second class of Module 5)
**Pairs with:** M5P2 (add input validation, due Saturday) and M5P3 (add exception handling, due Monday)
**Total runtime:** ~2.5 hours of class, live demo is roughly 60–75 min

---

## Where we are

Tuesday (Module5_1) landed with a four-file project:

- **Program.cs** — three-progression validation demo (while loop → do/while → `Validate.AskForString`), pass-by-value vs pass-by-reference prerequisite, inline do/while for Pages. Final `books.Add(...)` commented out.
- **Book.cs** — `{ get; init; }` on `Pages`, `{ get; set; }` on `Year`, `TrySetYear(int) : bool`, `CalculateHoursToRead` with private `DifficultyLevel`.
- **Library.cs** — 19-book preloaded collection, `CheckOutBook`, `FindBook`. Teaching artifact: `// newBook.Pages = 100; // cannot do if the setter is "init"`.
- **Validate.cs** — static utility: `AskForString(ref string, ...)`, `PassValue`, `PassReference`.

Day 2 picks up exactly there. Same four files, same namespace style, same patterns. Tonight adds the exception layer on top.

---

## Lesson goal

By the end of tonight, each student can:

1. Explain when to `throw` an exception vs when to return `false` from a Try-method.
2. Write a method that throws `ArgumentOutOfRangeException` for out-of-bounds arguments.
3. Catch an exception with `try/catch` and display a clear message instead of crashing.
4. Recognize the difference between "bad input" (`ArgumentException` family) and "bad state" (`InvalidOperationException`).

This session reinforces **M5P2** (validation, due Saturday — students already have the tools from Tuesday) and sets up **M5P3** (exceptions, due Monday).

---

## Thursday cadence reminder

Thursdays are a double-phase night. P2 is due Saturday, P3 due Monday. Tonight bridges both:

- Section A is a quick 5-minute recap showing Day 1's `TrySetYear` still works
- Sections B, C, D are what they need for P3 (exceptions)

If you run long, trim Section A entirely — it's a hard-coded demo that proves nothing new; students saw it Tuesday.

---

## Pre-class checklist

- [ ] Open `Module5_2/` in VS Code — `Program.cs` compiles and Section A runs out of the box
- [ ] If red squiggles appear, `Ctrl+Shift+P` → `.NET: Restart Language Server`
- [ ] Have Canvas open to both M5P2 and M5P3 pages
- [ ] Have `Module5_1/Program.cs` open in a second window as reference for Tuesday's Validate helpers

---

## Section A — Recap (~5 min)

Already built in the stub, hard-coded (no interactive prompts). Run it, walk through the output:

```
=== Section A: Recap ===
Year accepted: Recursion, Blake Crouch 329 pages, (2020)
Rejected year 10000 (TrySetYear returned false)
```

**Quick-check question:**
> "Line 2 says 'Rejected year 10000'. What did we actually do when the user's hypothetical year was out of range?"

Answer: `TrySetYear(10000)` returned `false`. We checked the return value. We printed a message. **No crash.** Polite failure.

**Setup for Section B:** *"Polite failure has one weakness. What if the caller forgets to check the return value?"*

---

## Section B — throw instead of return (~15 min)

**Discussion question first:**
> "If I write `userBook.TrySetYear(10000);` but ignore the bool it returns, what happens?"

Answer: nothing. The year doesn't update, but the program keeps running as if everything was fine. Silent failure. That's worse than a crash, because now you have a bug that doesn't show up for 20 more lines.

**Build live — add SetYear to Book.cs** (right under the existing `TrySetYear`):
```csharp
public void SetYear(int year)
{
    if (year <= 0 || year > 9999)
    {
        throw new ArgumentOutOfRangeException(
            nameof(year),
            "Year must be between 1 and 9999"
        );
    }

    Year = year;
}
```

**Talking points while typing:**
- `throw new ArgumentOutOfRangeException(...)` — the `new` builds the exception object, `throw` shoots it up the call stack
- `nameof(year)` — the parameter NAME as a string (compiler-checked; if we rename the parameter the string updates automatically)
- No return type needed — successful case just falls through to the end
- The validation logic is IDENTICAL to `TrySetYear`; only the failure mode differs

**Then in Main — call it badly and watch the crash:**
```csharp
book.SetYear(10000);
```

Run. You get an unhandled exception:
```
Unhandled exception. System.ArgumentOutOfRangeException: Year must be between 1 and 9999 (Parameter 'year')
```

**Pedagogical hook:** *"This is LOUDER than returning false. The program stopped. You can't miss it. That's the whole point — this error is too important to let the caller ignore."*

But we threw without catching. Section C fixes that.

---

## Section C — try/catch at the call site (~15 min)

**Build live — wrap the SetYear call:**
```csharp
try
{
    book.SetYear(10000);
    Console.WriteLine("This line only runs if SetYear succeeded");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

Console.WriteLine("Program continues normally after the catch");
```

Run. Output:
```
Caught: Year must be between 1 and 9999 (Parameter 'year')
Program continues normally after the catch
```

**Talking points:**
- The `try` block runs top-to-bottom; on `throw`, control jumps to the matching `catch`
- Line "This line only runs if SetYear succeeded" is SKIPPED on throw — proves the exception interrupted execution
- The line AFTER the try/catch runs — program recovers
- `ex.Message` is the string we passed into the exception constructor

**Discussion question:**
> "Why `catch (ArgumentOutOfRangeException ex)` and not just `catch (Exception ex)`?"

Answer: specific catches are safer. If you catch everything, you also catch bugs you didn't predict (like `NullReferenceException` from a typo). Catch the specific type you expect, let anything else bubble up.

**The two patterns side by side (student takeaway for M5P3):**

| Pattern | When to use |
|---|---|
| `TrySetYear → bool` | User can retry; caller decides what to do about failure |
| `SetYear → throws` | Rule violation; caller MUST acknowledge the error |

Both are valid defensive patterns. Students can pick which one per situation in their M5P3.

---

## Section D — InvalidOperationException for bad state (~20 min, bridges to M5P3)

**Framing:**
> "So far every exception has been about INPUT — a bad number, an out-of-range value. There's a second family: BAD STATE. The input is fine, but the OPERATION doesn't make sense right now."

Example: checking out a library book. The title is spelled correctly. The book exists. But it's already checked out. Nothing about the INPUT is wrong — the problem is the STATE of the library.

**Build live — add IsCheckedOut to Book.cs:**
```csharp
public bool IsCheckedOut { get; set; }
```

**Build live — add CheckOut to Library.cs:**
```csharp
public void CheckOut(string title)
{
    Book? found = null;
    foreach (var b in Books)
    {
        if (b.Title == title)
        {
            found = b;
            break;
        }
    }

    if (found == null)
    {
        throw new ArgumentException($"No book titled '{title}'");
    }

    if (found.IsCheckedOut)
    {
        throw new InvalidOperationException(
            $"'{title}' is already checked out"
        );
    }

    found.IsCheckedOut = true;
}
```

**Talking points:**
- Two possible failure modes, two different exception types
- `ArgumentException` for "the title you gave me doesn't exist" — bad INPUT
- `InvalidOperationException` for "the title exists but you can't check it out right now" — bad STATE
- Choosing the right exception type is part of the design

**Build live — exercise it in Main:**
```csharp
try
{
    library.CheckOut("Recursion");
    Console.WriteLine("Checked out Recursion");

    library.CheckOut("Recursion");   // already checked out — boom
    Console.WriteLine("This never runs");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Rule violation: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Bad title: {ex.Message}");
}
```

**Discussion question:**
> "Why are there TWO catch blocks?"

Answer: different exception types get different handling. If the user typed a title that doesn't exist, you'd probably show a "did you mean..." suggestion. If the book is already checked out, you'd offer to join the waitlist. Different errors, different UX.

**Order matters:** more specific catches go first. Both `InvalidOperationException` and `ArgumentException` are subclasses of `Exception` — if we wrote `catch (Exception)` first, the specific catches would be unreachable (compiler error).

---

## Bridge to M5P2 and M5P3 (~10 min at the end)

Open Canvas M5P2 and walk through:
- Add input validation to prevent invalid/missing/unreasonable values
- Give clear feedback when input isn't accepted
- Allow the user to correct the invalid input where appropriate
- Keep original collection functionality working

Then M5P3:
- Add exception handling to Module 4 project
- Use `try/catch` to handle **at least one** error gracefully
- Throw **at least one** built-in exception when a program rule is violated
- Display a clear message when caught
- Keep validation and collection functionality working

**Say explicitly:** *"Phase 2 is what we did Tuesday with Validate.AskForString and the inline do/while for pages — reject bad input, let the user try again. Phase 3 is the exception layer on top — when the user tries to do something the program cannot allow (checking out a checked-out book, attacking with no health, dividing by zero), the method throws, and your Main catches."*

**Realistic per-student targets:**

- **Isaiah:** his Bicycle already validates input (AskUserString, AskUserDouble). For M5P3, the natural throw is inside his `BicycleTournament.FilterByColor` — throw `InvalidOperationException` if `_bicycles.Count == 0` (can't filter an empty collection). Or throw from a `StartRide()` method if speed > 100.
- **Kimberlie:** her CoffeeOrder is the natural place. Throw `ArgumentOutOfRangeException` from a `SetPrice(decimal)` method if price < 0. Or throw `InvalidOperationException` from `ExtraShot()` if it's already been called once (prevent double-shots).

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Forgot the `new` keyword before the exception | `CS0120: Object reference required` or similar | Always `throw new ExceptionType(...)` |
| Catching `Exception` too broadly | Hides bugs; makes everything look like a rule violation | Use specific types (`ArgumentOutOfRangeException`, `InvalidOperationException`) |
| Multiple catches in wrong order | Compiler error: "A previous catch clause already catches..." | Specific first, general last |
| `nameof(year)` misspelled | Compiler error — can't resolve `year` | Must match the actual parameter name |
| Using `throw;` vs `throw ex;` | Subtle: `throw;` preserves stack trace, `throw ex;` resets it | For Phase 3, either works — but in production prefer bare `throw;` |
| Changing Pages setter to throw | Pages is `{ get; init; }` — cannot mutate after construction | Use Year instead (it's `{ get; set; }`); or demo on a new property |

---

## Adaptations from Brittney's demo (`Module5Demo.cs`)

Brittney uses a Player game — Lexa taking damage, attacking, leveling up. Her `Player.SetLevel(int)` throws `ArgumentOutOfRangeException` for `level < 1 || level > 10`, and `Player.Attack()` throws `InvalidOperationException` when `Health == 0`. Same patterns we're teaching — we just applied them to Book/Library for continuity with Module 4.

If a student wants to see the Player example as a bonus reference, Brittney's file is in `../brittney-demo/Module5Demo.cs`. Works well as a 5-minute "here's another example of the same shape."

---

## Optional extension: Validate.AskForInt

Tuesday we extracted `AskForString`. Pages validation was still inline do/while. If time allows (likely won't), show the parallel `AskForInt(ref int, string prompt, string errorMessage)` extraction in `Validate.cs` — it mirrors `AskForString` exactly, just with `int.TryParse` instead of `IsNullOrWhiteSpace`. Scaffolded as a TODO at the bottom of Validate.cs.

Save this for next session or leave as homework — tonight's core content is exceptions.

---

## What to carry into Module 6

Module 6 is persistence — saving the library to a file, reading it back. The defensive design from Module 5 pays off because:
- Deserialized data goes through the SAME validating setters/throwers
- File I/O operations throw their own exceptions (`FileNotFoundException`, `IOException`) that we'll catch

Nothing to remove tonight. Everything carries forward.

---

## Post-class checklist

- [ ] Commit the completed Module5_2 folder
- [ ] Note any question worth remembering in `../notes.md`
- [ ] Message anyone who was quiet during Section D — the two-exception-type distinction is where most beginners get fuzzy
