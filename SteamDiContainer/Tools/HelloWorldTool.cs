using SteamDiContainer.Services;

namespace SteamDiContainer.Tools;

/// <summary>
/// A simple tool that prints "Hello, World!" message
/// </summary>
public class HelloWorldTool : ITool
{
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of HelloWorldTool with logger dependency
    /// </summary>
    /// <param name="logger">The logger service</param>
    public HelloWorldTool(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets the name of the tool
    /// </summary>
    public string Name => "HelloWorldTool";

    /// <summary>
    /// Executes the HelloWorld logic
    /// </summary>
    public void Execute()
    {
        _logger.LogInfo($"[Lazy Init] Creating {Name}...");
        _logger.Log("Executing HelloWorld tool...");
        
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Hello, World!");
        Console.ResetColor();
        Console.WriteLine();
        
        _logger.Log("HelloWorld tool execution completed.");
    }
}