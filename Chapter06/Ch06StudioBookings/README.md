# 3. Studio Bookings: Inheritance and Association

Follow the Chapter 6 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter06/Ch06StudioBookings
dotnet new console --name Ch06StudioBookings --output Ch06StudioBookings --framework net10.0 --use-program-main
dotnet sln Ch06StudioBookings.sln add Ch06StudioBookings/Ch06StudioBookings.csproj
dotnet add Ch06StudioBookings.Tests/Ch06StudioBookings.Tests.csproj reference Ch06StudioBookings/Ch06StudioBookings.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch06StudioBookings/` using namespace `Ch06StudioBookings`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch06StudioBookings
dotnet test Ch06StudioBookings.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Room.cs

```csharp
public class Room
public string Name { get; }
public decimal HourlyRate { get; }
public Room(string name, decimal hourlyRate)
public decimal GetCost(int hours)
```

### Studio.cs

```csharp
public class Studio : Room
public bool HasPiano { get; }
public Studio(string name, decimal hourlyRate, bool hasPiano)
public string GetEquipmentDescription()
```

### StudioBooking.cs

```csharp
public class StudioBooking
public Studio Studio { get; }
public int Hours { get; }
public StudioBooking(Studio studio, int hours)
public decimal GetTotalCost()
```
