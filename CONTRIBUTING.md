# Contributing to migApp.Shared

Thank you for your interest in contributing to **migApp.Shared**!

This document describes the contribution workflow and guidelines for maintaining the shared library.

## Getting Started

1. Fork the repository or clone it locally.
2. Create a dedicated branch for your changes.
3. Make your changes following the existing project structure and coding conventions.
4. Build the solution to verify that everything compiles.
5. Open a Pull Request targeting the `main` branch.

## Development Environment

Before contributing, make sure you have:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git
- An IDE or editor with C# support (Visual Studio, Rider, or VS Code).

Clone the repository:

```bash
git clone https://github.com/Fode-afk/migApp.Shared.git
cd migApp.Shared
```

Restore dependencies:

```bash
dotnet restore migApp.Shared.sln
```

Build the solution:

```bash
dotnet build migApp.Shared.sln --configuration Release
```

## Branching Guidelines

Create a separate branch for each change.

Suggested branch naming conventions:

| Prefix | Purpose |
|---|---|
| `feature/` | New functionality |
| `fix/` | Bug fixes |
| `docs/` | Documentation changes |
| `refactor/` | Code improvements without behavior changes |
| `chore/` | Maintenance and configuration changes |

Examples:

```text
feature/add-domain-events
fix/result-error-mapping
docs/update-readme
refactor/grpc-error-handling
```

## Coding Guidelines

Please follow these principles when contributing:

- Follow the existing C# coding style and project conventions.
- Prefer clear, descriptive names for types, methods, and properties.
- Keep implementations focused and avoid unnecessary abstractions.
- Preserve backward compatibility whenever possible.
- Avoid introducing dependencies unless they provide clear value.
- Keep shared components generic and independent of service-specific business logic.
- Use nullable reference types and appropriate validation where applicable.
- Add or update XML documentation for public APIs when it improves clarity.

## Pull Request Guidelines

Before opening a Pull Request:

- Ensure the solution builds successfully.
- Review your changes for unnecessary files or unrelated modifications.
- Update documentation when public APIs or behavior change.
- Explain the purpose and motivation behind your changes.

A Pull Request should include:

- A clear and descriptive title.
- A summary of the changes.
- The reason for the changes.
- Any relevant implementation details or compatibility considerations.

All Pull Requests must target `main` and pass the required GitHub Actions checks before merging.

## Compatibility

Because this library is shared across multiple services, changes should be evaluated for their impact on existing consumers.

In particular:

- Avoid breaking public APIs without a clear reason.
- Consider all consuming services before changing shared abstractions.
- Document breaking changes explicitly.
- Prefer additive changes when possible.

## Questions and Issues

If you find a bug or have an idea for an improvement, please open an issue in the repository.

For security-related concerns, follow the instructions in [SECURITY.md](SECURITY.md).

Thank you for helping improve migApp.Shared!
