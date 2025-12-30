# Contributing to Modern MIConvexHull

Thank you for your interest in contributing to Modern MIConvexHull! We welcome contributions from the community.

## How to Contribute

### Reporting Bugs

If you find a bug, please create an issue on GitHub with:
- A clear description of the problem
- Steps to reproduce the issue
- Expected vs actual behavior
- Your environment (.NET version, OS, etc.)
- Sample code if applicable

### Suggesting Features

Feature requests are welcome! Please create an issue describing:
- The feature you'd like to see
- Your use case
- Why it would be valuable to the project

### Pull Requests

We actively welcome pull requests! Here's how to get started:

1. **Fork the repository** and create your branch from `main`
2. **Make your changes** following our coding standards
3. **Add tests** for any new functionality
4. **Ensure all tests pass** by running `dotnet test`
5. **Update documentation** if needed
6. **Submit a pull request**

### Development Setup

```bash
# Clone your fork
git clone https://github.com/YOUR_USERNAME/modern-miconvexhull.git
cd modern-miconvexhull

# Restore dependencies
dotnet restore dotnet/framework/Plate.ModernMIConvexHull.sln

# Build the solution
dotnet build dotnet/framework/Plate.ModernMIConvexHull.sln

# Run tests
dotnet test dotnet/framework/Plate.ModernMIConvexHull.sln
```

### Coding Standards

- Follow the existing code style (see `.editorconfig`)
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and concise
- Write unit tests for new functionality

### Commit Messages

- Use clear, descriptive commit messages
- Start with a verb in the imperative mood (e.g., "Add", "Fix", "Update")
- Keep the first line under 50 characters
- Add more detailed explanation in the body if needed

Example:
```
Add support for 4D convex hulls

Implement algorithm extension to handle 4-dimensional point sets.
Includes comprehensive test coverage and benchmark comparisons.
```

### Testing

- All new code should have corresponding unit tests
- Tests should be clear and focused on a single behavior
- Use descriptive test names that explain what is being tested
- Ensure all tests pass before submitting a PR

### Performance Considerations

Modern MIConvexHull is designed for high performance:
- Be mindful of algorithmic complexity
- Avoid unnecessary allocations
- Consider benchmark testing for performance-critical changes
- Use the existing benchmark suite to verify performance

### Code Review Process

1. Maintainers will review your PR
2. Address any feedback or requested changes
3. Once approved, a maintainer will merge your PR

## Questions?

If you have questions about contributing, feel free to:
- Open an issue for discussion
- Reach out to the maintainers

Thank you for contributing to Modern MIConvexHull!
