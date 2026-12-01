# 3. Stock Item: Keep the Last Valid Quantity

Follow the Chapter 7 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter07/Ch07Stock
dotnet new console --name Ch07Stock --output Ch07Stock --framework net10.0 --use-program-main
dotnet sln Ch07Stock.sln add Ch07Stock/Ch07Stock.csproj
dotnet add Ch07Stock.Tests/Ch07Stock.Tests.csproj reference Ch07Stock/Ch07Stock.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch07Stock/` using namespace `Ch07Stock`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch07Stock
dotnet test Ch07Stock.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### StockItem.cs

```csharp
public class StockItem
public string Code { get; }
public int Quantity { get; private set; }
public StockItem(string code, int quantity)
public void Take(int amount)
```

### StockOperationException.cs

```csharp
public class StockOperationException : Exception
public StockOperationException(string message) : base(message)
```
