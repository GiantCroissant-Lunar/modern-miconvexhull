# Modern MIConvexHull

[![NuGet](https://img.shields.io/nuget/v/Plate.ModernMIConvexHull.svg)](https://www.nuget.org/packages/Plate.ModernMIConvexHull)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Plate.ModernMIConvexHull.svg)](https://www.nuget.org/packages/Plate.ModernMIConvexHull)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.1-blue.svg)](https://dotnet.microsoft.com/)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![Build Status](https://img.shields.io/github/actions/workflow/status/phaetto/modern-miconvexhull/build.yml?branch=main)](https://github.com/phaetto/modern-miconvexhull/actions)

A modernized version of the [MIConvexHull](https://github.com/DesignEngrLab/MIConvexHull) library for .NET Standard 2.1+ and .NET 8.0+.

## About

This project is a **modernization** of the excellent [MIConvexHull](https://github.com/DesignEngrLab/MIConvexHull) library originally created by [David Sehnal](https://github.com/dsehnal) and [Matthew Campbell](https://github.com/mdcampbell). The original library provides fast and efficient convex hull algorithms for 2D, 3D, and higher dimensions.

Modern MIConvexHull brings the same powerful algorithms to modern .NET environments with:

- Multi-targeting support (.NET Standard 2.1, .NET 8.0)
- Nullable reference type annotations
- Modern C# language features
- Improved code maintainability

## Features

- **Convex Hull Computation**: Efficiently compute convex hulls in any dimension
- **Delaunay Triangulation**: Generate Delaunay triangulations for point sets
- **Voronoi Mesh Generation**: Create Voronoi diagrams and meshes
- **High Performance**: Optimized algorithms for large-scale computations
- **Multi-dimensional Support**: Works with 2D, 3D, and higher dimensional spaces
- **Cross-platform**: Runs on Windows, Linux, and macOS

## Installation

Install via NuGet Package Manager:

```bash
dotnet add package Plate.ModernMIConvexHull
```

Or via Package Manager Console:

```powershell
Install-Package Plate.ModernMIConvexHull
```

## Quick Start

### 3D Convex Hull

```csharp
using MIConvexHull;

// Define your vertex class
public class Vertex3D : IVertex
{
    public double[] Position { get; set; }

    public Vertex3D(double x, double y, double z)
    {
        Position = new[] { x, y, z };
    }
}

// Create a list of vertices
var vertices = new List<Vertex3D>
{
    new Vertex3D(0, 0, 0),
    new Vertex3D(1, 0, 0),
    new Vertex3D(0, 1, 0),
    new Vertex3D(0, 0, 1),
    new Vertex3D(1, 1, 1)
};

// Compute convex hull
var result = ConvexHull.Create(vertices);

if (result.Outcome == ConvexHullCreationResultOutcome.Success)
{
    foreach (var face in result.Result.Faces)
    {
        Console.WriteLine($"Face with {face.Vertices.Length} vertices");
    }
}
```

### 2D Convex Hull

```csharp
using MIConvexHull;

public class Vertex2D : IVertex2D
{
    public double X { get; set; }
    public double Y { get; set; }

    public Vertex2D(double x, double y)
    {
        X = x;
        Y = y;
    }
}

var points = new List<Vertex2D>
{
    new Vertex2D(0, 0),
    new Vertex2D(1, 0),
    new Vertex2D(0.5, 1),
    new Vertex2D(0.5, 0.5)
};

var result = ConvexHull.Create2D(points);
```

### Delaunay Triangulation

```csharp
using MIConvexHull;

var result = Triangulation.CreateDelaunay<Vertex3D>(vertices);

if (result.Outcome == ConvexHullCreationResultOutcome.Success)
{
    foreach (var cell in result.Result.Cells)
    {
        // Process triangulation cells
    }
}
```

## Project Structure

```
modern-miconvexhull/
├── dotnet/
│   └── framework/
│       ├── src/
│       │   ├── Plate.ModernMIConvexHull/          # Main library
│       │   └── Plate.ModernMIConvexHull.Satsuma/  # Integration with Modern Satsuma
│       ├── tests/
│       │   ├── Plate.ModernMIConvexHull.Tests/
│       │   └── Plate.ModernMIConvexHull.Satsuma.Tests/
│       └── benchmarks/
│           └── Plate.ModernMIConvexHull.Benchmarks/
├── docs/              # Documentation
└── ref-projects/      # Reference to original MIConvexHull
```

## Building from Source

### Prerequisites

- .NET SDK 8.0 or later

### Build Steps

```bash
# Clone the repository
git clone https://github.com/phaetto/modern-miconvexhull.git
cd modern-miconvexhull

# Restore and build
dotnet build dotnet/framework/Plate.ModernMIConvexHull.sln

# Run tests
dotnet test dotnet/framework/Plate.ModernMIConvexHull.sln

# Run benchmarks (optional)
dotnet run --project dotnet/framework/benchmarks/Plate.ModernMIConvexHull.Benchmarks -c Release
```

## Performance

Modern MIConvexHull maintains the high-performance characteristics of the original library. Benchmarks are available in the `benchmarks` directory.

## Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

This is the same license as the [original MIConvexHull project](https://github.com/DesignEngrLab/MIConvexHull).

## Acknowledgments

This library is a modernized version of [MIConvexHull](https://github.com/DesignEngrLab/MIConvexHull). We are grateful to the original authors for their excellent work:

- **David Sehnal** - Original author
- **Matthew Campbell** - Original author

## Related Projects

- [Modern Satsuma](https://github.com/GiantCroissant-Lunar/modern-satsuma) - A modernized graph library used by `Plate.ModernMIConvexHull.Satsuma`

## Links

- [Original MIConvexHull Repository](https://github.com/DesignEngrLab/MIConvexHull)
- [Original MIConvexHull Documentation](https://designengrlab.github.io/MIConvexHull/)
- [NuGet Package](https://www.nuget.org/packages/Plate.ModernMIConvexHull)
- [Report Issues](https://github.com/phaetto/modern-miconvexhull/issues)
