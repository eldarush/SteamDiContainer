# Steam DI Container - Replit Setup

## Project Overview
A comprehensive C# .NET 8.0 console application demonstrating a custom dependency injection (DI) container implementation with SOLID principles, design patterns, and modular tool system.

## Project Type
- **Language**: C# .NET 8.0
- **Application Type**: Console Application (Interactive)
- **Architecture**: Custom Dependency Injection Container with Modular Tools

## Project Structure
```
SteamDiContainer/               # Main application
├── DependencyInjection/        # Core DI Container implementation
│   ├── Container.cs            # Main DI container
│   ├── IContainer.cs           # Container interface
│   ├── ServiceDescriptor.cs    # Service metadata
│   ├── ServiceLifetime.cs      # Lifetime enumeration (Singleton, Transient, Scoped)
│   ├── IServiceScope.cs        # Scope interface
│   └── ServiceScope.cs         # Scoped context implementation
├── Services/                   # Application services
├── Tools/                      # Modular tool implementations
│   ├── ToolLoader.cs           # Assembly-based tool discovery
│   └── ToolRunner.cs           # Tool orchestration with scoped contexts
├── Exceptions/                 # Custom exceptions
└── Program.cs                  # Entry point

SteamDiContainer.Tests/         # Comprehensive test suite (76 tests)
├── Unit/                       # Unit tests (including scoped services)
├── Integration/                # Integration tests
└── Performance/                # Performance tests
```

## Dependencies
- **.NET 8.0 SDK**: Installed via Replit modules
- **NCalc-Edge 1.5.0**: Mathematical expression evaluation library
- **NUnit 3.14.0**: Testing framework (test project only)

## Running the Application

### Main Application
The console app runs interactively and provides:
- DI Container feature demonstrations
- Modular tool system with multiple tools:
  - HelloWorldTool
  - MathTool (with advanced expression evaluation)
  - FileStatsTool
  - WeatherTool (with API integration)

The workflow is configured to run: `dotnet run --project SteamDiContainer`

### Running Tests
To run the comprehensive test suite (76 tests):
```bash
dotnet test
```

To run specific test categories:
```bash
# Unit tests only
dotnet test --filter "FullyQualifiedName~Unit"

# Integration tests
dotnet test --filter "FullyQualifiedName~Integration"

# Performance tests
dotnet test --filter "FullyQualifiedName~Performance"
```

## Build Information
- Build command: `dotnet build`
- Run command: `dotnet run --project SteamDiContainer`
- Test command: `dotnet test`

## Features Demonstrated

### Core DI Container Features
- **Service Lifetimes**: Singleton, Transient, and Scoped
- **Scoped Contexts**: Proper scope management with parent scope restoration
- **Async Support**: Async service resolution (`ResolveAsync<T>()`)
- **Assembly Loading**: Dynamic tool discovery from assemblies
- **Constructor Injection**: Automatic dependency resolution
- **Lazy Initialization**: `Lazy<T>` support
- **Circular Dependency Detection**: Prevents infinite loops
- **Nested Scopes**: Support for nested scope hierarchies

### Advanced Features
- **SOLID Principles**: All 5 principles demonstrated
- **Design Patterns**: Factory, Strategy, Adapter, Template Method, Observer
- **Real API Integration**: Weather data with graceful fallbacks
- **Mathematical Expression Evaluation**: NCalc integration
- **Comprehensive Testing**: 76 tests with 100% pass rate

### Tool Execution
- Each tool executes in its own scoped context
- Async execution support
- Automatic resource cleanup after tool completion

## Known Notes
- NCalc-Edge package shows NU1701 warnings (built for older .NET Framework) but is fully compatible with .NET 8.0
- Application is fully interactive and requires console input
- Weather tool may use mock data if API keys are not configured
- Scoped services throw `InvalidOperationException` when resolved outside a scope

## Last Updated
October 10, 2025 - Enhanced with scoped lifetimes, async support, assembly loading, and scoped contexts
