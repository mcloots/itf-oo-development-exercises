# 1. Room Temperatures: Properties and a Fixed Array

Follow the Chapter 4 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter04/Ch04RoomTemperatures
dotnet new console --name Ch04RoomTemperatures --output Ch04RoomTemperatures --framework net10.0 --use-program-main
dotnet sln Ch04RoomTemperatures.sln add Ch04RoomTemperatures/Ch04RoomTemperatures.csproj
dotnet add Ch04RoomTemperatures.Tests/Ch04RoomTemperatures.Tests.csproj reference Ch04RoomTemperatures/Ch04RoomTemperatures.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch04RoomTemperatures/` using namespace `Ch04RoomTemperatures`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch04RoomTemperatures
dotnet test Ch04RoomTemperatures.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### RoomThermostat.cs

```csharp
public class RoomThermostat
public string RoomCode { get; }
public string Label { get; set; }
public decimal TargetTemperature
public RoomThermostat(string roomCode, string label, decimal targetTemperature)
public string GetDescription()
```
