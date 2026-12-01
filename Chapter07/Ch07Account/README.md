# 1. Bank Account: Refuse a Withdrawal

Follow the Chapter 7 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter07/Ch07Account
dotnet new console --name Ch07Account --output Ch07Account --framework net10.0 --use-program-main
dotnet sln Ch07Account.sln add Ch07Account/Ch07Account.csproj
dotnet add Ch07Account.Tests/Ch07Account.Tests.csproj reference Ch07Account/Ch07Account.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch07Account/` using namespace `Ch07Account`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch07Account
dotnet test Ch07Account.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### BankAccount.cs

```csharp
public class BankAccount
public decimal Balance { get; private set; }
public BankAccount(decimal openingBalance)
public void Withdraw(decimal amount)
```
