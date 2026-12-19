# migApp.Shared

Shared building blocks and cross-cutting components for the **MigApp** ecosystem, built with **.NET 10**.

`migApp.Shared` provides reusable abstractions and implementations used across MigApp microservices. It helps keep common application, domain, infrastructure, and observability concerns consistent without duplicating code between services.

[![Shared Library CI](https://github.com/Fode-afk/migApp.Shared/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Fode-afk/migApp.Shared/actions/workflows/ci.yml)

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Usage](#usage)
  - [Adding a Project Reference](#adding-a-project-reference)
  - [Result Pattern](#result-pattern)
  - [Domain Primitives](#domain-primitives)
  - [gRPC Error Handling](#grpc-error-handling)
  - [Application Behaviors](#application-behaviors)
  - [Logging](#logging)
- [Build](#build)
- [Related Projects](#related-projects)
- [Project Resources](#project-resources)
- [License](#license)

## Overview

The library centralizes reusable components shared by MigApp services, including:

- Common result and error handling.
- Domain-driven design building blocks.
- Application messaging abstractions and MediatR pipeline behaviors.
- gRPC error mapping and exception handling.
- Shared integration event definitions.
- Logging and handler telemetry.
- FusionCache serialization support.

The goal is to reduce duplication and establish consistent patterns across the application while keeping service-specific business logic inside individual services.

## Features

### Result Pattern

A lightweight `Result` and `Result<T>` implementation for explicit success and failure handling.

- Typed and non-typed results.
- Structured errors with error codes, messages, types, and metadata.
- Common error categories such as `NotFound`, `InvalidArgument`, `AlreadyExists`, `Unavailable`, and `Internal`.
- Support for validation failures and associated metadata.

### Domain Primitives

Reusable building blocks for domain modeling:

- `Entity` — identity-based equality.
- `AggregateRoot` — aggregate root with domain event collection.
- `ValueObject` — value-based equality.
- `IDomainEvent` — domain event abstraction.
- Pre-commit and post-commit domain event handler interfaces.
- Versioning abstraction through `IVersioned`.

The library also provides domain value objects such as `Money`, `Currency`, `Market`, and `Quantity`.

### Application Messaging

Shared abstractions for application requests:

- Commands.
- Queries.
- Integration commands.
- Handler abstractions.

MediatR pipeline behaviors include:

- `TracingBehaviour` — creates activities and records handler metrics.
- `ValidationBehavior` — executes FluentValidation validators and converts validation failures into the shared Result pattern.

### gRPC Support

Common gRPC infrastructure for services using the Result pattern:

- `GrpcResultExtensions` — converts failed results into `RpcException`.
- Maps shared error types to gRPC status codes.
- Adds structured error metadata, including error codes and validation details.
- `GrpcExceptionInterceptor` — handles unexpected exceptions and request cancellation.

### Messaging

Shared messaging components include:

- Integration event definitions grouped by business area.
- RabbitMQ configuration options through `RabbitMqOptions`.

### Caching

`JsonFusionCacheSerializer` provides JSON serialization and deserialization for FusionCache using `System.Text.Json`.

### Logging and Observability

Common observability components include:

- `UseMigAppSerilog` — configures Serilog with application-wide enrichers and structured JSON console output.
- Optional OpenTelemetry log export.
- `HandlerMetrics` — records handler execution duration and error counts.
- `HandlerTelemetry` — provides the shared activity source for handler tracing.

## Technology Stack

| Technology | Purpose |
|---|---|
| .NET 10 | Target framework |
| C# | Primary language |
| MediatR | Application messaging and pipeline behaviors |
| FluentValidation | Request validation |
| gRPC | RPC error handling |
| Polly | Resilience capabilities |
| Serilog | Structured logging |
| OpenTelemetry | Observability and telemetry export |
| StackExchange.Redis | Redis integration |
| FusionCache | Caching serialization |

## Project Structure

```text
migApp.Shared/
│
├── Application/
│   └── Messaging/
│
├── Behaviours/
│   ├── TracingBehaviour.cs
│   └── ValidationBehavior.cs
│
├── Caching/
│   └── JsonFusionCacheSerializer.cs
│
├── Domain/
│   ├── Errors/
│   ├── Exceptions/
│   ├── Extensions/
│   ├── Primitives/
│   ├── Specifications/
│   └── ValueObjects/
│
├── Dtos/
│
├── Enums/
│
├── Grpc/
│   ├── GrpcExceptionInterceptor.cs
│   └── GrpcResultExtensions.cs
│
├── Logging/
│   └── SerilogExtensions.cs
│
├── Messaging/
│   ├── IntegrationEvents/
│   └── RabbitMqOptions.cs
│
├── Results/
│
├── Telemetry/
│
├── Validation/
│
├── migApp.Shared.csproj
└── migApp.Shared.sln
```

## Usage

### Adding a Project Reference

Currently, the library is consumed directly through a project reference rather than a published NuGet package.

Add a reference to `migApp.Shared.csproj` in the consuming service:

```xml
<ItemGroup>
    <ProjectReference Include="..\path\to\migApp.Shared\migApp.Shared.csproj" />
</ItemGroup>
```

Adjust the relative path according to your repository layout.

### Result Pattern

Use `Result<T>` to return either a successful value or a structured error:

```csharp
using migApp.Shared.Results;

public Result<Product> GetProduct(Guid productId)
{
    var product = repository.GetById(productId);

    if (product is null)
    {
        return Error.NotFound(
            "Product.NotFound",
            "The requested product was not found.");
    }

    return Result<Product>.Ok(product);
}
```

A caller can inspect the result:

```csharp
var result = GetProduct(productId);

if (result.IsFailure)
{
    logger.LogWarning(
        "Operation failed: {ErrorCode}",
        result.Error.Code);

    return;
}

var product = result.Value;
```

### Domain Primitives

Domain entities can inherit from the shared `Entity` or `AggregateRoot` abstractions:

```csharp
using migApp.Shared.Domain.Primitives;

public sealed class Order(Guid id) : AggregateRoot(id)
{
    public void Complete()
    {
        RaiseDomainEvent(new OrderCompletedDomainEvent(Id));
    }
}
```

Value objects can use the provided base class or C# record types, depending on the modeling requirements.

### gRPC Error Handling

Convert a failed Result into a gRPC exception using `ThrowIfFailure()`:

```csharp
using migApp.Shared.Grpc;

var result = await sender.Send(command, cancellationToken);

result.ThrowIfFailure();
```

For results containing a value:

```csharp
var result = await sender.Send(query, cancellationToken);

var response = result.ThrowIfFailure();
```

The extension maps the shared error type to an appropriate gRPC status code and attaches structured metadata.

### Application Behaviors

The library provides reusable MediatR pipeline behaviors.

`ValidationBehavior` runs registered FluentValidation validators and returns a validation failure through the Result pattern.

`TracingBehaviour` creates activities for handlers and records execution duration and unexpected errors through the shared telemetry abstractions.

Register and order pipeline behaviors in the consuming application's dependency injection configuration according to its required execution flow.

### Logging

Configure the shared Serilog setup on the host builder:

```csharp
using migApp.Shared.Logging;

Host.CreateDefaultBuilder(args)
    .UseMigAppSerilog("CatalogService");
```

The extension configures structured JSON console logging, enriches events with service and environment information, and optionally exports logs through OTLP.

When OTLP export is enabled, configure the endpoint using the `Otlp:Endpoint` setting.

## Build

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git

### Clone the repository

```bash
git clone https://github.com/Fode-afk/migApp.Shared.git
cd migApp.Shared
```

### Restore dependencies

```bash
dotnet restore migApp.Shared.sln
```

### Build

```bash
dotnet build migApp.Shared.sln --configuration Release --no-restore
```

## Related Projects

- [migApp.Contracts](https://github.com/Fode-afk/migApp.Contracts) — shared API contracts, including Protocol Buffers definitions for gRPC services.
- [CartService](https://github.com/Fode-afk/CartService) — shopping cart microservice for the MigApp marketplace.

## Project Resources

- [Contributing Guidelines](CONTRIBUTING.md) — guidelines for contributing to the project.
- [Security Policy](SECURITY.md) — instructions for reporting security vulnerabilities.
- [Code Owners](.github/CODEOWNERS) — repository ownership configuration.
- [Issue Templates](.github/ISSUE_TEMPLATE/) — templates for bug reports and feature requests.
- [Pull Request Template](.github/PULL_REQUEST_TEMPLATE.md) — guidelines for submitting pull requests.

## License

This project is licensed under the [MIT License](LICENSE).
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

Part of the **MigApp** microservices ecosystem.
