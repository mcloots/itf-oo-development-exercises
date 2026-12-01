# 4. Equipment Availability: A New List Is Not New Objects

Follow the Chapter 5 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter05/Ch05QueryResults
dotnet new console --name Ch05QueryResults --output Ch05QueryResults --framework net10.0 --use-program-main
dotnet sln Ch05QueryResults.sln add Ch05QueryResults/Ch05QueryResults.csproj
dotnet add Ch05QueryResults.Tests/Ch05QueryResults.Tests.csproj reference Ch05QueryResults/Ch05QueryResults.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch05QueryResults/` using namespace `Ch05QueryResults`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch05QueryResults
dotnet test Ch05QueryResults.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Equipment.cs

```csharp
public class Equipment
public string Code { get; }
public string Name { get; set; }
public bool IsAvailable { get; set; }
public decimal DailyPrice
public Equipment(string code, string name, decimal dailyPrice, bool isAvailable)
```

### EquipmentInventory.cs

```csharp
public class EquipmentInventory
public int Count { get; }
public bool AddItem(Equipment? item)
public Equipment? FindByCode(string code)
public List<Equipment> GetAvailable(decimal maximumPrice)
public List<string> GetAvailableNames(decimal maximumPrice)
public List<string> GetCodes()
```
