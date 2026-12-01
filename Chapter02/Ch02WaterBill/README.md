# 3. Water Use Estimate

Follow the Chapter 2 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter02/Ch02WaterBill
dotnet new console --name Ch02WaterBill --output Ch02WaterBill --framework net10.0 --use-program-main
dotnet sln Ch02WaterBill.sln add Ch02WaterBill/Ch02WaterBill.csproj
dotnet add Ch02WaterBill.Tests/Ch02WaterBill.Tests.csproj reference Ch02WaterBill/Ch02WaterBill.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch02WaterBill/` using namespace `Ch02WaterBill`.

Keep the generated `Program` class and `Main`. Add the calculation methods as `public static` methods beside `Main`. Keep `Chapter02/Directory.Build.props`; it lets the tests access `Program` without making the class public. Validate console input as required by the assignment; the calculation tests use valid input.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch02WaterBill
dotnet test Ch02WaterBill.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Translate these method descriptions into C# declarations:

### Program.cs

- `CalculateUsageCost`: takes `decimal consumption` and returns a decimal.
