# Fall 2026 — In-Class Code & Materials

Live-coded samples, lesson decks, and diagrams from Intro to Programming in C# (Section 722, Fall 2026).

## Modules

| Folder | Module | Project |
|---|---|---|
| `module-01-arithmetic/` | Intro to Programming & Basic Syntax | Arithmetic Operations |
| `module-02-flow-control/` | Flow Control & Decision Making | Three Questions |
| `module-03-collections/` | Collections | Data Tracker |
| `module-04-oop/` | Object-Oriented Design | Data Tracker + OOP |
| `module-05-defensive/` | Defensive Programming | Data Tracker + validation |
| `module-06-persistence/` | Data Persistence | Data Tracker + JSON |
| `module-07-generics/` | Generics & Repository Pattern | Book Repository |
| `module-08-interfaces/` | Interfaces & Dependency Injection | Interface Injection + Wordle |

## Layout

Each module folder contains the code we wrote together in class, plus any supporting materials:

```
module-NN-name/
├── notes.md          # Teaching notes
├── code/             # C# projects we built live
└── screenshots/      # Captures from class sessions
```

Inside each `code/` folder, projects are standalone .NET 10 apps. From the folder with the `.csproj`:

```
dotnet build
dotnet run
```

## Highlights

- **Module 7_2 / Module 8_1** — the interface injection arc: `IBookRepository` + `JsonBookRepository` + `FakeSqlBookRepository`, wired through a composition root.
- **Module 8_2 (Wordle)** — final class demo. Shows interface injection with a real NuGet package swap (`WeCantSpell.Hunspell`) — same `IWordRepository` contract, different implementation, one line changes in `Program.cs`.
