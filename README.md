# Modern MIConvexHull

[![NuGet](https://img.shields.io/nuget/v/Plate.ModernMIConvexHull.svg)](https://www.nuget.org/packages/Plate.ModernMIConvexHull)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Plate.ModernMIConvexHull.svg)](https://www.nuget.org/packages/Plate.ModernMIConvexHull)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET%20Standard-2.1-blue.svg)](https://dotnet.microsoft.com/)
[![Build Status](https://img.shields.io/github/actions/workflow/status/plate-framework/modern-miconvexhull/build.yml?branch=main)](https://github.com/plate-framework/modern-miconvexhull/actions)

A modernized version of the MIConvexHull library for .NET Standard 2.1+. This library provides efficient algorithms for computational geometry operations including convex hull computation, Delaunay triangulation, and Voronoi mesh generation in 2D, 3D, and higher dimensions.

## Overview

Modern MIConvexHull is a high-performance computational geometry library that brings the powerful MIConvexHull algorithms to modern .NET environments. The library has been updated to support .NET Standard 2.1+ with nullable reference types, improved performance, and enhanced maintainability.

## Features

- **Convex Hull Computation**: Efficiently compute convex hulls in any dimension
- **Delaunay Triangulation**: Generate Delaunay triangulations for point sets
- **Voronoi Mesh Generation**: Create Voronoi diagrams and meshes
- **High Performance**: Optimized algorithms for large-scale computations
- **Multi-dimensional Support**: Works with 2D, 3D, and higher dimensional spaces
- **.NET Standard 2.1+**: Compatible with modern .NET platforms
- **Nullable Reference Types**: Full nullable annotation support
- **Well-tested**: Comprehensive test suite with extensive coverage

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

```csharp
using Plate.ModernMIConvexHull;

// Define your vertex class
public class Vertex : IVertex
{
    public double[] Position { get; set; }

    public Vertex(double x, double y, double z)
    {
        Position = new[] { x, y, z };
    }
}

// Create a list of vertices
var vertices = new List<Vertex>
{
    new Vertex(0, 0, 0),
    new Vertex(1, 0, 0),
    new Vertex(0, 1, 0),
    new Vertex(0, 0, 1),
    new Vertex(1, 1, 1)
};

// Compute convex hull
var hull = ConvexHull.Create(vertices);

// Access the result
foreach (var face in hull.Faces)
{
    Console.WriteLine($"Face vertices: {face.Vertices.Count}");
}
```

## Project Structure

```
dotnet/
├── framework/
│   ├── src/
│   │   ├── Plate.ModernMIConvexHull/          # Main library
│   │   └── Plate.ModernMIConvexHull.Satsuma/  # Satsuma integration
│   ├── tests/
│   │   ├── Plate.ModernMIConvexHull.Tests/
│   │   └── Plate.ModernMIConvexHull.Satsuma.Tests/
│   └── benchmarks/
│       └── Plate.ModernMIConvexHull.Benchmarks/
docs/          # Documentation files
build/         # Build scripts and configuration
```

## Building from Source

### Prerequisites

- .NET SDK 8.0 or later
- Visual Studio 2022, Visual Studio Code, or JetBrains Rider (optional)

### Build Steps

```bash
# Clone the repository
git clone https://github.com/plate-framework/modern-miconvexhull.git
cd modern-miconvexhull

# Restore dependencies
dotnet restore dotnet/framework/Plate.ModernMIConvexHull.sln

# Build the solution
dotnet build dotnet/framework/Plate.ModernMIConvexHull.sln

# Run tests
dotnet test dotnet/framework/Plate.ModernMIConvexHull.sln

# Run benchmarks (optional)
dotnet run --project dotnet/framework/benchmarks/Plate.ModernMIConvexHull.Benchmarks/Plate.ModernMIConvexHull.Benchmarks.csproj -c Release
```

## Documentation

For detailed documentation, examples, and API reference, please visit the [docs](./docs) directory.

## Performance

Modern MIConvexHull is designed for high-performance computational geometry operations. Check out the benchmarks in the `benchmarks` directory to see performance comparisons and optimization techniques.

## Contributing

Contributions are welcome! Please feel free to submit issues, feature requests, or pull requests.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

This library is a modernized version of the original MIConvexHull library by David Sehnal and Matt Campbell. We are grateful for their excellent work in computational geometry.

## Credits

- **Original Authors**: David Sehnal and Matt Campbell
- **Modernization**: Plate Framework Team
- **Maintainer**: Winged Bean Team

## Links

- [GitHub Repository](https://github.com/plate-framework/modern-miconvexhull)
- [NuGet Package](https://www.nuget.org/packages/Plate.ModernMIConvexHull)
- [Report Issues](https://github.com/plate-framework/modern-miconvexhull/issues)
