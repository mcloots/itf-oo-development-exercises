# 3. A Repair Desk: Follow Associations and Calculate Totals

Follow the Chapter 4 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter04/Ch04RepairDesk
dotnet new console --name Ch04RepairDesk --output Ch04RepairDesk --framework net10.0 --use-program-main
dotnet sln Ch04RepairDesk.sln add Ch04RepairDesk/Ch04RepairDesk.csproj
dotnet add Ch04RepairDesk.Tests/Ch04RepairDesk.Tests.csproj reference Ch04RepairDesk/Ch04RepairDesk.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch04RepairDesk/` using namespace `Ch04RepairDesk`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch04RepairDesk
dotnet test Ch04RepairDesk.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Customer.cs

```csharp
public class Customer
public string Id { get; }
public string Name { get; set; }
public Customer(string id, string name)
```

### RepairJob.cs

```csharp
public class RepairJob
public string Code { get; }
public Customer Customer { get; }
public bool IsCompleted { get; private set; }
public decimal QuotedCost
public RepairJob(string code, Customer customer, decimal quotedCost)
public void Complete()
public string GetDescription()
```

### RepairDesk.cs

```csharp
public class RepairDesk
public int Count { get; }
public bool AddJob(RepairJob? job)
public RepairJob? FindByCode(string code)
public bool RemoveByCode(string code)
public decimal GetOpenTotal()
public string GetReport()
```
