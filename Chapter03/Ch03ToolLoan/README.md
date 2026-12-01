# 3. A Tool Loan with Allowed Actions

Follow the Chapter 3 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter03/Ch03ToolLoan
dotnet new console --name Ch03ToolLoan --output Ch03ToolLoan --framework net10.0 --use-program-main
dotnet sln Ch03ToolLoan.sln add Ch03ToolLoan/Ch03ToolLoan.csproj
dotnet add Ch03ToolLoan.Tests/Ch03ToolLoan.Tests.csproj reference Ch03ToolLoan/Ch03ToolLoan.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch03ToolLoan/` using namespace `Ch03ToolLoan`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch03ToolLoan
dotnet test Ch03ToolLoan.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### ToolLoan.cs

```csharp
public class ToolLoan
public ToolLoan(string toolCode)
public string GetToolCode()
public string GetBorrower()
public bool GetIsBorrowed()
public bool Borrow(string borrower)
public bool ReturnTool()
```
