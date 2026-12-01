# 2. Rental Equipment: Two Children

Follow the Chapter 6 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter06/Ch06Equipment
dotnet new console --name Ch06Equipment --output Ch06Equipment --framework net10.0 --use-program-main
dotnet sln Ch06Equipment.sln add Ch06Equipment/Ch06Equipment.csproj
dotnet add Ch06Equipment.Tests/Ch06Equipment.Tests.csproj reference Ch06Equipment/Ch06Equipment.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch06Equipment/` using namespace `Ch06Equipment`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch06Equipment
dotnet test Ch06Equipment.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Equipment.cs

```csharp
public class Equipment
public string Code { get; }
public decimal DailyRate { get; protected set; }
public Equipment(string code)
public decimal GetRentalCost(int days)
public virtual string GetDescription()
```

### Camera.cs

```csharp
public class Camera : Equipment
public int Megapixels { get; }
public Camera(string code, int megapixels) : base(code)
public bool CanPrintPoster()
public override string GetDescription()
```

### Projector.cs

```csharp
public class Projector : Equipment
public int Lumens { get; }
public Projector(string code, int lumens) : base(code)
public bool IsSuitableForHall()
public override string GetDescription()
```
