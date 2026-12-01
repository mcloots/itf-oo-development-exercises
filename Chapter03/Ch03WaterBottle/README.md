# 1. A Refillable Water Bottle

Follow the Chapter 3 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter03/Ch03WaterBottle
dotnet new console --name Ch03WaterBottle --output Ch03WaterBottle --framework net10.0 --use-program-main
dotnet sln Ch03WaterBottle.sln add Ch03WaterBottle/Ch03WaterBottle.csproj
dotnet add Ch03WaterBottle.Tests/Ch03WaterBottle.Tests.csproj reference Ch03WaterBottle/Ch03WaterBottle.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch03WaterBottle/` using namespace `Ch03WaterBottle`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch03WaterBottle
dotnet test Ch03WaterBottle.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### WaterBottle.cs

```csharp
public class WaterBottle
public WaterBottle(string label, int capacity)
public string GetLabel()
public void SetLabel(string value)
public int GetCapacity()
public int GetContents()
public bool Fill(int amount)
public bool Drink(int amount)
```
