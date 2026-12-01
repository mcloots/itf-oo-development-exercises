# 1. Parcel Prices: One Shared Calculation

Follow the Chapter 6 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter06/Ch06Parcels
dotnet new console --name Ch06Parcels --output Ch06Parcels --framework net10.0 --use-program-main
dotnet sln Ch06Parcels.sln add Ch06Parcels/Ch06Parcels.csproj
dotnet add Ch06Parcels.Tests/Ch06Parcels.Tests.csproj reference Ch06Parcels/Ch06Parcels.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch06Parcels/` using namespace `Ch06Parcels`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch06Parcels
dotnet test Ch06Parcels.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Parcel.cs

```csharp
public class Parcel
public string Code { get; }
public decimal Weight { get; }
public decimal RatePerKg
public Parcel(string code, decimal weight)
public decimal GetShippingCost()
```

### ExpressParcel.cs

```csharp
public class ExpressParcel : Parcel
public string TrackingCode { get; }
public ExpressParcel(string code, decimal weight, string trackingCode)
public string GetTrackingDescription()
```
