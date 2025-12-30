using MIConvexHull;
using Plate.ModernSatsuma;
using System;
using System.Collections.Generic;

namespace Plate.ModernMIConvexHull.Satsuma;

public static class VoronoiPathFinding
{
    /// <summary>
    /// Finds the shortest path between two Voronoi cells using Dijkstra.
    /// </summary>
    public static VoronoiPath<TVertex, TCell, TEdge>? FindPath<TVertex, TCell, TEdge>(
        this VoronoiGraph<TVertex, TCell, TEdge> graph,
        TCell start,
        TCell end,
        Func<TEdge, double>? edgeCost = null)
        where TVertex : IVertex
        where TCell : TriangulationCell<TVertex, TCell>, new()
        where TEdge : VoronoiEdge<TVertex, TCell>, new()
    {
        var startNode = graph.GetNode(start);
        var endNode = graph.GetNode(end);

        if (startNode == Node.Invalid || endNode == Node.Invalid)
            return null;

        var costFunc = edgeCost == null 
            ? (Func<Arc, double>)(_ => 1.0)
            : arc => 
            {
                var edge = graph.GetEdge(arc);
                return edge != null ? edgeCost(edge) : 1.0;
            };

        var dijkstra = new Dijkstra(graph, costFunc, DijkstraMode.Sum);
        dijkstra.AddSource(startNode);
        
        var targetNode = dijkstra.RunUntilFixed(endNode);
        if (targetNode == Node.Invalid)
            return null;

        var path = dijkstra.GetPath(endNode);
        return path != null ? new VoronoiPath<TVertex, TCell, TEdge>(graph, path) : null;
    }

    /// <summary>
    /// Calculates the shortest distances from a source cell to all other reachable cells.
    /// </summary>
    public static Dictionary<TCell, double> GetDistances<TVertex, TCell, TEdge>(
        this VoronoiGraph<TVertex, TCell, TEdge> graph,
        TCell start,
        Func<TEdge, double>? edgeCost = null)
        where TVertex : IVertex
        where TCell : TriangulationCell<TVertex, TCell>, new()
        where TEdge : VoronoiEdge<TVertex, TCell>, new()
    {
        var startNode = graph.GetNode(start);
        if (startNode == Node.Invalid)
            return new Dictionary<TCell, double>();

        var costFunc = edgeCost == null 
            ? (Func<Arc, double>)(_ => 1.0)
            : arc => 
            {
                var edge = graph.GetEdge(arc);
                return edge != null ? edgeCost(edge) : 1.0;
            };

        var dijkstra = new Dijkstra(graph, costFunc, DijkstraMode.Sum);
        dijkstra.AddSource(startNode);
        dijkstra.Run();

        var result = new Dictionary<TCell, double>();
        foreach (var node in dijkstra.FixedNodes)
        {
            var cell = graph.GetCell(node);
            if (cell != null)
            {
                result[cell] = dijkstra.GetDistance(node);
            }
        }
        return result;
    }
}
