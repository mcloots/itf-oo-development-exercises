# 1. Parcel Delivery Quote

Follow the Chapter 2 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter02/Ch02ParcelDelivery
dotnet new console --name Ch02ParcelDelivery --output Ch02ParcelDelivery --framework net10.0 --use-program-main
dotnet sln Ch02ParcelDelivery.sln add Ch02ParcelDelivery/Ch02ParcelDelivery.csproj
dotnet add Ch02ParcelDelivery.Tests/Ch02ParcelDelivery.Tests.csproj reference Ch02ParcelDelivery/Ch02ParcelDelivery.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch02ParcelDelivery/` using namespace `Ch02ParcelDelivery`.

Keep the generated `Program` class and `Main`. Add the calculation methods as `public static` methods beside `Main`. Keep `Chapter02/Directory.Build.props`; it lets the tests access `Program` without making the class public. Validate console input as required by the assignment; the calculation tests use valid input.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch02ParcelDelivery
dotnet test Ch02ParcelDelivery.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Translate these method descriptions into C# declarations:

### Program.cs

- `IsValidWeight`: takes `decimal weight` and returns a boolean.
- `CalculateDeliveryPrice`: takes `decimal weight` and `bool express` and returns a decimal.
