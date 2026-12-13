using System.Text;

namespace Homework1;

/// <summary>
/// Źródło doedukowania, z jakiegoś powodu nie https,
/// http://www.algorytm.org/liczby-pseudolosowe/generator-lcg-liniowy-generator-kongruentny.html
///
/// A no i założyłem, że zakres zawiera wartości brzegowe.
/// </summary>
public static class NumberGenerator
{
    private const int BEGIN_RANGE = 1;
    private const int END_RANGE = 49;
    private const int NUMBERS_TO_GENERATE = 7;

    public static void Generate()
    {
        const int a = 421;
        const int b = 1;
        int m = (int) Math.Pow(2, 16);
        int seed = DateTime.Now.Second + 1;
        
        if (NUMBERS_TO_GENERATE <= 0 || b >= m || a >= m) return;
        GenerateLinear(a, m, seed);
        Console.WriteLine();
        GenerateAffine(a, b, m, seed);
    }

    private static void GenerateLinear(int a, int m, int seed)
    {
        Console.WriteLine("Linear number generation");

        var generatedNumbers = new int[NUMBERS_TO_GENERATE + 1];
        generatedNumbers[0] = seed;
        for (int i = 0; i < NUMBERS_TO_GENERATE; i++)
        {
            generatedNumbers[i + 1] = a * generatedNumbers[i] % m;
        }

        var slice = new ReadOnlySpan<int>(generatedNumbers, 1, NUMBERS_TO_GENERATE);
        var answerBuilder = new StringBuilder();
        answerBuilder.Append("Generated values: ");
        foreach (var val in slice)
        {
            answerBuilder.Append(ValueToRange(val));
            answerBuilder.Append(", ");
        }

        Console.WriteLine(answerBuilder.ToString());
    }

    private static void GenerateAffine(int a, int b, int m, int seed)
    {
        Console.WriteLine("Affine number generation");

        var generatedNumbers = new int[NUMBERS_TO_GENERATE + 1];
        generatedNumbers[0] = seed;
        for (int i = 0; i < NUMBERS_TO_GENERATE; i++)
        {
            generatedNumbers[i + 1] = (a * generatedNumbers[i] + b) % m;
        }

        var slice = new ReadOnlySpan<int>(generatedNumbers, 1, NUMBERS_TO_GENERATE);
        var answerBuilder = new StringBuilder();
        answerBuilder.Append("Generated values: ");
        foreach (var val in slice)
        {
            answerBuilder.Append(ValueToRange(val));
            answerBuilder.Append(", ");
        }

        Console.WriteLine(answerBuilder.ToString());
    }

    private static int ValueToRange(int value)
    {
        return value % (END_RANGE - BEGIN_RANGE + 1) + BEGIN_RANGE;
    }
}