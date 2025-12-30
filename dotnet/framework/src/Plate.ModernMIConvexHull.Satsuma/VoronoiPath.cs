using MIConvexHull;
using Plate.ModernSatsuma;
using System.Collections.Generic;
using System.Linq;

namespace Plate.ModernMIConvexHull.Satsuma;

/// <summary>
/// Represents a path through a Voronoi graph.
/// </summary>
public class VoronoiPath<TVertex, TCell, TEdge>
    where TVertex : IVertex
    where TCell : TriangulationCell<TVertex, TCell>, new()
    where TEdge : VoronoiEdge<TVertex, TCell>, new()
{
    private readonly VoronoiGraph<TVertex, TCell, TEdge> _graph;
    private readonly IPath _satsumaPath;

    internal VoronoiPath(VoronoiGraph<TVertex, TCell, TEdge> graph, IPath satsumaPath)
    {
        _graph = graph;
        _satsumaPath = satsumaPath;
    }

    /// <summary>
    /// Gets the cells (Voronoi vertices) in the path.
    /// </summary>
    public IEnumerable<TCell> Cells => _satsumaPath.Nodes().Select(n => _graph.GetCell(n)!);

    /// <summary>
    /// Gets the edges in the path.
    /// </summary>
    public IEnumerable<TEdge> Edges => _satsumaPath.Arcs().Select(a => _graph.GetEdge(a)!);

    /// <summary>
    /// Gets the first cell in the path.
    /// </summary>
    public TCell? FirstCell => _graph.GetCell(_satsumaPath.FirstNode);

    /// <summary>
    /// Gets the last cell in the path.
    /// </summary>
    public TCell? LastCell => _graph.GetCell(_satsumaPath.LastNode);

    /// <summary>
    /// Gets the length of the path in terms of number of edges.
    /// </summary>
    public int Length => _satsumaPath.ArcCount();

    /// <summary>
    /// Gets the underlying Satsuma path.
    /// </summary>
    public IPath SatsumaPath => _satsumaPath;
}
