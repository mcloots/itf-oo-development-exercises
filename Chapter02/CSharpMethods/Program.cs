namespace CSharpMethods;

public static class Program
{
    // Public static method: the program starts here.
    public static void Main()
    {
        ShowQuote(5m, 3);
        ShowQuote(2m, 3);
        ShowQuote(5m, 0);
    }

    // Public static method: checks whether a duration is valid.
    public static bool IsValidDays(int days)
    {
        // TODO: days must be strictly positive.
        return false;
    }

    // Public static method: returns a price without printing.
    public static decimal CalculatePrice(decimal dailyRate, int days)
    {
        // TODO: multiply the daily rate by the duration.
        return 0m;
    }

    // Public static method: displays a quote or a refusal.
    public static void ShowQuote(decimal dailyRate, int days)
    {
        if (!IsValidDays(days))
        {
            Console.WriteLine("Days must be positive.");
            return;
        }

        decimal price = CalculatePrice(dailyRate, days);
        Console.WriteLine($"Price: {price:F2} EUR");
    }
}
