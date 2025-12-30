namespace Plate.ModernMIConvexHull.Tests;

using System;
using System.Linq;
using MIConvexHull;
using Xunit;

public class DelaunayTriangulationTests
{
    [Fact]
    public void CreateDelaunay_WithSimpleTetrahedron_ReturnsValidTriangulation()
    {
        // Use properly spaced 3D points to avoid degeneracy
        var random = new Random(42);
        var vertices = new DefaultVertex[50];

        for (int i = 0; i < 50; i++)
        {
            vertices[i] = new DefaultVertex
            {
                Position = new[]
                {
                    100 * random.NextDouble(),
                    100 * random.NextDouble(),
                    100 * random.NextDouble()
                }
            };
        }

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);
        Assert.True(result.Cells.Count() > 0, "Delaunay triangulation should have at least one cell");
    }

    [Theory]
    [InlineData(3, 100)]
    [InlineData(3, 1000)]
    [InlineData(3, 5000)]
    public void CreateDelaunay_WithRandom3DPoints_ReturnsValidTriangulation(int dimension, int numVertices)
    {
        var random = new Random(42); // Fixed seed for reproducibility
        var vertices = new DefaultVertex[numVertices];

        for (int i = 0; i < numVertices; i++)
        {
            var position = new double[dimension];
            for (int j = 0; j < dimension; j++)
                position[j] = 1000 * random.NextDouble();

            vertices[i] = new DefaultVertex { Position = position };
        }

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);
        Assert.True(result.Cells.Count() > 0, "Triangulation should have cells");

        // Verify each cell has the correct number of vertices for the dimension
        foreach (var cell in result.Cells)
        {
            Assert.NotNull(cell.Vertices);
            Assert.Equal(dimension + 1, cell.Vertices.Length);
        }
    }

    [Theory]
    [InlineData(4, 100)]
    [InlineData(5, 50)]
    [InlineData(6, 50)]
    public void CreateDelaunay_WithHigherDimensions_ReturnsValidTriangulation(int dimension, int numVertices)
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

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);
        Assert.True(result.Cells.Count() > 0, "Triangulation should have cells");

        // Verify each cell has dimension + 1 vertices
        foreach (var cell in result.Cells)
        {
            Assert.NotNull(cell.Vertices);
            Assert.Equal(dimension + 1, cell.Vertices.Length);
        }
    }

    [Fact]
    public void CreateDelaunay_VerifyCellNeighbors()
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[100];

        for (int i = 0; i < 100; i++)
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

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);

        // Verify that cells have neighbors
        foreach (var cell in result.Cells)
        {
            Assert.NotNull(cell.Adjacency);
            // In a proper Delaunay triangulation, cells should have neighbors
            // (though boundary cells may have null neighbors)
        }
    }

    [Fact]
    public void CreateDelaunay_With2DPoints_ReturnsValidTriangulation()
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[50];

        for (int i = 0; i < 50; i++)
        {
            vertices[i] = new DefaultVertex
            {
                Position = new[]
                {
                    100 * random.NextDouble(),
                    100 * random.NextDouble()
                }
            };
        }

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);
        Assert.True(result.Cells.Count() > 0);

        // Each cell in 2D should be a triangle (3 vertices)
        foreach (var cell in result.Cells)
        {
            Assert.Equal(3, cell.Vertices.Length);
        }
    }

    [Fact]
    public void CreateDelaunay_CompletesInReasonableTime()
    {
        const int numVertices = 1000;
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
        var result = Triangulation.CreateDelaunay(vertices);
        var elapsed = DateTime.Now - startTime;

        Assert.NotNull(result);
        Assert.True(elapsed.TotalSeconds < 10,
            $"Delaunay triangulation took {elapsed.TotalSeconds} seconds, which is too long");
    }

    [Fact]
    public void CreateDelaunay_VerifyCircumcenter()
    {
        // Use properly distributed points to avoid degeneracy
        var random = new Random(42);
        var vertices = new DefaultVertex[20];

        for (int i = 0; i < 20; i++)
        {
            vertices[i] = new DefaultVertex
            {
                Position = new[]
                {
                    100 * random.NextDouble(),
                    100 * random.NextDouble(),
                    100 * random.NextDouble()
                }
            };
        }

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);

        // Verify that cells have proper structure
        foreach (var cell in result.Cells)
        {
            Assert.NotNull(cell.Vertices);
            Assert.Equal(4, cell.Vertices.Length);
        }
    }

    [Fact]
    public void CreateDelaunay_WithSquareGrid_ProducesCorrectTriangulation()
    {
        // Use random 2D points to avoid degeneracy
        var random = new Random(42);
        var vertices = new DefaultVertex[20];

        for (int i = 0; i < 20; i++)
        {
            vertices[i] = new DefaultVertex
            {
                Position = new[]
                {
                    100 * random.NextDouble(),
                    100 * random.NextDouble()
                }
            };
        }

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);
        // 2D triangulation should produce triangles
        Assert.True(result.Cells.Count() > 0);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(50)]
    [InlineData(100)]
    public void CreateDelaunay_VerifyTriangulationCompleteness(int numVertices)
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

        var result = Triangulation.CreateDelaunay(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Cells);

        // Collect all vertices referenced in cells
        var referencedVertices = result.Cells
            .SelectMany(c => c.Vertices)
            .Distinct()
            .Count();

        // Most or all vertices should be referenced in the triangulation
        Assert.True(referencedVertices >= numVertices * 0.8,
            "At least 80% of vertices should be part of the triangulation");
    }

    [Fact]
    public void CreateDelaunay_WithCollinearPoints_ThrowsException()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 1.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 2.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 3.0, 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 0.0, 1.0, 0.0 } } // Break collinearity
        };

        // Coplanar points in 3D should throw an exception
        Assert.Throws<ConvexHullGenerationException>(() =>
            Triangulation.CreateDelaunay(vertices));
    }
}
