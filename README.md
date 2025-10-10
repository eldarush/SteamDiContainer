# Steam DI Container

A custom dependency injection container implementation in C# with support for Singleton, Transient, and Scoped lifetimes, assembly loading, async resolution, and scoped contexts.

## How to Run the Program

### Prerequisites
- .NET 8.0 SDK

### Running the Application
```bash
dotnet run --project SteamDiContainer
```

### Running Tests
```bash
dotnet test
```

## How the DI Container Works

The container implements a full-featured dependency injection system with three service lifetimes:

### Service Lifetimes

1. **Singleton**: One instance shared across the entire application
2. **Transient**: New instance created every time
3. **Scoped**: One instance per scope

### Core Features

**Registration**
```csharp
var container = new Container();

// Register with interface
container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);

// Register with factory
container.Register<ILogger>(c => new ConsoleLogger(), ServiceLifetime.Singleton);

// Register concrete type
container.Register<MathTool>(ServiceLifetime.Transient);
```

**Resolution**
```csharp
// Synchronous
var logger = container.Resolve<ILogger>();

// Asynchronous
var logger = await container.ResolveAsync<ILogger>();

// Scoped
using (var scope = container.CreateScope())
{
    var service = scope.ServiceProvider.Resolve<IScopedService>();
}
```

**Advanced Features**
- **Constructor Injection**: Automatically resolves constructor dependencies
- **Lazy<T> Support**: Deferred service creation
- **Circular Dependency Detection**: Prevents infinite loops
- **Assembly Loading**: Dynamic tool discovery from assemblies
- **Scoped Contexts**: Each tool executes in its own scope

## Example Usage

### Basic Setup
```csharp
// Create container
var container = new Container();

// Register services
container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>(ServiceLifetime.Singleton);

// Register tools - discovered via assembly loading
var toolRunner = new ToolRunner(container, logger);

// Run the application
toolRunner.Run();
```

### Scoped Service Example
```csharp
// Register scoped service
container.Register<IDatabase, Database>(ServiceLifetime.Scoped);

// Use within scope - instance shared within scope
using (var scope = container.CreateScope())
{
    var db1 = scope.ServiceProvider.Resolve<IDatabase>();
    var db2 = scope.ServiceProvider.Resolve<IDatabase>();
    // db1 and db2 are the same instance
}

// New scope gets new instance
using (var scope = container.CreateScope())
{
    var db3 = scope.ServiceProvider.Resolve<IDatabase>();
    // db3 is a different instance
}
```

### Async Resolution
```csharp
// Async service resolution
var logger = await container.ResolveAsync<ILogger>();

// Tools execute asynchronously in scoped contexts
await ExecuteToolInScopeAsync("MathTool");
```

### Available Tools
- **HelloWorldTool**: Basic demonstration
- **MathTool**: Mathematical expression evaluator (supports complex expressions like `2 + 3 * sqrt(16)`)
- **FileStatsTool**: File analysis utility
- **WeatherTool**: Weather information with API integration