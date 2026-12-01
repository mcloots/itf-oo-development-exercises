# 2. Museum Admission

Follow the Chapter 2 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter02/Ch02MuseumAdmission
dotnet new console --name Ch02MuseumAdmission --output Ch02MuseumAdmission --framework net10.0 --use-program-main
dotnet sln Ch02MuseumAdmission.sln add Ch02MuseumAdmission/Ch02MuseumAdmission.csproj
dotnet add Ch02MuseumAdmission.Tests/Ch02MuseumAdmission.Tests.csproj reference Ch02MuseumAdmission/Ch02MuseumAdmission.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch02MuseumAdmission/` using namespace `Ch02MuseumAdmission`.

Keep the generated `Program` class and `Main`. Add the calculation methods as `public static` methods beside `Main`. Keep `Chapter02/Directory.Build.props`; it lets the tests access `Program` without making the class public. Validate console input as required by the assignment; the calculation tests use valid input.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch02MuseumAdmission
dotnet test Ch02MuseumAdmission.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Translate these method descriptions into C# declarations:

### Program.cs

- `GetAdmissionPrice`: takes `int age` and returns a decimal.
- `CalculateVisitPrice`: takes `int age` and `bool guidedTour` and returns a decimal.
