namespace Ch01Lockers;

public static class Program
{
    public static void Main()
    {
        Locker first = new Locker("L12");
        Locker second = new Locker("L13");
        Console.WriteLine($"Locker: {first.GetNumber()}");
        Console.WriteLine($"Return before rental: {first.ReturnKey()}");
        Console.WriteLine($"Rent L12: {first.Rent()}");
        Console.WriteLine($"Rent L12 again: {first.Rent()}");
        Console.WriteLine($"L12 rented: {first.GetIsRented()}");
        Console.WriteLine($"L13 rented: {second.GetIsRented()}");
        Console.WriteLine($"Return key: {first.ReturnKey()}");
        Console.WriteLine($"L12 rented: {first.GetIsRented()}");
        Console.WriteLine($"L13 rented: {second.GetIsRented()}");
    }
}