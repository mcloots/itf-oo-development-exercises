namespace Ch01Lamp;

public static class Program
{
    public static void Main()
    {
        Lamp desk = new Lamp("Desk");
        Lamp floor = new Lamp("Floor");
        Console.WriteLine($"Label: {desk.GetLabel()}");
        Console.WriteLine($"Desk initially on: {desk.GetIsOn()}");
        Console.WriteLine($"Turn desk on: {desk.TurnOn()}");
        Console.WriteLine($"Turn desk on again: {desk.TurnOn()}");
        Console.WriteLine($"Desk on: {desk.GetIsOn()}");
        Console.WriteLine($"Floor on: {floor.GetIsOn()}");
        Console.WriteLine($"Turn desk off: {desk.TurnOff()}");
        Console.WriteLine($"Turn desk off again: {desk.TurnOff()}");
        Console.WriteLine($"Desk on: {desk.GetIsOn()}");
    }
}