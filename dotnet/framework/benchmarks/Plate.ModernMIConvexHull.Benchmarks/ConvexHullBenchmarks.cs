/******************************************************************************
 *
 * The MIT License (MIT)
 *
 * MIConvexHull, Copyright (c) 2015 David Sehnal, Matthew Campbell
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in
 * all copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
 * THE SOFTWARE.
 *
 *****************************************************************************/

using System;
using BenchmarkDotNet.Attributes;
using MIConvexHull;

namespace Plate.ModernMIConvexHull.Benchmarks;

/// <summary>
/// Benchmarks for convex hull operations across different dimensions and point set sizes.
/// Based on the original 8PerformanceTests example project.
/// </summary>
[MemoryDiagnoser]
public class ConvexHullBenchmarks
{
    private DefaultVertex[] _vertices2D = null!;
    private DefaultVertex[] _vertices3D = null!;
    private DefaultVertex[] _verticesND = null!;

    [Params(2, 3, 4, 5, 6, 7, 8)]
    public int Dimension { get; set; }

    [Params(100, 250, 500)]
    public int VertexCount { get; set; }

    private static readonly Random Random = new(0);

    [GlobalSetup]
    public void Setup()
    {
        // Pre-generate vertices for different scenarios
        _vertices2D = CreateRandomVertices(2, VertexCount, 1000.0);
        _vertices3D = CreateRandomVertices(3, VertexCount, 1000.0);
        _verticesND = CreateRandomVertices(Dimension, VertexCount, 1000.0);
    }

    [Benchmark(Description = "ConvexHull - N-Dimensional")]
    public void ConvexHullND()
    {
        var result = ConvexHull.Create(_verticesND);
    }

    /// <summary>
    /// Creates random vertices in the specified dimension.
    /// </summary>
    private static DefaultVertex[] CreateRandomVertices(int dimension, int numVertices, double size)
    {
        var vertices = new DefaultVertex[numVertices];
        for (var i = 0; i < numVertices; i++)
        {
            double[] position = new double[dimension];
            for (int j = 0; j < dimension; j++)
            {
                position[j] = size * Random.NextDouble();
            }
            vertices[i] = new DefaultVertex { Position = position };
        }
        return vertices;
    }
}

/// <summary>
/// Specialized benchmarks for 3D convex hull operations with larger point sets.
/// </summary>
[MemoryDiagnoser]
public class ConvexHull3DBenchmarks
{
    private DefaultVertex[] _vertices = null!;

    [Params(1000, 10000, 100000, 1000000)]
    public int VertexCount { get; set; }

    private static readonly Random Random = new(0);

    [GlobalSetup]
    public void Setup()
    {
        _vertices = CreateRandomVertices(3, VertexCount, 1000.0);
    }

    [Benchmark(Description = "ConvexHull - 3D Large Point Sets")]
    public void ConvexHull3D()
    {
        var result = ConvexHull.Create(_vertices);
    }

    private static DefaultVertex[] CreateRandomVertices(int dimension, int numVertices, double size)
    {
        var vertices = new DefaultVertex[numVertices];
        for (var i = 0; i < numVertices; i++)
        {
            double[] position = new double[dimension];
            for (int j = 0; j < dimension; j++)
            {
                position[j] = size * Random.NextDouble();
            }
            vertices[i] = new DefaultVertex { Position = position };
        }
        return vertices;
    }
}
