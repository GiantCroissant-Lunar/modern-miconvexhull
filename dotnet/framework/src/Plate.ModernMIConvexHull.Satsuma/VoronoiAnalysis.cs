using MIConvexHull;
using Plate.ModernSatsuma;
using System.Collections.Generic;
using System.Linq;

namespace Plate.ModernMIConvexHull.Satsuma;

public static class VoronoiAnalysis
{
    /// <summary>
    /// Gets connected components of the Voronoi mesh.
    /// </summary>
    public static List<HashSet<TCell>> GetConnectedComponents<TVertex, TCell, TEdge>(
        this VoronoiGraph<TVertex, TCell, TEdge> graph)
        where TVertex : IVertex
        where TCell : TriangulationCell<TVertex, TCell>, new()
        where TEdge : VoronoiEdge<TVertex, TCell>, new()
    {
        var components = new List<HashSet<TCell>>();
        var visited = new HashSet<Node>();

        foreach (var startNode in graph.Nodes())
        {
            if (visited.Contains(startNode)) continue;

            var component = new HashSet<TCell>();
            var bfs = new Bfs(graph);
            bfs.AddSource(startNode);
            bfs.Run();

            foreach (var node in bfs.ReachedNodes)
            {
                visited.Add(node);
                var cell = graph.GetCell(node);
                if (cell != null)
                {
                    component.Add(cell);
                }
            }
            components.Add(component);
        }

        return components;
    }
}
