# 1. Library Recommendations: Filter, Sort, and Project

Follow the Chapter 5 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter05/Ch05LibraryQueries
dotnet new console --name Ch05LibraryQueries --output Ch05LibraryQueries --framework net10.0 --use-program-main
dotnet sln Ch05LibraryQueries.sln add Ch05LibraryQueries/Ch05LibraryQueries.csproj
dotnet add Ch05LibraryQueries.Tests/Ch05LibraryQueries.Tests.csproj reference Ch05LibraryQueries/Ch05LibraryQueries.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch05LibraryQueries/` using namespace `Ch05LibraryQueries`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch05LibraryQueries
dotnet test Ch05LibraryQueries.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### Book.cs

```csharp
public class Book
public string Code { get; }
public string Title { get; set; }
public bool IsAvailable { get; set; }
public Book(string code, string title, bool isAvailable)
```

### LibraryCatalog.cs

```csharp
public class LibraryCatalog
public int Count { get; }
public bool AddBook(Book? book)
public Book? FindByCode(string code)
public List<Book> GetAvailableBooks()
public List<string> GetAvailableTitles()
public List<string> GetCodes()
```
