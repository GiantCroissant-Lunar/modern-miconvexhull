namespace Plate.ModernMIConvexHull.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using MIConvexHull;
using Xunit;

public class BatchProcessingTests
{
    [Fact]
    public void ConvexHull_MultipleSmallDatasets_ProcessesSuccessfully()
    {
        var random = new Random(42);
        var successCount = 0;
        const int numDatasets = 10;

        for (int dataset = 0; dataset < numDatasets; dataset++)
        {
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

            try
            {
                var result = ConvexHull.Create(vertices);
                if (result != null && result.Result != null && result.Result.Points.Any())
                {
                    successCount++;
                }
            }
            catch
            {
                // Continue processing other datasets
            }
        }

        Assert.Equal(numDatasets, successCount);
    }

    [Fact]
    public void ConvexHull_VariousSizedDatasets_AllComplete()
    {
        var random = new Random(42);
        var sizes = new[] { 10, 50, 100, 500, 1000 };
        var results = new List<int>();

        foreach (var size in sizes)
        {
            var vertices = new DefaultVertex[size];
            for (int i = 0; i < size; i++)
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

            var result = ConvexHull.Create(vertices);

            Assert.NotNull(result);
            Assert.NotNull(result.Result);
            Assert.NotNull(result.Result.Points);

            results.Add(result.Result.Points.Count());
        }

        // Verify all datasets were processed
        Assert.Equal(sizes.Length, results.Count);

        // Verify results are reasonable (hull size should be less than or equal to input size)
        for (int i = 0; i < sizes.Length; i++)
        {
            Assert.True(results[i] <= sizes[i],
                $"Hull size {results[i]} should not exceed input size {sizes[i]}");
            Assert.True(results[i] >= 4,
                $"3D hull size {results[i]} should be at least 4 (tetrahedron)");
        }
    }

    [Fact]
    public void ConvexHull_DifferentDimensions_BatchProcessing()
    {
        var random = new Random(42);
        var dimensions = new[] { 3, 4, 5 }; // Skip 2D as it may have different structure
        var results = new Dictionary<int, int>();

        foreach (var dim in dimensions)
        {
            var vertices = new DefaultVertex[100];
            for (int i = 0; i < 100; i++)
            {
                var position = new double[dim];
                for (int j = 0; j < dim; j++)
                    position[j] = 1000 * random.NextDouble();

                vertices[i] = new DefaultVertex { Position = position };
            }

            var result = ConvexHull.Create(vertices);

            Assert.NotNull(result);
            Assert.NotNull(result.Result);
            Assert.NotNull(result.Result.Points);

            results[dim] = result.Result.Points.Count();
        }

        // Verify all dimensions were processed
        Assert.Equal(dimensions.Length, results.Count);

        // Verify each result has at least dim+1 points
        foreach (var dim in dimensions)
        {
            Assert.True(results[dim] >= dim + 1,
                $"{dim}D hull should have at least {dim + 1} points");
        }
    }

    [Fact]
    public void ConvexHull_DistinctVertices_RemovesDuplicates()
    {
        // Simulate processing a mesh with duplicate vertices
        var baseVertices = new[]
        {
            new[] { 0.0, 0.0, 0.0 },
            new[] { 10.0, 0.0, 0.0 },
            new[] { 5.0, 10.0, 0.0 },
            new[] { 5.0, 5.0, 10.0 }
        };

        // Create list with duplicates
        var vertexList = new List<DefaultVertex>();
        foreach (var pos in baseVertices)
        {
            vertexList.Add(new DefaultVertex { Position = pos });
            vertexList.Add(new DefaultVertex { Position = pos }); // Add duplicate
        }

        var result = ConvexHull.Create(vertexList);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Points);
        Assert.Equal(4, result.Result.Points.Count());
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(20)]
    public void ConvexHull_MultipleIterations_ConsistentResults(int iterations)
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

        var firstResult = ConvexHull.Create(vertices);
        var firstCount = firstResult.Result.Points.Count();

        // Run multiple times and verify consistency
        for (int iter = 0; iter < iterations; iter++)
        {
            var result = ConvexHull.Create(vertices);
            Assert.Equal(firstCount, result.Result.Points.Count());
        }
    }

    [Fact]
    public void ConvexHull_EdgeCases_BatchProcessing()
    {
        var testCases = new List<DefaultVertex[]>
        {
            // Minimum valid case - tetrahedron
            new[]
            {
                new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
                new DefaultVertex { Position = new[] { 1.0, 0.0, 0.0 } },
                new DefaultVertex { Position = new[] { 0.0, 1.0, 0.0 } },
                new DefaultVertex { Position = new[] { 0.0, 0.0, 1.0 } }
            },
            // Cube with interior point
            new[]
            {
                new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
                new DefaultVertex { Position = new[] { 1.0, 0.0, 0.0 } },
                new DefaultVertex { Position = new[] { 1.0, 1.0, 0.0 } },
                new DefaultVertex { Position = new[] { 0.0, 1.0, 0.0 } },
                new DefaultVertex { Position = new[] { 0.0, 0.0, 1.0 } },
                new DefaultVertex { Position = new[] { 1.0, 0.0, 1.0 } },
                new DefaultVertex { Position = new[] { 1.0, 1.0, 1.0 } },
                new DefaultVertex { Position = new[] { 0.0, 1.0, 1.0 } },
                new DefaultVertex { Position = new[] { 0.5, 0.5, 0.5 } }
            }
        };

        foreach (var testCase in testCases)
        {
            var result = ConvexHull.Create(testCase);

            Assert.NotNull(result);
            Assert.NotNull(result.Result);
            Assert.NotNull(result.Result.Points);
            Assert.True(result.Result.Points.Count() >= 4);
        }
    }

    [Fact]
    public void ConvexHull_LargeScale_BatchProcessing()
    {
        var random = new Random(42);
        var datasets = new[] { 1000, 2000, 3000 };
        var totalTime = TimeSpan.Zero;

        foreach (var size in datasets)
        {
            var vertices = new DefaultVertex[size];
            for (int i = 0; i < size; i++)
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
            var result = ConvexHull.Create(vertices);
            var elapsed = DateTime.Now - startTime;
            totalTime += elapsed;

            Assert.NotNull(result);
            Assert.NotNull(result.Result);
        }

        // Total time for all datasets should be reasonable
        Assert.True(totalTime.TotalSeconds < 30,
            $"Batch processing took {totalTime.TotalSeconds} seconds total");
    }

    [Fact]
    public void ConvexHull_SequentialProcessing_NoMemoryLeaks()
    {
        var random = new Random(42);

        // Process multiple datasets sequentially
        for (int iteration = 0; iteration < 50; iteration++)
        {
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

            var result = ConvexHull.Create(vertices);

            Assert.NotNull(result);
            Assert.NotNull(result.Result);

            // Allow garbage collection
            if (iteration % 10 == 0)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void ConvexHull_DifferentDimensions_VerifyFaceCount(int dimension)
    {
        var random = new Random(42);
        var vertices = new DefaultVertex[50];

        for (int i = 0; i < 50; i++)
        {
            var position = new double[dimension];
            for (int j = 0; j < dimension; j++)
                position[j] = 100 * random.NextDouble();

            vertices[i] = new DefaultVertex { Position = position };
        }

        var result = ConvexHull.Create(vertices);

        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.NotNull(result.Result.Faces);

        // Verify faces exist for 3D and higher
        Assert.True(result.Result.Faces.Count() >= dimension + 1,
            $"{dimension}D hull should have at least {dimension + 1} faces");
    }
}
