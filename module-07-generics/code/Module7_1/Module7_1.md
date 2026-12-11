# Module 7 — Day 1 (Tuesday): Generics

**Session code:** `Module7_1`
**Date:** Tuesday evening, Dec 1 (first class after Thanksgiving break)
**Pairs with:** No new assignment. M6 Project phases 1-3 are the active work.
**Total runtime:** ~2.5 hours of class, live demo roughly 60 min

---

## Where we are

Nov 24 (Module 6) landed with inline `SaveData(List<Book>)` and `LoadData()` methods on Program. They work. The library persists across runs, students saw it, we skipped generics that night because it was too much new material at once.

Tonight we come back for the generics piece. The Module 6 code is still on screen as the starting point. The duplication is already there, waiting to be seen.

Brittney didn't add any Canvas content for this week or next. These four remaining classes are ours to fill. Tonight is generics. Thursday (Dec 3) is interfaces. Dec 8 and Dec 10 are work/presentation sessions.

---

## Lesson goal

By the end of tonight, each student can:

1. Explain in one sentence what `T` means in `List<T>` or a generic method signature.
2. Write a generic method that takes `<T>` as a type parameter.
3. Call the same generic method with two different types and see it work for both.
4. Name the DRY violation that generics solve: "same code with a different type".

No new M6 content is introduced. This is a quality-of-code lesson layered on what they already built.

---

## Thanksgiving-break reentry

This is the first class back after a 6-day break. Expect fuzzy memory on the Module 6 details. Spend Section A longer than usual (10 min instead of 5). Have them run the Module 6 code before touching anything.

---

## Pre-class checklist

- [ ] Open `code/Module7_1` in VS Code. Confirm Section A runs clean.
- [ ] Open `Module6_1/Program.cs` in a second window as the "before" picture (same code, different folder). Students saw it last week.
- [ ] Open [Module7_1-reference.md](./Module7_1-reference.md) in a third window as the backstop.
- [ ] Confirm `library.json` from the Module 6 demo exists in `Module7_1/bin/Debug/net10.0/`, or delete it so first run is clean.

---

## Section A — Recap: where we left off (~10 min)

Run the code. Walk the output:

```
=== Section A: Where we left off (Module 6 state) ===
Library starts with 19 books.
After adding one: 20 books.
Saved!
Loading back from disk:
Recursion, Blake Crouch, 2020, 329 pages
Dark Matter, Blake Crouch, 2016, 342 pages
...
```

Point at the `SaveData` and `LoadData` methods below Main. These are what we wrote Nov 24. Save takes a `List<Book>` and writes JSON. Load reads JSON and gives back a `List<Book>`.

Transition line: "This works. Now let's break it by pretending we want to do more."

---

## Section B — The duplication problem (~15 min)

**Discussion question:**
> "If we wanted to save a `List<Pet>` to its own file, what would we write?"

Let a student answer. The answer they'll reach is: "another method like `SaveData` but for Pets."

Write it on screen next to the existing `SaveData`:

```csharp
public static void SavePets(List<Pet> pets)
{
    JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    string json = JsonSerializer.Serialize(pets, Options);
    File.WriteAllText("pets.json", json);
    Console.WriteLine("Saved!");
}
```

(You don't need a Pet class actually on disk. This is a pedagogical example. Just type it in and let it sit there with a red squiggle. That's part of the point.)

Then ask: "What about `LoadPets`?" Same exercise. Same shape.

Now point at what's duplicated between `SaveData` and `SavePets`:

- `JsonSerializerOptions` created exactly the same way twice
- `JsonSerializer.Serialize` called the same way
- `File.WriteAllText` called the same way
- Only the `List<T>` type and the filename change

**Pedagogical hook:** "You've seen this shape before. In Module 4 the AI feedback kept flagging copy-paste code. That's what we have here. Every new type means another near-identical method. That's a design problem waiting to get worse."

**Setup for Section C:** "What if we could write Save once and have it work for any type? That's what generics do."

---

## Section C — Generic methods (~25 min)

**Framing:**
> "Students already use generic types every day. `List<Book>`. `List<string>`. `Dictionary<string, int>`. The `<T>` inside those angle brackets is a type parameter. The `List` class was written once and reused across every type the language supports. We can write methods the same way."

**Build live — rewrite `SaveData`:**

```csharp
public static void SaveData<T>(List<T> items, string path)
{
    JsonSerializerOptions options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    string json = JsonSerializer.Serialize(items, options);
    File.WriteAllText(path, json);
    Console.WriteLine("Saved!");
}
```

Talking points while typing:

- `<T>` right after the method name declares the type parameter
- `T` is a placeholder. When someone calls the method, they pass in a real type, and T becomes that type everywhere it appears
- `List<T>` as the parameter type means "a list of whatever T is"
- `string path` replaces the hardcoded `"library.json"`. The caller tells the method where to save
- The body hasn't changed. `JsonSerializer.Serialize` already knew how to serialize anything, we just weren't giving it the chance

**Build live — rewrite `LoadData`:**

```csharp
public static List<T> LoadData<T>(string path)
{
    JsonSerializerOptions options = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    string json = File.ReadAllText(path);
    return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
}
```

Note the `<T>` on `List<T>` in the return type and inside `Deserialize<List<T>>`. The method promises "give me a path and a type, I'll give you back a list of that type."

**Update Main to call the generic versions:**

```csharp
SaveData(library.Books, "library.json");
List<Book> loaded = LoadData<Book>("library.json");
```

Run. Same output as Section A. The lesson so far: nothing changed from the user's perspective, but the methods now handle any type.

**Prove it's really generic — call with `List<string>`:**

```csharp
var names = new List<string> { "Mark", "Isaiah", "Kimberlie" };
SaveData(names, "names.json");
List<string> loadedNames = LoadData<string>("names.json");
foreach (var n in loadedNames)
{
    Console.WriteLine(n);
}
```

Run. Watch `names.json` appear in `bin/Debug/net10.0/`. Open it. Three names, serialized as a JSON array.

**Pedagogical hook:** "One method. Two completely different types. No copy-paste. That's the payoff."

**Discussion question:**
> "What happens if we try to Deserialize a List<Book> as a List<string>?"

Let someone guess. Then try it. The JsonSerializer attempts to read the JSON objects as strings and either crashes or gives weird results. Lesson: generics give flexibility, but T still has to match the shape of what's on disk.

---

## Section D — Extract to JsonFileHelper (~10 min, if time allows)

The generic methods sit on Program.cs. That's fine for a demo, but they don't really belong to Program. They belong to a utility class the same way `AskForString` belongs to `Validate`.

**Build live — create `JsonFileHelper.cs`:**

```csharp
using System.Text.Json;

namespace Module7_1
{
    public static class JsonFileHelper
    {
        private static readonly JsonSerializerOptions Options =
            new(JsonSerializerDefaults.Web) { WriteIndented = true };

        public static void Save<T>(T data, string path)
        {
            string json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(path, json);
        }

        public static T? Load<T>(string path)
        {
            if (!File.Exists(path)) return default;
            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return default;
            return JsonSerializer.Deserialize<T>(json, Options);
        }
    }
}
```

Talking points:

- Same pattern as `Validate.cs`: static class, utility methods, no instance state
- `JsonSerializerOptions` now lives in one place. Change it here and everywhere benefits
- `Save<T>` takes `T` instead of `List<T>`. More flexible. You can save a single Book, a List of Books, a Dictionary of anything
- `Load<T>` returns `T?`. The caller handles null (missing file, empty file)
- No try/catch. Error strategy belongs to the caller, same reasoning as the Validate class

**Update Main:**

```csharp
JsonFileHelper.Save(library.Books, "library.json");
List<Book> loaded = JsonFileHelper.Load<List<Book>>("library.json") ?? new List<Book>();
```

Run. Same output again. The code reads cleaner. Program.cs now reads as "wire the Library to a file", not "here's how JSON serialization works."

---

## Bridge to Module 8 / Thursday (~5 min at the end)

Open Program.cs and point at the `"library.json"` literal. Then ask:

> "What would need to change if we wanted to save to a SQL Server database instead?"

Let them trace through: Main would stop calling JsonFileHelper and start calling some SqlHelper. The Library class wouldn't change. The Book class wouldn't change. But Main has to know specifically that JSON is in play.

Say: "Thursday we fix that. With an interface, Main won't know whether it's JSON or SQL. It will just know there's something that can Save and Load. Swap one line and the whole program saves to a database instead. That's where DIP and OCP really land."

---

## Common student stumbles to watch for

| Stumble | What you'll see | Fix |
|---|---|---|
| Forgot `<T>` on the method name | Compiler error: `T` is not defined | Must declare `<T>` right after the method name |
| Called generic method without specifying T | `LoadData<Book>("library.json")` forgotten and compiler infers wrong | Always specify `<T>` on Load methods. On Save, the compiler can usually infer from the argument |
| Confused `List<T>` parameter with `T` parameter | Saved a `Book` thinking it was a list | `List<T>` vs `T` matters. Save<T>(T data) is different from Save<T>(List<T> data) |
| `Deserialize<List<Book>>` returns null | Silent null → NullReferenceException later | Use `?? new List<T>()` to guard |
| Tried `List<string>` and got weird output | Serializer handled it wrong because JSON file is actually Books | Different types need different files, or re-save before loading |

---

## What to carry into Thursday (Module 8 — interfaces)

Everything we built tonight. `JsonFileHelper<T>` is the generic plumbing. Thursday we add an interface layer on top (`IBookRepository`) so Main doesn't know JSON specifically. That's DIP in action.

---

## Post-class checklist

- [ ] Commit the completed Module7_1 folder
- [ ] Note any question worth remembering in `../notes.md`
- [ ] If generics landed shaky, that's expected. Thursday we repeat the "swap one thing for another" lesson at the class level with interfaces, which reinforces the generic pattern from a different angle.
