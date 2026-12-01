# 2. Seat Booking: Protect Capacity

Follow the Chapter 7 assignment in the course.

## Setup

Run once from the **repository root**:

```bash
cd Chapter07/Ch07Booking
dotnet new console --name Ch07Booking --output Ch07Booking --framework net10.0 --use-program-main
dotnet sln Ch07Booking.sln add Ch07Booking/Ch07Booking.csproj
dotnet add Ch07Booking.Tests/Ch07Booking.Tests.csproj reference Ch07Booking/Ch07Booking.csproj
```

Open this exercise folder in VS Code. Write your solution in `Ch07Booking/` using namespace `Ch07Booking`.

Use one file per class. Make the tested classes and methods `public`, and keep test files in the supplied test project.

## Run and Test

From this exercise folder:

```bash
dotnet run --project Ch07Booking
dotnet test Ch07Booking.sln
```

Keep the supplied tests unchanged. Tests cannot compile until the required members exist. Also check the console output and any UML or explanations required by the assignment.

## Required Members

Use these names and signatures. Follow the course assignment for behavior and validation.

### SeatBooking.cs

```csharp
public class SeatBooking
public int Capacity { get; }
public int Reserved { get; private set; }
public SeatBooking(int capacity)
public void Reserve(int seats)
```

### BookingOperationException.cs

```csharp
public class BookingOperationException : Exception
public BookingOperationException(string message) : base(message)
```
