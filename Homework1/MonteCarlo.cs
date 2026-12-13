namespace Homework1;

public class MonteCarlo
{
    private readonly int _numberOfPoints = 100;

    public MonteCarlo()
    {
    }

    public MonteCarlo(int numberOfPoints)
    {
        _numberOfPoints = numberOfPoints;
    }

    public float CalculateFunctionSurface()
    {
        int hitUnderCount = 0;
        float totalSurf = 1.0f * 1.0f; // Xwidth * Yheight of function, this is for sigmoidal function in range X = <0.0, 1.0)

        var random = new Random();
        for (int i = 0; i < _numberOfPoints; i++)
        {
            float pointX = (float)random.NextDouble();
            float pointY = (float)random.NextDouble();
            var sigmoidValue = GetSigmoidValue(pointX);
            if (pointY <= sigmoidValue) hitUnderCount++;
        }

        if (hitUnderCount == 0) return 0.0f;
        return totalSurf * hitUnderCount / _numberOfPoints;
    }

    // I choose sigmoidal function because:
    // I know max and min value, which are necessary to calculate whole rectangle surface
    // And I had it on NAI lectures, so why not use it.
    private float GetSigmoidValue(float x)
    {
        return 1.0f / (1.0f + MathF.Pow(MathF.E, -x));
    }
}