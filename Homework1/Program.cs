namespace Homework1;

static class Program
{
    public static void Main(string[] args)
    {
        // Task 1
        Console.Write("Task 1:\n");
        var numberGen = new NumberGenerator(421, 1, (int)Math.Pow(2, 16), 1, 49);
        numberGen.GenerateMultipleAndPrint(7);
        
        // Task 2
        Console.Write("====================\nTask 2:\n");
        var monteCarlo = new MonteCarlo(100_000);
        var surface = monteCarlo.CalculateFunctionSurface();
        Console.WriteLine("Surface under sigmoid function is: " + surface);
    }
}