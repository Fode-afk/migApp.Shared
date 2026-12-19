# Contributing to migApp.Shared

Thank you for your interest in contributing to **migApp.Shared**!

This document describes the guidelines for proposing changes, reporting issues, and contributing code to the project.

## Getting Started

Before making changes:

1. Read the [README](README.md) to understand the project's purpose and structure.
2. Check existing [issues](https://github.com/Fode-afk/migApp.Shared/issues) to avoid duplicate work.
3. Fork the repository or create a branch from `main` if you have write access.

## Development Environment

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git
- An IDE or editor that supports C# development.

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

All changes must build successfully before a Pull Request is submitted.

## Branching

Create a separate branch for each change. Suggested naming conventions:

| Prefix | Purpose |
|---|---|
| `feature/` | New functionality |
| `fix/` | Bug fixes |
| `refactor/` | Code improvements without intended behavior changes |
| `docs/` | Documentation changes |
| `chore/` | Maintenance and configuration changes |

Examples:

```text
feature/add-domain-specification
fix/result-metadata-handling
refactor/grpc-error-mapping
docs/update-readme
```

Do not commit directly to `main`. Changes should be submitted through Pull Requests.

## Coding Guidelines

Please follow these general principles:

- Follow the existing code style and naming conventions.
- Prefer clear, maintainable, and straightforward implementations.
- Keep shared components generic and independent of service-specific business logic.
- Avoid introducing unnecessary dependencies.
- Use asynchronous APIs where appropriate.
- Preserve nullable reference type annotations and existing public API conventions.
- Keep changes focused on a single concern.

## Compatibility Considerations

Since `migApp.Shared` is consumed by multiple services, changes to shared components can affect several repositories.

When modifying existing functionality:

- Avoid breaking changes unless they are necessary.
- Consider the impact on existing consumers.
- Preserve existing public APIs whenever possible.
- Clearly document breaking changes in the Pull Request description.
- Prefer additive changes when they can achieve the intended result.

Changes to domain primitives, Result types, messaging abstractions, and gRPC error handling should receive particular attention because they may affect multiple services.

## Pull Request Process

1. Create a branch for your changes.
2. Implement the changes and build the solution.
3. Review your changes for unintended modifications.
4. Push your branch to GitHub.
5. Open a Pull Request targeting `main`.
6. Provide a clear description of the changes and their impact.

Every Pull Request should:

- Explain what was changed and why.
- Describe any relevant compatibility considerations.
- Reference related issues, if applicable.
- Include examples when introducing or changing public APIs.
- Pass the required GitHub Actions checks.

The `Build and validate shared library` workflow must pass before merging.

## Reporting Issues

If you find a bug or have a feature request, please open an issue in the repository:

https://github.com/Fode-afk/migApp.Shared/issues

Include enough information to understand the problem:

- A clear description of the issue.
- Steps to reproduce it, when applicable.
- Expected and actual behavior.
- Relevant code snippets or error messages.
- The affected .NET version.

## Questions and Discussions

For questions, suggestions, or discussions about the project, feel free to open an issue.

Thank you for helping improve **migApp.Shared**!
