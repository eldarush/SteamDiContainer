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

The container implements a full-featured dependency injection system with three service lifetimes. Each lifetime determines how instances of a service are created and shared throughout the application lifecycle.

### Service Lifetimes Explained

#### 1. Transient Lifetime
Transient services are created each time they are requested from the container. This means every time you resolve a transient service, you get a new instance.

**Characteristics:**
- New instance created on every resolution
- Ideal for lightweight, stateless services
- No shared state between consumers

**Usage Example:**
```csharp
// Registration
container.Register<IMathService, MathService>(ServiceLifetime.Transient);

// Each resolution creates a new instance
var service1 = container.Resolve<IMathService>();
var service2 = container.Resolve<IMathService>();
// service1 and service2 are different instances
```

#### 2. Singleton Lifetime
Singleton services are created once and the same instance is shared throughout the application's lifetime. The instance is created on first request and reused for all subsequent requests.

**Characteristics:**
- Single instance shared across entire application
- Thread-safe through locking mechanism
- Ideal for expensive-to-create services or services that maintain state

**Usage Example:**
```csharp
// Registration
container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);

// Same instance returned every time
var logger1 = container.Resolve<ILogger>();
var logger2 = container.Resolve<ILogger>();
// logger1 and logger2 are the same instance
```

#### 3. Scoped Lifetime
Scoped services are created once per scope. Within a single scope, the same instance is returned for multiple requests, but different scopes get different instances.

**Characteristics:**
- One instance per scope
- Cannot be resolved outside of a scope (throws exception)
- Automatically disposed when scope is disposed
- Ideal for unit of work patterns or per-request services

**Usage Example:**
```csharp
// Registration
container.Register<IDatabaseContext, DatabaseContext>(ServiceLifetime.Scoped);

// Using scoped services requires a scope
using (var scope = container.CreateScope())
{
    // Same instance within the scope
    var db1 = scope.ServiceProvider.Resolve<IDatabaseContext>();
    var db2 = scope.ServiceProvider.Resolve<IDatabaseContext>();
    // db1 and db2 are the same instance
}

// New scope gets new instance
using (var scope2 = container.CreateScope())
{
    var db3 = scope2.ServiceProvider.Resolve<IDatabaseContext>();
    // db3 is a different instance from db1/db2
}
```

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

## Implementation Details

### Container Architecture
The DI container is built around several core components:
1. **Container**: The main orchestrator that manages service registration and resolution
2. **ServiceDescriptor**: Describes how a service should be created and its lifetime
3. **ServiceScope**: Manages scoped instances and ensures proper disposal
4. **ServiceLifetime**: Enum defining the three service lifetimes

### Instance Management

#### Transient Services
Transient services are created fresh each time they are requested. The container calls `CreateInstanceInternal` for each resolution request, which either uses a factory function or reflection to create a new instance.

#### Singleton Services
Singleton services are managed through a thread-safe pattern:
1. First request creates the instance inside a lock
2. Subsequent requests return the cached instance
3. The instance is stored in the `SingletonInstance` property of the ServiceDescriptor

#### Scoped Services
Scoped services are managed per scope using:
1. `ServiceScope` class that maintains a dictionary of scoped instances
2. `AsyncLocal` to track the current scope across async operations
3. Proper disposal of scoped instances when the scope is disposed

### Thread Safety
The container implements thread safety for different lifetime types:
- **Singleton**: Uses `lock` statement to ensure only one instance is created
- **Scoped**: Uses `ConcurrentDictionary` for thread-safe instance management within scopes
- **Transient**: Naturally thread-safe as each resolution creates a new instance

### Circular Dependency Detection
The container prevents circular dependencies using a resolution stack:
1. Each type being resolved is added to a thread-local stack
2. Before resolving a type, the container checks if it's already in the stack
3. If found, a `CircularDependencyException` is thrown with the dependency chain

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