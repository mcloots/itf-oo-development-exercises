# 4. A Score Counter and an Unexpected Shared Change

Follow the Chapter 3 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter03/Ch03ScoreCounter
dotnet new console --name Ch03ScoreCounter --output Ch03ScoreCounter --framework net10.0 --use-program-main
dotnet sln Ch03ScoreCounter.sln add Ch03ScoreCounter/Ch03ScoreCounter.csproj
dotnet add Ch03ScoreCounter.Tests/Ch03ScoreCounter.Tests.csproj reference Ch03ScoreCounter/Ch03ScoreCounter.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch03ScoreCounter/` using namespace `Ch03ScoreCounter`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch03ScoreCounter
dotnet test Ch03ScoreCounter.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### ScoreCounter.cs

```csharp
public class ScoreCounter
public ScoreCounter(string teamName)
public string GetTeamName()
public int GetScore()
public void SetScore(int value)
public void AddPoints(int points)
public void Reset()
```
