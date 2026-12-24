using System.Numerics;
using ScottPlot;

namespace Homework2;

/// <summary>
/// https://scottplot.net/
/// </summary>
public class Program
{
    private struct FlightData
    {
        public float FlightTime;
        public float Range;
        public float MaxHeight;
    }

    private const float GRAVITY_FORCE = 9.81f;

    public static void Main(string[] args)
    {
        float throwableMass = 10.0f;
        float throwAngleDegrees = 30.0f;
        float initialVelocity = 20.0f;

        var myPlot = new Plot();
        var initialPosition = new Vector2(0.0f, 0.0f);

        float deltaTime = 0.01f;
        float airResistance = 0.4f;
        var throwAngleRadians = float.DegreesToRadians(throwAngleDegrees);
        var currentVelocity = new Vector2(
            (float)Math.Cos(throwAngleRadians) * initialVelocity,
            (float)Math.Sin(throwAngleRadians) * initialVelocity);

        var eulerPoints =
            EulerHorizontalProjection(initialPosition, currentVelocity, deltaTime, airResistance, throwableMass,
                out var eulerFlightData);
        var midPoints =
            MidPointHorizontalProjection(initialPosition, currentVelocity, deltaTime, airResistance, throwableMass,
                out var middleFlightData);
        var analyticalPoints =
            AnalyticalHorizontalProjection(initialPosition, currentVelocity, deltaTime, out var analyticalFlightData);
        DrawIntoPlot(myPlot, eulerPoints, new Color(System.Drawing.Color.Red), "Euler", eulerFlightData, deltaTime,
            airResistance, throwableMass);
        DrawIntoPlot(myPlot, midPoints, new Color(System.Drawing.Color.Blue), "Mid Point", middleFlightData, deltaTime,
            airResistance, throwableMass);
        DrawIntoPlot(myPlot, analyticalPoints, new Color(System.Drawing.Color.Green), "Analytical",
            analyticalFlightData, deltaTime, 0.0f, throwableMass);
        SavePlotAsImage(myPlot);
    }

    private static List<Vector2> EulerHorizontalProjection(Vector2 initialPosition, Vector2 currentVelocity,
        float deltaTime, float airResistance, float throwableMass, out FlightData flightData)
    {
        var currentPosition = initialPosition;
        var points = new List<Vector2> { currentPosition };
        flightData = new FlightData();
        do
        {
            var posXDiff = currentVelocity.X * deltaTime;
            var posYDiff = currentVelocity.Y * deltaTime;
            if (posYDiff > 0.0f)
            {
                flightData.MaxHeight += posYDiff;
            }

            flightData.Range += posXDiff;
            currentPosition.X += posXDiff;
            currentPosition.Y += posYDiff;
            var derivativeOfVelocityX = -(airResistance / throwableMass) *
                                        Math.Sqrt(Math.Pow(currentVelocity.X, 2) + Math.Pow(currentVelocity.Y, 2)) *
                                        currentVelocity.X;

            var derivativeOfVelocityY = -GRAVITY_FORCE - (airResistance / throwableMass) *
                Math.Sqrt(Math.Pow(currentVelocity.X, 2) + Math.Pow(currentVelocity.Y, 2)) *
                currentVelocity.Y;

            currentVelocity.X += (float)derivativeOfVelocityX * deltaTime;
            currentVelocity.Y += (float)derivativeOfVelocityY * deltaTime;
            flightData.FlightTime += deltaTime;
            points.Add(currentPosition);
        } while (currentPosition.Y > 0.0f);

        return points;
    }

    private static List<Vector2> MidPointHorizontalProjection(Vector2 initialPosition, Vector2 currentVelocity,
        float deltaTime, float airResistance, float throwableMass, out FlightData flightData)
    {
        var currentPosition = initialPosition;
        var points = new List<Vector2> { currentPosition };
        flightData = new FlightData();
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

            var posXDiff = midVelocity.X * deltaTime;
            var posYDiff = midVelocity.Y * deltaTime;
            if (posYDiff > 0.0f)
            {
                flightData.MaxHeight += posYDiff;
            }

            flightData.Range += posXDiff;
            currentPosition.X += posXDiff;
            currentPosition.Y += posYDiff;
            currentVelocity.X += (float)midDerivativeOfVelocityX * deltaTime;
            currentVelocity.Y += (float)midDerivativeOfVelocityY * deltaTime;

            flightData.FlightTime += deltaTime;
            points.Add(currentPosition);
        } while (currentPosition.Y > 0.0f);

        return points;
    }

    private static List<Vector2> AnalyticalHorizontalProjection(Vector2 initialPosition, Vector2 initialVelocity,
        float deltaTime, out FlightData flightData)
    {
        flightData = new FlightData();
        flightData.FlightTime = 2.0f * initialVelocity.Y / GRAVITY_FORCE;
        flightData.Range = initialVelocity.X * flightData.FlightTime;
        flightData.MaxHeight = MathF.Pow(initialVelocity.Y, 2) / (2.0f * GRAVITY_FORCE);
        var points = new List<Vector2>();
        for (float time = 0.0f; time < flightData.FlightTime; time += deltaTime)
        {
            var positionX = initialPosition.X + initialVelocity.X * time;
            var positionY = initialPosition.Y + initialVelocity.Y * time
                            - GRAVITY_FORCE * MathF.Pow(time, 2) / 2.0f;
            points.Add(new Vector2(positionX, positionY));
        }

        points.Add(new Vector2(initialPosition.X + flightData.Range, 0.0f));
        return points;
    }

    private static void DrawIntoPlot(Plot plot, List<Vector2> positions, Color color, string calcMethodName,
        FlightData flightData, float deltaTime, float airResistance, float throwableMass)
    {
        var xs = positions.Select(p => p.X).ToArray();
        var ys = positions.Select(p => p.Y).ToArray();

        var scatter = plot.Add.Scatter(xs, ys);

        scatter.Color = color;
        scatter.LineWidth = 2;
        scatter.MarkerSize = 0;

        scatter.LegendText =
            $"{calcMethodName}\ntime step = {deltaTime} s\nair resistance = {airResistance}\n" +
            $"flight time = {flightData.FlightTime} s\n" +
            $"reached range = {flightData.Range}\n" +
            $"max height = {flightData.MaxHeight}\n" +
            $"throwable mass = {throwableMass}";
    }

    private static void SavePlotAsImage(Plot plot)
    {
        plot.XLabel("X");
        plot.YLabel("Y");
        plot.Axes.AutoScale();
        var limits = plot.Axes.GetLimits();

        plot.Axes.SetLimitsY(0.0, limits.Top);
        plot.Axes.SetLimitsX(0.0, limits.Right);
        plot.ShowLegend(Alignment.UpperRight);
        plot.Legend.FontSize = 24;

        string workingDirectory = Directory.GetCurrentDirectory();
        workingDirectory += "/chart_resist_low_step.png";
        plot.SavePng(workingDirectory, 1920, 1080);
    }
}