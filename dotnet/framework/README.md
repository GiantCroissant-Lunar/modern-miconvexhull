# Plate.ModernMIConvexHull

A modernized version of the [MIConvexHull](https://github.com/DesignEngrLab/MIConvexHull) library for .NET Standard 2.1+.

## Overview

MIConvexHull is a fast and efficient library for computing:
- **Convex Hulls** in 2D, 3D, and higher dimensions
- **Delaunay Triangulation**
- **Voronoi Meshes**

This modernized version maintains 100% API compatibility with the original library while leveraging modern C# features and development practices.

## Features

### Core Algorithms
- **N-Dimensional Convex Hull** - Compute convex hulls for point sets in any dimension (2D, 3D, 4D, and beyond)
- **Delaunay Triangulation** - Generate Delaunay triangulations for computational geometry applications
- **Voronoi Meshes** - Create Voronoi diagrams and meshes from point sets

### Modernization Improvements
- ✅ **Modern C# Syntax** - File-scoped namespaces, nullable reference types
- ✅ **Modern .NET** - Targets .NET Standard 2.1 (upgraded from netstandard1.0)
- ✅ **Comprehensive Tests** - 71 xUnit tests covering all major functionality
- ✅ **Performance Benchmarks** - BenchmarkDotNet suite for tracking performance
- ✅ **Centralized Package Management** - Using Directory.Packages.props
- ✅ **EditorConfig** - Consistent code formatting

## Installation

```bash
dotnet add package Plate.ModernMIConvexHull
```

Or add to your `.csproj`:

```xml
<PackageReference Include="Plate.ModernMIConvexHull" Version="1.0.0" />
```

## Quick Start

### 2D Convex Hull

```csharp
using MIConvexHull;

// Define your vertices
var vertices = new[]
{
    new DefaultVertex { Position = new[] { 0.0, 0.0 } },
    new DefaultVertex { Position = new[] { 1.0, 0.0 } },
    new DefaultVertex { Position = new[] { 0.5, 1.0 } },
    new DefaultVertex { Position = new[] { 0.5, 0.5 } }
};

// Compute the convex hull
var hull = ConvexHull.Create(vertices);

// Access the result
Console.WriteLine($"Hull has {hull.Points.Count()} vertices");
foreach (var face in hull.Faces)
{
    Console.WriteLine($"Face with {face.Vertices.Length} vertices");
}
```

### 3D Delaunay Triangulation

```csharp
using MIConvexHull;

// Define 3D vertices
var vertices = new[]
{
    new DefaultVertex { Position = new[] { 0.0, 0.0, 0.0 } },
    new DefaultVertex { Position = new[] { 1.0, 0.0, 0.0 } },
    new DefaultVertex { Position = new[] { 0.0, 1.0, 0.0 } },
    new DefaultVertex { Position = new[] { 0.0, 0.0, 1.0 } }
};

// Compute Delaunay triangulation
var triangulation = Triangulation.CreateDelaunay<DefaultVertex, DefaultTriangulationCell<DefaultVertex>>(vertices);

// Access cells
foreach (var cell in triangulation.Cells)
{
    Console.WriteLine($"Cell with {cell.Vertices.Length} vertices");
}
```

### Voronoi Mesh

```csharp
using MIConvexHull;

// Define vertices
var vertices = GenerateRandomVertices(100, dimension: 2);

// Compute Voronoi mesh
var voronoi = VoronoiMesh.Create<DefaultVertex, DefaultVoronoiCell<DefaultVertex>>(vertices);

// Access Voronoi cells and edges
foreach (var cell in voronoi.Vertices)
{
    Console.WriteLine($"Voronoi cell with {cell.Adjacency.Count()} neighbors");
}
```

## Building from Source

### Prerequisites
- .NET SDK 8.0 or later
- Any IDE that supports C# (Visual Studio, VS Code, Rider)

### Build

```bash
cd dotnet/framework
dotnet build Plate.ModernMIConvexHull.sln
```

### Run Tests

```bash
dotnet test Plate.ModernMIConvexHull.sln
```

All 71 tests should pass:
- 11 tests for 2D convex hulls
- 16 tests for 3D+ convex hulls
- 18 tests for Delaunay triangulation
- 16 tests for Voronoi meshes
- 10 tests for batch processing

### Run Benchmarks

```bash
cd benchmarks/Plate.ModernMIConvexHull.Benchmarks
dotnet run -c Release
```

Available benchmarks:
- **ConvexHullBenchmarks** - N-dimensional convex hull (2D-8D)
- **ConvexHull3DBenchmarks** - 3D with large point sets (1K-1M points)
- **DelaunayTriangulationBenchmarks** - N-dimensional Delaunay (4D-6D)
- **DelaunayTriangulation3DBenchmarks** - 3D Delaunay (1K-50K points)
- **VoronoiMeshBenchmarks** - Multi-dimensional Voronoi (2D-6D)

## Project Structure

```
dotnet/framework/
├── Plate.ModernMIConvexHull.sln          # Solution file
├── Directory.Packages.props               # Centralized package management
├── .editorconfig                          # Code style configuration
├── global.json                            # .NET SDK version
├── src/
│   └── Plate.ModernMIConvexHull/         # Main library
│       ├── ConvexHull/                    # Convex hull algorithm
│       ├── Triangulation/                 # Delaunay/Voronoi algorithms
│       └── *.cs                           # Public API
├── tests/
│   └── Plate.ModernMIConvexHull.Tests/   # xUnit tests (71 tests)
└── benchmarks/
    └── Plate.ModernMIConvexHull.Benchmarks/  # BenchmarkDotNet suite
```

## API Compatibility

This modernized version maintains **100% API compatibility** with the original MIConvexHull library:
- Namespace remains `MIConvexHull` (not `Plate.ModernMIConvexHull`)
- All public types, methods, and properties unchanged
- Drop-in replacement for existing code using MIConvexHull

## Performance

The library is optimized for:
- Large point sets (tested up to 1M points)
- High-dimensional data (tested up to 8D)
- Batch processing of multiple datasets

See the `benchmarks/` folder for detailed performance measurements.

## Credits

### Original Library
- **Authors**: David Sehnal, Matthew Campbell
- **Repository**: [DesignEngrLab/MIConvexHull](https://github.com/DesignEngrLab/MIConvexHull)
- **License**: MIT

### Modernization
- **Team**: Plate Framework Team / Winged Bean Team
- **Modernization Date**: 2024

## License

MIT License - see [LICENSE](../../LICENSE) for details

Copyright (c) 2024 Plate Framework Team
Original MIConvexHull library by David Sehnal and Matt Campbell

## Contributing

Contributions are welcome! Please:
1. Ensure all tests pass (`dotnet test`)
2. Follow the existing code style (enforced by `.editorconfig`)
3. Add tests for new features
4. Update documentation as needed

## Support

- **Issues**: Report bugs and request features via GitHub Issues
- **Documentation**: See the [original MIConvexHull documentation](https://designengrlab.github.io/MIConvexHull/)
- **Examples**: Check the `tests/` folder for comprehensive usage examples
