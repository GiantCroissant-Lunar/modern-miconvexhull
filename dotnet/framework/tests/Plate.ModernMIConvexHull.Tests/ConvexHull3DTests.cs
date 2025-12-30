namespace Plate.ModernMIConvexHull.Tests;

using System;
using System.Linq;
using MIConvexHull;
using Xunit;

public class ConvexHull3DTests
{
    [Fact]
    public void Create_WithSimpleCube_ReturnsCorrectHull()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 0.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 0.0, 0.0, 10.0 } },
            new DefaultVertex { Position = new[] { 10.0, 0.0, 10.0 } },
            new DefaultVertex { Position = new[] { 10.0, 10.0, 10.0 } },
            new DefaultVertex { Position = new[] { 0.0, 10.0, 10.0 } },
            new DefaultVertex { Position = new[] { 5.0, 5.0, 5.0 } } // Interior point
        };

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Points);
        Assert.Equal(8, result.Result.Points.Count());
    }

    [Fact]
    public void Create_WithTetrahedron_ReturnsCorrectHull()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 5.0, 10.0 } }
        };

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Points);
        Assert.Equal(4, result.Result.Points.Count());
        Assert.NotNull(result.Result.Faces);
        Assert.Equal(4, result.Result.Faces.Count());
    }

    [Theory]
    [InlineData(100, 1000.0)]
    [InlineData(1000, 1000.0)]
    [InlineData(10000, 1000.0)]
    public void Create_WithRandom3DPoints_ReturnsValidHull(int numVertices, double size)
    {
        var random = new Random(42); // Fixed seed for reproducibility
        var vertices = new DefaultVertex[numVertices];

        for (int i = 0; i < numVertices; i++)
        {
            vertices[i] = new DefaultVertex
            {
                Position = new[]
                {
                    size * random.NextDouble(),
                    size * random.NextDouble(),
                    size * random.NextDouble()
                }
            };
        }

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Points);
        Assert.True(result.Result.Points.Count() >= 4, "3D convex hull should have at least 4 points");
        Assert.True(result.Result.Points.Count() <= numVertices, "Hull cannot have more points than input");

        Assert.NotNull(result.Result.Faces);
        Assert.True(result.Result.Faces.Count() >= 4, "3D convex hull should have at least 4 faces");
    }

    [Fact]
    public void Create_WithNoInterfaces_UsingDoubleArrays_ReturnsValidHull()
    {
        const int NumberOfVertices = 1000;
        const double size = 1000;
        const int dimension = 3;

        var random = new Random(42);
        var vertices = new double[NumberOfVertices][];

        for (var i = 0; i < NumberOfVertices; i++)
        {
            var location = new double[dimension];
            for (var j = 0; j < dimension; j++)
                location[j] = size * random.NextDouble();
            vertices[i] = location;
        }

        var convexHull = ConvexHull.Create(vertices);

        Assert.NotNull(convexHull);
        Assert.NotNull(convexHull.Result);
        Assert.NotNull(convexHull.Result.Points);

        var hullPoints = convexHull.Result.Points.Select(p => p.Position).ToArray();

        Assert.True(hullPoints.Length >= 4, "Hull should have at least 4 points");
        Assert.True(hullPoints.Length <= NumberOfVertices, "Hull cannot have more points than input");
    }

    [Theory]
    [InlineData(3, 100)]
    [InlineData(4, 100)]
    [InlineData(5, 50)]
    public void Create_WithMultipleDimensions_ReturnsValidHull(int dimension, int numVertices)
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[numVertices];

        for (int i = 0; i < numVertices; i++)
        {
            var position = new double[dimension];
            for (int j = 0; j < dimension; j++)
                position[j] = 1000 * random.NextDouble();

            vertices[i] = new DefaultVertex { Position = position };
        }

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Points);
        Assert.True(result.Result.Points.Count() >= dimension + 1,
            $"{dimension}D convex hull should have at least {dimension + 1} points");
    }

    [Fact]
    public void Create_WithCollinear3DPoints_HandlesCorrectly()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 1.0, 1.0, 1.0 } },
            new DefaultVertex { Position = new[] { 2.0, 2.0, 2.0 } },
            new DefaultVertex { Position = new[] { 3.0, 3.0, 3.0 } }
        };

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        // Collinear points in 3D should still produce some result
        // The exact behavior may vary, but it shouldn't crash
    }

    [Fact]
    public void Create_WithCoplanar3DPoints_HandlesCorrectly()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 0.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 5.0, 0.0 } } // All points in z=0 plane
        };

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        // Coplanar points should still produce some result
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(5000)]
    public void Create_LargePointSet_CompletesInReasonableTime(int numVertices)
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[numVertices];

        for (int i = 0; i < numVertices; i++)
        {
            vertices[i] = new DefaultVertex
            {
                Position = new[]
                {
                    1000 * random.NextDouble(),
                    1000 * random.NextDouble(),
                    1000 * random.NextDouble()
                }
            };
        }

        var startTime = DateTime.Now;
        var result = ConvexHull.Create(vertices);
        var elapsed = DateTime.Now - startTime;

        Assert.NotNull(result);
        Assert.NotNull(result.Result);

        // Should complete in reasonable time (less than 10 seconds for these sizes)
        Assert.True(elapsed.TotalSeconds < 10,
            $"Computation took {elapsed.TotalSeconds} seconds, which is too long");
    }

    [Fact]
    public void Create_WithDuplicateVertices_HandlesCorrectly()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 5.0, 10.0 } },
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } }, // Duplicate
            new DefaultVertex { Position = new[] { 10.0, 0.0, 0.0 } } // Duplicate
        };

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Points);
        Assert.True(result.Result.Points.Count() >= 4);
    }

    [Fact]
    public void Create_VerifyFaceVertexRelationship()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 10.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 10.0, 0.0 } },
            new DefaultVertex { Position = new[] { 5.0, 5.0, 10.0 } }
        };

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Faces);

        // Each face in a 3D hull should have vertices
        foreach (var face in result.Result.Faces)
        {
            Assert.NotNull(face.Vertices);
            Assert.True(face.Vertices.Length >= 3, "Each face should have at least 3 vertices");
        }
    }
}
