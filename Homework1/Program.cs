namespace Homework1;

static class Program
{
    public static void Main(string[] args)
    {
        // Task 1
        var numberGen = new NumberGenerator(421, 1, (int)Math.Pow(2, 16), 1, 49);
        numberGen.GenerateMultipleAndPrint(7);
    }
}