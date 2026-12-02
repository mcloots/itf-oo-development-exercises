namespace CSharpBasics;

public static class Program
{
    // Public static method: the program starts here.
    public static void Main()
    {
        string code = "CAM-001";
        decimal dailyRate = 5m;
        int days = 3;
        // TODO: calculate the price from the rate and duration.
        decimal price = dailyRate * 0m;

        Console.WriteLine($"{code}: {days} days, {price:F2} EUR");
    }
}
