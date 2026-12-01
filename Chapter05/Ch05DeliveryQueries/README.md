# 2. Delivery Planning: Count, Any, and the Next Match

Follow the Chapter 5 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter05/Ch05DeliveryQueries
dotnet new console --name Ch05DeliveryQueries --output Ch05DeliveryQueries --framework net10.0 --use-program-main
dotnet sln Ch05DeliveryQueries.sln add Ch05DeliveryQueries/Ch05DeliveryQueries.csproj
dotnet add Ch05DeliveryQueries.Tests/Ch05DeliveryQueries.Tests.csproj reference Ch05DeliveryQueries/Ch05DeliveryQueries.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch05DeliveryQueries/` using namespace `Ch05DeliveryQueries`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch05DeliveryQueries
dotnet test Ch05DeliveryQueries.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Delivery.cs

```csharp
public class Delivery
public string Code { get; }
public string Destination { get; set; }
public bool IsDispatched { get; set; }
public decimal DistanceKm
public Delivery(string code, string destination, decimal distanceKm, bool isDispatched)
```

### DeliveryPlanner.cs

```csharp
public class DeliveryPlanner
public int Count { get; }
public bool AddDelivery(Delivery? delivery)
public Delivery? FindByCode(string code)
public int CountPendingWithin(decimal maximumKm)
public bool HasPendingBeyond(decimal minimumKm)
public Delivery? GetNextPending()
public List<string> GetPendingDestinationsWithin(decimal maximumKm)
```
