using MIConvexHull;
using Plate.ModernMIConvexHull.Satsuma;
using Plate.ModernSatsuma;
using Xunit;

namespace Plate.ModernMIConvexHull.Satsuma.Tests;

public class VoronoiGraphTests
{
    // Basic vertex for testing
    public class Vertex : IVertex2D, IVertex
    {
        public double[] Position { get; set; }
        public double X => Position[0];
        public double Y => Position[1];

        public Vertex(double x, double y)
        {
            Position = new[] { x, y };
        }
    }

    [Fact]
    public void ConstructGraph_FromVoronoiMesh()
    {
        // Arrange: Create a simple Voronoi mesh
        // 4 points forming a square
        var points = new List<Vertex>
        {
            new Vertex(0, 0),
            new Vertex(10, 0),
            new Vertex(10, 10),
            new Vertex(0, 10),
            new Vertex(5, 5) // Center point to ensure interesting triangulation
        };

        var mesh = VoronoiMesh.Create<Vertex, DefaultTriangulationCell<Vertex>, VoronoiEdge<Vertex, DefaultTriangulationCell<Vertex>>>(points);
        
        // Act: Create graph adapter
        var graph = new VoronoiGraph<Vertex, DefaultTriangulationCell<Vertex>, VoronoiEdge<Vertex, DefaultTriangulationCell<Vertex>>>(mesh);

        // Assert
        Assert.True(graph.NodeCount() > 0);
        Assert.Equal(mesh.Vertices.Count(), graph.NodeCount());
        Assert.Equal(mesh.Edges.Count(), graph.ArcCount());
    }

    [Fact]
    public void PathFinding_FindsRoute()
    {
        // Arrange
        var points = new List<Vertex>();
        // Grid of points
        for (int x = 0; x < 5; x++)
        {
            for (int y = 0; y < 5; y++)
            {
                points.Add(new Vertex(x * 10, y * 10));
            }
        }

        var mesh = VoronoiMesh.Create<Vertex, DefaultTriangulationCell<Vertex>, VoronoiEdge<Vertex, DefaultTriangulationCell<Vertex>>>(points);
        var graph = new VoronoiGraph<Vertex, DefaultTriangulationCell<Vertex>, VoronoiEdge<Vertex, DefaultTriangulationCell<Vertex>>>(mesh);

        var start = mesh.Vertices.First();
        var end = mesh.Vertices.Last();

        // Act
        var path = graph.FindPath(start, end);

        // Assert
        Assert.NotNull(path);
        Assert.True(path.Length > 0);
        Assert.Equal(start, path.FirstCell);
        Assert.Equal(end, path.LastCell);
    }

    [Fact]
    public void Analysis_ConnectedComponents()
    {
        // Arrange: A single connected mesh
         var points = new List<Vertex>
        {
            new Vertex(0, 0), new Vertex(10, 0), new Vertex(5, 10), new Vertex(5, 5)
        };

        var mesh = VoronoiMesh.Create<Vertex, DefaultTriangulationCell<Vertex>, VoronoiEdge<Vertex, DefaultTriangulationCell<Vertex>>>(points);
        var graph = new VoronoiGraph<Vertex, DefaultTriangulationCell<Vertex>, VoronoiEdge<Vertex, DefaultTriangulationCell<Vertex>>>(mesh);

        // Act
        var components = graph.GetConnectedComponents();

        // Assert
        Assert.Single(components); // Should be 1 component
        Assert.Equal(graph.NodeCount(), components[0].Count);
    }
}
