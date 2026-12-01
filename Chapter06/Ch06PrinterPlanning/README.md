# 4. Printer Planning: Keep Your Functional Programming Skills

Follow the Chapter 6 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter06/Ch06PrinterPlanning
dotnet new console --name Ch06PrinterPlanning --output Ch06PrinterPlanning --framework net10.0 --use-program-main
dotnet sln Ch06PrinterPlanning.sln add Ch06PrinterPlanning/Ch06PrinterPlanning.csproj
dotnet add Ch06PrinterPlanning.Tests/Ch06PrinterPlanning.Tests.csproj reference Ch06PrinterPlanning/Ch06PrinterPlanning.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch06PrinterPlanning/` using namespace `Ch06PrinterPlanning`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch06PrinterPlanning
dotnet test Ch06PrinterPlanning.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Printer.cs

```csharp
public class Printer
public string Code { get; }
public decimal CostPerPage { get; }
public Printer(string code, decimal costPerPage)
public decimal GetPrintCost(int pages)
```

### PhotoPrinter.cs

```csharp
public class PhotoPrinter : Printer
public int MaxWidth { get; }
public PhotoPrinter(string code, decimal costPerPage, int maxWidth)
public bool CanPrintWidth(int width)
```

### PrintShop.cs

```csharp
public class PrintShop
public int Count { get; }
public bool AddPrinter(PhotoPrinter? printer)
public List<string> GetSuitableCodes(int width)
```
