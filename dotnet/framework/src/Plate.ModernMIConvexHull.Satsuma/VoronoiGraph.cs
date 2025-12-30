using MIConvexHull;
using Plate.ModernSatsuma;
using System.Collections.Generic;
using System.Linq;

namespace Plate.ModernMIConvexHull.Satsuma;

/// <summary>
/// A graph adapter that wraps a MIConvexHull VoronoiMesh.
/// Enables using Satsuma graph algorithms on Voronoi diagrams.
/// </summary>
/// <typeparam name="TVertex">The vertex type of the input data.</typeparam>
/// <typeparam name="TCell">The cell type (Voronoi vertex / Delaunay face).</typeparam>
/// <typeparam name="TEdge">The edge type.</typeparam>
public class VoronoiGraph<TVertex, TCell, TEdge> : IGraph
    where TVertex : IVertex
    where TCell : TriangulationCell<TVertex, TCell>, new()
    where TEdge : VoronoiEdge<TVertex, TCell>, new()
{
    private readonly VoronoiMesh<TVertex, TCell, TEdge> _mesh;
    
    private readonly Dictionary<TCell, Node> _cellToNode;
    private readonly Dictionary<Node, TCell> _nodeToCell;
    
    private readonly Dictionary<TEdge, Arc> _edgeToArc;
    private readonly Dictionary<Arc, TEdge> _arcToEdge;
    
    private readonly Dictionary<Node, List<Arc>> _nodeArcs;
    private readonly Dictionary<Arc, (Node U, Node V)> _arcEndpoints;

    /// <summary>
    /// Gets the underlying Voronoi mesh.
    /// </summary>
    public VoronoiMesh<TVertex, TCell, TEdge> Mesh => _mesh;

    /// <summary>
    /// Initializes a new instance of the VoronoiGraph.
    /// </summary>
    /// <param name="mesh">The Voronoi mesh to wrap.</param>
    public VoronoiGraph(VoronoiMesh<TVertex, TCell, TEdge> mesh)
    {
        _mesh = mesh;
        
        _cellToNode = new Dictionary<TCell, Node>();
        _nodeToCell = new Dictionary<Node, TCell>();
        _edgeToArc = new Dictionary<TEdge, Arc>();
        _arcToEdge = new Dictionary<Arc, TEdge>();
        _nodeArcs = new Dictionary<Node, List<Arc>>();
        _arcEndpoints = new Dictionary<Arc, (Node U, Node V)>();
        
        BuildGraph();
    }

    private void BuildGraph()
    {
        long nodeId = 1;
        foreach (var cell in _mesh.Vertices)
        {
            var node = new Node(nodeId++);
            _cellToNode[cell] = node;
            _nodeToCell[node] = cell;
            _nodeArcs[node] = new List<Arc>();
        }

        long arcId = 1;
        foreach (var edge in _mesh.Edges)
        {
            // VoronoiEdges connects two cells
            if (!_cellToNode.TryGetValue(edge.Source, out var u) || 
                !_cellToNode.TryGetValue(edge.Target, out var v))
            {
                continue; // Should not happen if mesh is consistent
            }

            var arc = new Arc(arcId++);
            _edgeToArc[edge] = arc;
            _arcToEdge[arc] = edge;
            _arcEndpoints[arc] = (u, v);
            
            _nodeArcs[u].Add(arc);
            _nodeArcs[v].Add(arc);
        }
    }

    /// <summary>
    /// Gets the Satsuma Node corresponding to a Voronoi cell (Voronoi vertex).
    /// </summary>
    public Node GetNode(TCell cell)
    {
        return _cellToNode.TryGetValue(cell, out var node) ? node : Node.Invalid;
    }

    /// <summary>
    /// Gets the Voronoi cell (Voronoi vertex) corresponding to a Satsuma Node.
    /// </summary>
    public TCell? GetCell(Node node)
    {
        return _nodeToCell.TryGetValue(node, out var cell) ? cell : default;
    }

    /// <summary>
    /// Gets the Satsuma Arc corresponding to a Voronoi edge.
    /// </summary>
    public Arc GetArc(TEdge edge)
    {
        return _edgeToArc.TryGetValue(edge, out var arc) ? arc : Arc.Invalid;
    }

    /// <summary>
    /// Gets the Voronoi edge corresponding to a Satsuma Arc.
    /// </summary>
    public TEdge? GetEdge(Arc arc)
    {
        return _arcToEdge.TryGetValue(arc, out var edge) ? edge : default;
    }

    #region IGraph Implementation

    public Node U(Arc arc) => _arcEndpoints.TryGetValue(arc, out var eps) ? eps.U : Node.Invalid;
    public Node V(Arc arc) => _arcEndpoints.TryGetValue(arc, out var eps) ? eps.V : Node.Invalid;
    
    // In VoronoiMesh, edges are undirected connections.
    // We treat them as undirected edges in Satsuma.
    public bool IsEdge(Arc arc) => _arcToEdge.ContainsKey(arc);

    public IEnumerable<Node> Nodes() => _nodeToCell.Keys;
    
    public IEnumerable<Arc> Arcs(ArcFilter filter = ArcFilter.All)
    {
        if (filter == ArcFilter.All || filter == ArcFilter.Edge)
            return _arcToEdge.Keys;
        return Enumerable.Empty<Arc>();
    }

    public IEnumerable<Arc> Arcs(Node u, ArcFilter filter = ArcFilter.All)
    {
        if (!_nodeArcs.TryGetValue(u, out var arcs))
            return Enumerable.Empty<Arc>();
            
        if (filter == ArcFilter.All || filter == ArcFilter.Edge)
            return arcs;
            
        return arcs.Where(arc => 
        {
            if (filter == ArcFilter.Forward) return IsEdge(arc) || U(arc) == u;
            if (filter == ArcFilter.Backward) return IsEdge(arc) || V(arc) == u;
            return true;
        });
    }

    public IEnumerable<Arc> Arcs(Node u, Node v, ArcFilter filter = ArcFilter.All)
    {
        return Arcs(u, filter).Where(arc => this.Other(arc, u) == v);
    }

    public int NodeCount() => _nodeToCell.Count;
    
    public int ArcCount(ArcFilter filter = ArcFilter.All)
    {
        if (filter == ArcFilter.All || filter == ArcFilter.Edge)
            return _arcToEdge.Count;
        return 0;
    }

    public int ArcCount(Node u, ArcFilter filter = ArcFilter.All) => Arcs(u, filter).Count();
    
    public int ArcCount(Node u, Node v, ArcFilter filter = ArcFilter.All) => Arcs(u, v, filter).Count();

    public bool HasNode(Node node) => _nodeToCell.ContainsKey(node);
    
    public bool HasArc(Arc arc) => _arcToEdge.ContainsKey(arc);

    #endregion
}
