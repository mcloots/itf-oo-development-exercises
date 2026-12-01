# 2. A Lunch Order That Owns Its Total

Follow the Chapter 3 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter03/Ch03LunchOrder
dotnet new console --name Ch03LunchOrder --output Ch03LunchOrder --framework net10.0 --use-program-main
dotnet sln Ch03LunchOrder.sln add Ch03LunchOrder/Ch03LunchOrder.csproj
dotnet add Ch03LunchOrder.Tests/Ch03LunchOrder.Tests.csproj reference Ch03LunchOrder/Ch03LunchOrder.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch03LunchOrder/` using namespace `Ch03LunchOrder`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch03LunchOrder
dotnet test Ch03LunchOrder.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### LunchOrder.cs

```csharp
public class LunchOrder
public LunchOrder(string sandwichName, decimal unitPrice, int quantity)
public string GetSandwichName()
public decimal GetUnitPrice()
public int GetQuantity()
public void SetQuantity(int value)
public decimal CalculateTotal()
public string GetDescription()
```
