# 4. Workshop Registration: Protect a Collection's Rules

Follow the Chapter 4 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter04/Ch04WorkshopRegistration
dotnet new console --name Ch04WorkshopRegistration --output Ch04WorkshopRegistration --framework net10.0 --use-program-main
dotnet sln Ch04WorkshopRegistration.sln add Ch04WorkshopRegistration/Ch04WorkshopRegistration.csproj
dotnet add Ch04WorkshopRegistration.Tests/Ch04WorkshopRegistration.Tests.csproj reference Ch04WorkshopRegistration/Ch04WorkshopRegistration.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch04WorkshopRegistration/` using namespace `Ch04WorkshopRegistration`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch04WorkshopRegistration
dotnet test Ch04WorkshopRegistration.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Participant.cs

```csharp
public class Participant
public string Id { get; }
public string Name { get; set; }
public Participant(string id, string name)
public string GetDescription()
```

### Workshop.cs

```csharp
public class Workshop
public string Code { get; }
public string Title { get; set; }
public int ParticipantCount { get; }
public int Capacity
public Workshop(string code, string title, int capacity)
public bool Register(Participant? participant)
public Participant? FindParticipant(string id)
public bool Cancel(string id)
public string GetReport()
```
