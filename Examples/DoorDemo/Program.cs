namespace DoorDemo;

public static class Program
{
    public static void Main()
    {
        Door lab = new Door("Lab");
        Door office = new Door("Office");

        Console.WriteLine($"Name: {lab.GetName()}");
        Console.WriteLine($"Initially open: {lab.GetIsOpen()}");
        Console.WriteLine($"Open lab: {lab.Open()}");
        Console.WriteLine($"Open lab again: {lab.Open()}");
        Console.WriteLine($"Lab open: {lab.GetIsOpen()}");
        Console.WriteLine($"Office open: {office.GetIsOpen()}");
    }
}