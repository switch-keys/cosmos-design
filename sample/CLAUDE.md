# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is an ASP.NET Core Clean Architecture solution implementing Human Design calculations and astrological services. The project uses .NET 9.0 and follows Domain-Driven Design (DDD) principles with Clean Architecture patterns.

## Architecture

The solution follows Clean Architecture with three main projects:

- **hd.server.Core** - Domain layer containing entities, value objects, and business logic
- **hd.server.Infrastructure** - Infrastructure layer handling data access, external services, and I/O concerns  
- **hd.server.Web** - Presentation layer with FastEndpoints API endpoints

### Key Dependencies
- **FastEndpoints** - API endpoint framework (replacing traditional controllers)
- **Entity Framework Core** - Data access with SQLite/SQL Server support
- **MediatR** - CQRS pattern implementation
- **SwissEphNet** - Swiss Ephemeris astronomical calculations
- **Ardalis packages** - Clean Architecture supporting libraries (Result, Specification, SharedKernel)
- **Serilog** - Structured logging

## Common Development Commands

### Building and Running
```bash
# Build the solution
dotnet build

# Run the web application
dotnet run --project src/hd.server.Web

# Build with specific configuration
dotnet build --configuration Release
```

### Database Operations
```bash
# Create new migration from Web project directory
dotnet ef migrations add <MigrationName> -c AppDbContext -p ../hd.server.Infrastructure/hd.server.Infrastructure.csproj -s hd.server.Web.csproj -o Data/Migrations

# Update database
dotnet ef database update -c AppDbContext -p ../hd.server.Infrastructure/hd.server.Infrastructure.csproj -s hd.server.Web.csproj

# Drop database
dotnet ef database drop -c AppDbContext -p ../hd.server.Infrastructure/hd.server.Infrastructure.csproj -s hd.server.Web.csproj
```

### Testing
No test projects currently exist in the solution.

## Code Organization

### Core Project Structure
- `Models/HumanModel/` - Human Design domain entities (Human, Body, Channel, Center, etc.)
- `Models/NatalModel/` - Astrological entities (Planet, House, Sign, Location, etc.)
- `Models/.Common/` - Shared extensions and global utilities
- `Services/` - Domain service interfaces

### Key Domain Concepts
- **Human** - Main aggregate representing a Human Design chart
- **Body** - Represents conscious/unconscious/transit calculations
- **Channel** - Energy pathways between centers
- **Center** - Nine energy centers in Human Design
- **Ravechart** - Complete Human Design chart representation

### Infrastructure Project
- Uses Entity Framework Core with SQLite (default) and SQL Server support
- Database context: `AppDbContext`
- Follows repository pattern for data access
- Email services using MailKit

### Web Project
- Uses FastEndpoints instead of traditional controllers
- Swagger documentation enabled for development
- Serilog logging with console and file outputs
- HTTPS redirection and security headers configured

## Configuration

### Connection Strings
- `DefaultConnection` - SQL Server connection
- `SqliteConnection` - SQLite database (default: `database.sqlite`)

### Environment-Specific Behavior
- **Development**: Developer exception pages, service listing middleware, Swagger UI
- **Production**: HSTS, default exception handling

## Code Style

The project uses `.editorconfig` with these key conventions:
- 4-space indentation for C# files
- File-scoped namespaces (C# 10+)
- Private fields with underscore prefix
- Nullable reference types disabled (`<Nullable>disable</Nullable>`)
- Warnings treated as errors (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`)

## Startup and Dependency Injection

The application is configured in `Program.cs` with:
- FastEndpoints and Swagger registration
- MediatR setup with logging pipeline behavior
- Infrastructure services registration
- Database seeding on startup

## Domain Events and MediatR

The project uses MediatR for CQRS and domain event handling:
- Domain events are dispatched through `MediatRDomainEventDispatcher`
- Logging behavior is applied to all MediatR requests
- Assembly scanning includes the Core project for MediatR handlers