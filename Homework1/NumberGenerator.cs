using System.Text;

namespace Homework1;

/// <summary>
/// Source of additional knowledge, for some reason it is not https,
/// http://www.algorytm.org/liczby-pseudolosowe/generator-lcg-liniowy-generator-kongruentny.html
/// </summary>
public class NumberGenerator
{
    private readonly int _beginRange = 1;
    private readonly int _endRange = 49;
    private readonly int _a = 421;
    private readonly int _b = 1;
    private readonly int _m = (int)Math.Pow(2, 16);
    private int _seedLinear = DateTime.Now.Second + 1;
    private int _seedAffine = DateTime.Now.Second + 1;

    public NumberGenerator()
    {
    }

    public NumberGenerator(int a, int b, int m, int beginRange, int endRange)
    {
        _beginRange = beginRange;
        _endRange = endRange;
        _a = a;
        _b = b;
        _m = m;
        if (_b >= _m || _a >= _m)
        {
            throw new Exception("b and a param should be smaller than m value!");
        }
    }

    public void GenerateMultipleAndPrint(int amount)
    {
        if (amount <= 0) return;
        GenerateMultipleLinearAndPrint(amount);
        Console.WriteLine();
        GenerateMultipleAffineAndPrint(amount);
    }

    private void GenerateMultipleLinearAndPrint(int amount)
    {
        Console.WriteLine("Linear number generation");

        var answerBuilder = new StringBuilder();
        answerBuilder.Append("Generated values: ");
        for (int i = 0; i < amount; i++)
        {
            answerBuilder.Append(GenerateLinear());
            answerBuilder.Append(", ");
        }

        Console.WriteLine(answerBuilder.ToString());
    }

    private void GenerateMultipleAffineAndPrint(int amount)
    {
        Console.WriteLine("Affine number generation");

        var answerBuilder = new StringBuilder();
        answerBuilder.Append("Generated values: ");
        for (int i = 0; i < amount; i++)
        {
            answerBuilder.Append(GenerateAffine());
            answerBuilder.Append(", ");
        }

        Console.WriteLine(answerBuilder.ToString());
    }

    public int GenerateLinear()
    {
        _seedLinear = _a * _seedLinear % _m;
        return ValueToRange(_seedLinear);
    }

    public int GenerateAffine()
    {
        _seedAffine = (_a * _seedAffine + _b) % _m;
        return ValueToRange(_seedAffine);
    }

    private int ValueToRange(int value)
    {
        return value % (_endRange - _beginRange + 1) + _beginRange;
    }
}