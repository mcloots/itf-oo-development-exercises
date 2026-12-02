namespace CSharpGettingStarted;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";
        Console.WriteLine($"Hello, {name}!");
    }
}
