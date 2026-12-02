namespace CampusLending;

public static class Program
{
    // Public static method: the program starts here.
    public static void Main()
    {
        Equipment camera = new Equipment("CAM-001");
        Equipment microphone = new Equipment("MIC-001");

        Console.WriteLine($"Camera: {camera.GetCode()}");
        Console.WriteLine($"Borrow camera: {camera.Borrow()}");
        Console.WriteLine($"Borrow again: {camera.Borrow()}");
        Console.WriteLine($"Camera borrowed: {camera.GetIsBorrowed()}");
        Console.WriteLine($"Microphone borrowed: {microphone.GetIsBorrowed()}");
        Console.WriteLine($"Return camera: {camera.Return()}");
        Console.WriteLine($"Return again: {camera.Return()}");
        Console.WriteLine($"Camera borrowed: {camera.GetIsBorrowed()}");
    }
}
