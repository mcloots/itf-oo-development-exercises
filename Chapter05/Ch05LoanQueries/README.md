# 3. Tool Loans: Query Through an Association

Follow the Chapter 5 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter05/Ch05LoanQueries
dotnet new console --name Ch05LoanQueries --output Ch05LoanQueries --framework net10.0 --use-program-main
dotnet sln Ch05LoanQueries.sln add Ch05LoanQueries/Ch05LoanQueries.csproj
dotnet add Ch05LoanQueries.Tests/Ch05LoanQueries.Tests.csproj reference Ch05LoanQueries/Ch05LoanQueries.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch05LoanQueries/` using namespace `Ch05LoanQueries`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch05LoanQueries
dotnet test Ch05LoanQueries.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Member.cs

```csharp
public class Member
public string Id { get; }
public string Name { get; set; }
public Member(string id, string name)
```

### ToolLoan.cs

```csharp
public class ToolLoan
public string Code { get; }
public Member Member { get; }
public string ToolName { get; set; }
public int DaysUntilDue { get; set; }
public bool IsReturned { get; set; }
public ToolLoan(string code, Member member, string toolName, int daysUntilDue, bool isReturned)
```

### LoanDesk.cs

```csharp
public class LoanDesk
public int Count { get; }
public bool AddLoan(ToolLoan? loan)
public ToolLoan? FindByCode(string code)
public List<string> GetOverdueReport()
public int CountOverdue()
public bool HasOverdueForMember(string memberId)
public ToolLoan? FindMostOverdueForMember(string memberId)
```
