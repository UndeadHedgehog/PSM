using System.Numerics;
using ScottPlot;

namespace Homework2;

/// <summary>
/// https://scottplot.net/
/// </summary>
public class Program
{
    private const float GRAVITY_FORCE = 9.81f;

    public static void Main(string[] args)
    {
        float throwableMass = 10.0f;
        float throwAngleDegrees = 30.0f;
        float initialVelocity = 20.0f;

        var myPlot = new Plot();
        var initialPosition = new Vector2(0.0f, 0.0f);

        float deltaTime = 0.01f;
        float airResistance = 0.2f;
        var throwAngleRadians = float.DegreesToRadians(throwAngleDegrees);
        var currentVelocity = new Vector2(
            (float)Math.Cos(throwAngleRadians) * initialVelocity,
            (float)Math.Sin(throwAngleRadians) * initialVelocity);

        var eulerPoints =
            EulerHorizontalProjection(initialPosition, currentVelocity, deltaTime, airResistance, throwableMass);
        var midPoints =
            MidPointHorizontalProjection(initialPosition, currentVelocity, deltaTime, airResistance, throwableMass);
        DrawIntoPlot(myPlot, eulerPoints, new Color(System.Drawing.Color.Red), "Euler");
        DrawIntoPlot(myPlot, midPoints, new Color(System.Drawing.Color.Blue), "Mid Point");
        SavePlotAsImage(myPlot);
    }

    private static List<Vector2> EulerHorizontalProjection(Vector2 initialPosition, Vector2 currentVelocity,
        float deltaTime, float airResistance, float throwableMass)
    {
        var currentPosition = initialPosition;
        var points = new List<Vector2> { currentPosition };
        do
        {
            currentPosition.X += currentVelocity.X * deltaTime;
            currentPosition.Y += currentVelocity.Y * deltaTime;
            var derivativeOfVelocityX = -(airResistance / throwableMass) *
                                        Math.Sqrt(Math.Pow(currentVelocity.X, 2) + Math.Pow(currentVelocity.Y, 2)) *
                                        currentVelocity.X;

            var derivativeOfVelocityY = -GRAVITY_FORCE - (airResistance / throwableMass) *
                Math.Sqrt(Math.Pow(currentVelocity.X, 2) + Math.Pow(currentVelocity.Y, 2)) *
                currentVelocity.Y;

            currentVelocity.X += (float)derivativeOfVelocityX * deltaTime;
            currentVelocity.Y += (float)derivativeOfVelocityY * deltaTime;

            points.Add(currentPosition);
        } while (currentPosition.Y > 0.0f);

        return points;
    }
    
    private static List<Vector2> MidPointHorizontalProjection(Vector2 initialPosition, Vector2 currentVelocity,
        float deltaTime, float airResistance, float throwableMass)
    {
        var currentPosition = initialPosition;
        var points = new List<Vector2> { currentPosition };

        do
        {
            var derivativeOfVelocityX = -(airResistance / throwableMass) *
                                        Math.Sqrt(Math.Pow(currentVelocity.X, 2) + Math.Pow(currentVelocity.Y, 2)) *
                                        currentVelocity.X;
            var derivativeOfVelocityY = -GRAVITY_FORCE - (airResistance / throwableMass) *
                Math.Sqrt(Math.Pow(currentVelocity.X, 2) + Math.Pow(currentVelocity.Y, 2)) *
                currentVelocity.Y;

            var midVelocity = currentVelocity;
            midVelocity.X += (float)derivativeOfVelocityX * deltaTime / 2.0f;
            midVelocity.Y += (float)derivativeOfVelocityY * deltaTime / 2.0f;

            var midDerivativeOfVelocityX = -(airResistance / throwableMass) *
                                           Math.Sqrt(Math.Pow(midVelocity.X, 2) + Math.Pow(midVelocity.Y, 2)) *
                                           midVelocity.X;
            var midDerivativeOfVelocityY = -GRAVITY_FORCE - (airResistance / throwableMass) *
                Math.Sqrt(Math.Pow(midVelocity.X, 2) + Math.Pow(midVelocity.Y, 2)) *
                midVelocity.Y;

            currentPosition.X += midVelocity.X * deltaTime;
            currentPosition.Y += midVelocity.Y * deltaTime;
            currentVelocity.X += (float)midDerivativeOfVelocityX * deltaTime;
            currentVelocity.Y += (float)midDerivativeOfVelocityY * deltaTime;

            points.Add(currentPosition);
        } while (currentPosition.Y > 0.0f);

        return points;
    }

    private static void DrawIntoPlot(Plot plot, List<Vector2> positions, Color color, string name)
    {
        var xs = positions.Select(p => p.X).ToArray();
        var ys = positions.Select(p => p.Y).ToArray();

        var scatter = plot.Add.Scatter(xs, ys);
        scatter.Color = color;
        scatter.LineWidth = 2;
        scatter.MarkerSize = 0;
        scatter.LegendText = name;
    }

    private static void SavePlotAsImage(Plot plot)
    {
        plot.XLabel("X");
        plot.YLabel("Y");
        plot.ShowLegend();
        plot.Axes.AutoScale();
        string path = Path.GetFullPath("D:\\Projects\\Github\\PSM\\Homework2\\rsc\\sample_chartk2.png");
        plot.SavePng(path, 1920, 1080);
    }
}