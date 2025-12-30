namespace Plate.ModernMIConvexHull.Tests;

using System;
using System.Linq;
using MIConvexHull;
using Xunit;

public class ConvexHull2DTests
{
    private struct Vertex2D : IVertex2D
    {
        public Vertex2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; set; }
        public double Y { get; set; }
    }

    [Fact]
    public void Create2D_WithSimpleSquare_ReturnsCorrectHull()
    {
        var points = new[]
        {
            new Vertex2D(0, 0),
            new Vertex2D(10, 0),
            new Vertex2D(10, 10),
            new Vertex2D(0, 10),
            new Vertex2D(5, 5) // Interior point
        };

        var result = ConvexHull.Create2D(points);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.Equal(4, result.Result.Count);
    }

    [Fact]
    public void Create2D_WithCollinearPoints_HandlesCorrectly()
    {
        var points = new[]
        {
            new Vertex2D(0, 0),
            new Vertex2D(1, 1),
            new Vertex2D(2, 2),
            new Vertex2D(3, 3)
        };

        var result = ConvexHull.Create2D(points);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        // Collinear points should result in 2 or more points on the hull
        Assert.True(result.Result.Count >= 2);
    }

    [Fact]
    public void Create2D_EdgeCase1_FromOriginalTests()
    {
        var points = new[]
        {
            new Vertex2D(142.875, 128.549242659264),
            new Vertex2D(15.8749971, 128.549242659264),
            new Vertex2D(15.8749971, 123.0711471861),
            new Vertex2D(15.8749971, 102.044504779806),
            new Vertex2D(112.756631954527, 102.044504779806),
            new Vertex2D(142.875, 102.044504779806),
            new Vertex2D(142.875, 103.211199448627),
            new Vertex2D(142.875, 128.549242659264),
            new Vertex2D(15.8749971, 107.537039367956),
            new Vertex2D(142.875, 107.537039367956),
            new Vertex2D(142.875, 123.0711471861),
            new Vertex2D(122.567413667611, 123.0711471861),
            new Vertex2D(15.8749971, 123.0711471861),
        };

        var result = ConvexHull.Create2D(points, 1e-10);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.True(result.Result.Count >= 3);

        // Verify perimeter calculation works
        var perimeter = CalculatePerimeter(result.Result);
        Assert.True(perimeter > 0);
    }

    [Fact]
    public void Create2D_EdgeCase2_FromOriginalTests()
    {
        var points = new[]
        {
            new Vertex2D(142.875, 131.997024961786),
            new Vertex2D(46.8831210665006, 131.997024961786),
            new Vertex2D(15.8749971, 131.997024961786),
            new Vertex2D(15.8749971, 118.546749549146),
            new Vertex2D(15.8749971, 99.8873378986474),
            new Vertex2D(15.8749971, 98.5973931147587),
            new Vertex2D(142.875, 98.5973931147587),
            new Vertex2D(142.875, 103.211199448627),
            new Vertex2D(142.875, 131.997024961786),
            new Vertex2D(15.8749971, 107.537039367956),
            new Vertex2D(142.875, 107.537039367956),
            new Vertex2D(142.875, 123.0711471861),
            new Vertex2D(122.567413667611, 123.0711471861),
            new Vertex2D(15.8749971, 123.0711471861),
        };

        var result = ConvexHull.Create2D(points, 1e-10);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.True(result.Result.Count >= 3);
    }

    [Fact]
    public void Create2D_EdgeCase8_DegenerateRectangle()
    {
        var points = new[]
        {
            new Vertex2D(25.3999977, -237.46763546929208),
            new Vertex2D(25.3999977, -254.00001529999997),
            new Vertex2D(292.1000061, -254.0000153),
            new Vertex2D(330.2000122, -254.00001529999997),
            new Vertex2D(330.2000122, -219.39469697624477),
            new Vertex2D(330.2000122, 1.1742143626199923E-15),
            new Vertex2D(63.5000038, 1.1742143626199925E-15),
            new Vertex2D(25.3999977, 1.1742143626199923E-15),
            new Vertex2D(25.399997699999997, -17.010983139277897),
            new Vertex2D(25.3999977, -254.0000153),
            new Vertex2D(63.5000038, -254.00001530000003),
            new Vertex2D(292.1000061, -254.00001530000003),
            new Vertex2D(330.20001220000006, -254.0000153),
            new Vertex2D(330.20001220000006, -219.22213574366245),
            new Vertex2D(330.20001220000006, 1.1586618619264479E-15),
            new Vertex2D(25.3999977, 1.1586618619264479E-15),
        };

        var result = ConvexHull.Create2D(points);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.True(result.Result.Count >= 3);
    }

    [Theory]
    [InlineData(10, 100)]
    [InlineData(100, 1000)]
    [InlineData(1000, 10000)]
    public void Create2D_WithRandomPoints_ReturnsValidHull(int numPoints, double size)
    {
        var random = new Random(42); // Fixed seed for reproducibility
        var points = new Vertex2D[numPoints];

        for (int i = 0; i < numPoints; i++)
        {
            points[i] = new Vertex2D(size * random.NextDouble(), size * random.NextDouble());
        }

        var result = ConvexHull.Create2D(points);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.True(result.Result.Count >= 3, "Convex hull should have at least 3 points");
        Assert.True(result.Result.Count <= numPoints, "Hull cannot have more points than input");

        // Verify perimeter is positive
        var perimeter = CalculatePerimeter(result.Result);
        Assert.True(perimeter > 0, "Perimeter should be positive");
    }

    [Fact]
    public void Create2D_WithThreePoints_ReturnsTriangle()
    {
        var points = new[]
        {
            new Vertex2D(0, 0),
            new Vertex2D(10, 0),
            new Vertex2D(5, 10)
        };

        var result = ConvexHull.Create2D(points);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.Equal(3, result.Result.Count);
    }

    [Fact]
    public void Create2D_WithDuplicatePoints_HandlesCorrectly()
    {
        var points = new[]
        {
            new Vertex2D(0, 0),
            new Vertex2D(10, 0),
            new Vertex2D(10, 10),
            new Vertex2D(0, 10),
            new Vertex2D(0, 0), // Duplicate
            new Vertex2D(10, 0), // Duplicate
        };

        var result = ConvexHull.Create2D(points);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.True(result.Result.Count >= 3);
    }

    [Fact]
    public void Create2D_WithHighPrecisionTolerance_HandlesClosePoints()
    {
        var points = new[]
        {
            new Vertex2D(0, 0),
            new Vertex2D(10, 0),
            new Vertex2D(10, 10),
            new Vertex2D(0, 10),
            new Vertex2D(0.0001, 0.0001) // Very close to origin
        };

        var result = ConvexHull.Create2D(points, 1e-10);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.True(result.Result.Count >= 3);
    }

    private static double CalculatePerimeter(System.Collections.Generic.IList<Vertex2D> hull)
    {
        if (hull.Count < 2) return 0;

        double perimeter = Math.Sqrt(
            (hull[^1].X - hull[0].X) * (hull[^1].X - hull[0].X) +
            (hull[^1].Y - hull[0].Y) * (hull[^1].Y - hull[0].Y));

        for (int i = 1; i < hull.Count; i++)
        {
            perimeter += Math.Sqrt(
                (hull[i].X - hull[i - 1].X) * (hull[i].X - hull[i - 1].X) +
                (hull[i].Y - hull[i - 1].Y) * (hull[i].Y - hull[i - 1].Y));
        }

        return perimeter;
    }
}
