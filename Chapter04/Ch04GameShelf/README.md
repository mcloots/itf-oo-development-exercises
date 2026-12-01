# 2. A Board Game Shelf: Add, Find, and Remove

Follow the Chapter 4 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter04/Ch04GameShelf
dotnet new console --name Ch04GameShelf --output Ch04GameShelf --framework net10.0 --use-program-main
dotnet sln Ch04GameShelf.sln add Ch04GameShelf/Ch04GameShelf.csproj
dotnet add Ch04GameShelf.Tests/Ch04GameShelf.Tests.csproj reference Ch04GameShelf/Ch04GameShelf.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch04GameShelf/` using namespace `Ch04GameShelf`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch04GameShelf
dotnet test Ch04GameShelf.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Game.cs

```csharp
public class Game
public string Code { get; }
public string Title { get; set; }
public int RecommendedPlayers
public Game(string code, string title, int recommendedPlayers)
public string GetDescription()
```

### GameShelf.cs

```csharp
public class GameShelf
public string Name { get; }
public int Count { get; }
public GameShelf(string name)
public bool AddGame(Game? game)
public Game? FindByCode(string code)
public bool RemoveByCode(string code)
public string GetReport()
```
