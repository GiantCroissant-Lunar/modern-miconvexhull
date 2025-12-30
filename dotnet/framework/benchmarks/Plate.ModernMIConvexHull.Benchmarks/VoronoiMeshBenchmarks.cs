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
/// Benchmarks for Voronoi mesh generation across different dimensions and point set sizes.
/// Based on the original 8PerformanceTests example project.
/// </summary>
[MemoryDiagnoser]
public class VoronoiMeshBenchmarks
{
    private DefaultVertex[] _vertices = null!;

    [Params(2, 3, 4, 5, 6)]
    public int Dimension { get; set; }

    [Params(100, 1000, 10000, 100000)]
    public int VertexCount { get; set; }

    private static readonly Random Random = new(0);

    [GlobalSetup]
    public void Setup()
    {
        _vertices = CreateRandomVertices(Dimension, VertexCount, 1000.0);
    }

    [Benchmark(Description = "Voronoi Mesh - Multi-Dimensional")]
    public void VoronoiMesh()
    {
        var result = Triangulation.CreateVoronoi(_vertices);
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
