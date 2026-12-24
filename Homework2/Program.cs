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
        float airResistance = 1.0f;
        var throwAngleRadians = float.DegreesToRadians(throwAngleDegrees);
        var currentVelocity = new Vector2(
            (float)Math.Cos(throwAngleRadians) * initialVelocity,
            (float)Math.Sin(throwAngleRadians) * initialVelocity);
        var currentPosition = initialPosition;
        var positions = new List<Vector2> { currentPosition };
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
            positions.Add(currentPosition);
        } while (currentPosition.Y > 0.0f);

        DrawIntoPlot(myPlot, positions, new Color(System.Drawing.Color.Red), "test");
        SavePlotAsImage(myPlot);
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
        string path = Path.GetFullPath("D:\\Projects\\Github\\PSM\\Homework2\\rsc\\sample_chart.png");
        plot.SavePng(path, 1920, 1080);
    }
}