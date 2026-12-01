# 4. Diagnose a Wrong Progress Report

Follow the Chapter 2 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter02/Ch02ProgressReport
dotnet new console --name Ch02ProgressReport --output Ch02ProgressReport --framework net10.0 --use-program-main
dotnet sln Ch02ProgressReport.sln add Ch02ProgressReport/Ch02ProgressReport.csproj
dotnet add Ch02ProgressReport.Tests/Ch02ProgressReport.Tests.csproj reference Ch02ProgressReport/Ch02ProgressReport.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch02ProgressReport/` using namespace `Ch02ProgressReport`.

Keep the generated `Program` class and `Main`. Add the calculation methods as `public static` methods beside `Main`. Keep `Chapter02/Directory.Build.props`; it lets the tests access `Program` without making the class public. Validate console input as required by the assignment; the calculation tests use valid input.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch02ProgressReport
dotnet test Ch02ProgressReport.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Translate these method descriptions into C# declarations:

### Program.cs

- `CalculateCompletionPercentage`: takes `int completed` and `int planned` and returns a decimal.
