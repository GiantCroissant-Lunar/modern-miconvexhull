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

using BenchmarkDotNet.Running;

namespace Plate.ModernMIConvexHull.Benchmarks;

/// <summary>
/// Entry point for running MIConvexHull performance benchmarks.
///
/// Benchmarks are based on the original 8PerformanceTests example project and include:
/// - ConvexHullBenchmarks: N-dimensional convex hull computations (2-8D, various point counts)
/// - ConvexHull3DBenchmarks: 3D convex hull with large point sets (1K-1M points)
/// - DelaunayTriangulationBenchmarks: N-dimensional Delaunay triangulation (4-6D)
/// - DelaunayTriangulation3DBenchmarks: 3D Delaunay with large point sets (1K-50K points)
/// - VoronoiMeshBenchmarks: Multi-dimensional Voronoi mesh generation (2-6D, various sizes)
///
/// Usage:
///   Run all benchmarks:           dotnet run -c Release
///   Run specific benchmark:       dotnet run -c Release --filter *ConvexHull*
///   Run with profiler:            dotnet run -c Release --profiler ETW
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        // Run all benchmarks in the assembly
        // BenchmarkDotNet will automatically discover all classes with [Benchmark] attributes
        BenchmarkRunner.Run(typeof(Program).Assembly, args: args);
    }
}
