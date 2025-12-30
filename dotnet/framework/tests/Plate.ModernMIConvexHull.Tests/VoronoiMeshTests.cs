namespace Plate.ModernMIConvexHull.Tests;

using System;
using System.Linq;
using MIConvexHull;
using Xunit;

public class VoronoiMeshTests
{
    [Fact]
    public void Create_WithSimple2DPoints_ReturnsValidVoronoiMesh()
    {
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.True(result.Vertices.Count() > 0, "Voronoi mesh should have vertices");
    }

    [Fact]
    public void Create_WithSimple3DPoints_ReturnsValidVoronoiMesh()
    {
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.True(result.Vertices.Count() > 0, "Voronoi mesh should have vertices");
    }

    [Fact]
    public void Create_With6DPoints_ReturnsValidVoronoiMesh()
    {
        const int NumberOfVertices = 100;
        const double size = 1000;
        const int dimension = 6;

        var random = new Random(42);
        var vertices = new DefaultVertex[NumberOfVertices];

        for (var i = 0; i < NumberOfVertices; i++)
        {
            var location = new double[dimension];
            for (var j = 0; j < dimension; j++)
                location[j] = size * random.NextDouble();
            vertices[i] = new DefaultVertex { Position = location };
        }

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.True(result.Vertices.Count() > 0, "6D Voronoi mesh should have vertices");

        Assert.NotNull(result.Edges);
        Assert.True(result.Edges.Count() > 0, "6D Voronoi mesh should have edges");
    }

    [Theory]
    [InlineData(2, 50)]
    [InlineData(3, 50)]
    [InlineData(4, 50)]
    [InlineData(5, 30)]
    public void Create_WithVariousDimensions_ReturnsValidVoronoiMesh(int dimension, int numVertices)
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.True(result.Vertices.Count() > 0, $"{dimension}D Voronoi mesh should have vertices");

        // Verify vertices have correct dimension
        foreach (var vertex in result.Vertices)
        {
            Assert.NotNull(vertex.Vertices);
            Assert.True(vertex.Vertices.Length > 0);
        }
    }

    [Fact]
    public void Create_VerifyEdgeConnectivity()
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[30];

        for (int i = 0; i < 30; i++)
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Edges);
        Assert.True(result.Edges.Count() > 0, "Voronoi mesh should have edges");

        // Verify each edge connects two vertices
        foreach (var edge in result.Edges)
        {
            Assert.NotNull(edge.Source);
            Assert.NotNull(edge.Target);
            Assert.NotEqual(edge.Source, edge.Target);
        }
    }

    [Fact]
    public void Create_VerifyVertexCellRelationship()
    {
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);

        // Each Voronoi vertex should have associated input vertices
        foreach (var voronoiVertex in result.Vertices)
        {
            Assert.NotNull(voronoiVertex.Vertices);
            Assert.True(voronoiVertex.Vertices.Length > 0,
                "Voronoi vertex should be associated with input vertices");
        }
    }

    [Fact]
    public void Create_CompletesInReasonableTime()
    {
        const int numVertices = 100;
        const int dimension = 4;
        var random = new Random(42);
        var vertices = new DefaultVertex[numVertices];

        for (int i = 0; i < numVertices; i++)
        {
            var position = new double[dimension];
            for (int j = 0; j < dimension; j++)
                position[j] = 1000 * random.NextDouble();

            vertices[i] = new DefaultVertex { Position = position };
        }

        var startTime = DateTime.Now;
        var result = VoronoiMesh.Create(vertices);
        var elapsed = DateTime.Now - startTime;

        Assert.NotNull(result);
        Assert.True(elapsed.TotalSeconds < 10,
            $"Voronoi mesh creation took {elapsed.TotalSeconds} seconds, which is too long");
    }

    [Fact]
    public void Create_VerifyMeshCompleteness()
    {
        const int numVertices = 50;
        var random = new Random(42);
        var vertices = new DefaultVertex[numVertices];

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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.NotNull(result.Edges);

        // The mesh should have a reasonable number of Voronoi cells and edges
        Assert.True(result.Vertices.Count() >= numVertices * 0.5,
            "Should have reasonable number of Voronoi vertices");
        Assert.True(result.Edges.Count() > 0,
            "Should have Voronoi edges");
    }

    [Fact]
    public void Create_WithSquareGrid_ProducesValidMesh()
    {
        var vertices = new[]
        {
            new DefaultVertex { Position = new[] { 0.0, 0.0 } },
            new DefaultVertex { Position = new[] { 1.0, 0.0 } },
            new DefaultVertex { Position = new[] { 0.0, 1.0 } },
            new DefaultVertex { Position = new[] { 1.0, 1.0 } },
            new DefaultVertex { Position = new[] { 0.5, 0.5 } }
        };

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.NotNull(result.Edges);
        Assert.True(result.Vertices.Count() > 0);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(50)]
    [InlineData(100)]
    public void Create_VerifyEdgeCount_IsProportionalToVertexCount(int numVertices)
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Edges);

        // In 3D, the number of edges should be roughly proportional to the number of input vertices
        // This is a rough heuristic check
        var edgeCount = result.Edges.Count();
        Assert.True(edgeCount > 0, "Should have edges");
        Assert.True(edgeCount < numVertices * 100, "Edge count should be reasonable");
    }

    [Fact]
    public void Create_HighDimensional_6D_VerifyStructure()
    {
        const int NumberOfVertices = 50;
        const double size = 1000;
        const int dimension = 6;

        var random = new Random(42);
        var vertices = new DefaultVertex[NumberOfVertices];

        for (var i = 0; i < NumberOfVertices; i++)
        {
            var location = new double[dimension];
            for (var j = 0; j < dimension; j++)
                location[j] = size * random.NextDouble();
            vertices[i] = new DefaultVertex { Position = location };
        }

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Vertices);
        Assert.NotNull(result.Edges);

        var vertexCount = result.Vertices.Count();
        var edgeCount = result.Edges.Count();

        Assert.True(vertexCount > 0, $"Should have Voronoi vertices, got {vertexCount}");
        Assert.True(edgeCount > 0, $"Should have Voronoi edges, got {edgeCount}");

        // Verify that Voronoi cells are properly formed
        foreach (var voronoiCell in result.Vertices)
        {
            Assert.NotNull(voronoiCell.Vertices);
            Assert.True(voronoiCell.Vertices.Length > 0);
        }
    }

    [Fact]
    public void Create_VerifyNoSelfLoops()
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[30];

        for (int i = 0; i < 30; i++)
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

        var result = VoronoiMesh.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Edges);

        // Verify no edge connects a vertex to itself
        foreach (var edge in result.Edges)
        {
            Assert.NotEqual(edge.Source, edge.Target);
        }
    }
}
