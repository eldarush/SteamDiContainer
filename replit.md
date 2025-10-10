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
├── Services/                   # Application services
├── Tools/                      # Modular tool implementations
├── Exceptions/                 # Custom exceptions
└── Program.cs                  # Entry point

SteamDiContainer.Tests/         # Comprehensive test suite
├── Unit/                       # Unit tests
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
To run the comprehensive test suite:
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

## Known Notes
- NCalc-Edge package shows NU1701 warnings (built for older .NET Framework) but is compatible with .NET 8.0
- Application is fully interactive and requires console input
- Weather tool may use mock data if API keys are not configured

## Features Demonstrated
- Custom Dependency Injection Container
- SOLID Principles (all 5)
- Multiple Design Patterns (Factory, Strategy, Adapter, etc.)
- Service Lifetimes (Singleton, Transient)
- Lazy initialization support
- Circular dependency detection
- Real API integration with fallbacks
- Mathematical expression evaluation
- Comprehensive testing strategy

## Last Updated
October 10, 2025 - Initial Replit setup completed
