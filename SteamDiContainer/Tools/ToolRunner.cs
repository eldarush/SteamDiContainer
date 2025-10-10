using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Services;

namespace SteamDiContainer.Tools;

/// <summary>
/// Manages and executes tools using lazy initialization with scoped contexts
/// </summary>
public class ToolRunner
{
    private readonly IContainer _container;
    private readonly ILogger _logger;
    private readonly Dictionary<string, Type> _availableTools;

    /// <summary>
    /// Initializes a new instance of ToolRunner
    /// </summary>
    /// <param name="container">The dependency injection container</param>
    /// <param name="logger">The logger service</param>
    public ToolRunner(IContainer container, ILogger logger)
    {
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _availableTools = new Dictionary<string, Type>();
        
        RegisterTools();
    }

    /// <summary>
    /// Registers all available tools from the current assembly
    /// </summary>
    private void RegisterTools()
    {
        var toolTypes = ToolLoader.LoadToolsFromCurrentAssembly();
        
        foreach (var toolType in toolTypes)
        {
            _availableTools[toolType.Name] = toolType;
        }

        _logger.Log($"Registered {_availableTools.Count} tools from assembly.");
    }

    /// <summary>
    /// Runs the main tool selection and execution loop
    /// </summary>
    public void Run()
    {
        _logger.Log("Starting ToolRunner...");
        
        Console.WriteLine("=== Steam DI Container Tool System ===");
        Console.WriteLine();

        bool continueRunning = true;
        while (continueRunning)
        {
            try
            {
                DisplayAvailableTools();
                var selectedTools = GetUserSelection();

                if (selectedTools == null || selectedTools.Count == 0)
                {
                    Console.WriteLine("No tools selected or invalid selection. Exiting...");
                    continueRunning = false;
                    continue;
                }

                ExecuteSelectedTools(selectedTools);

                // Ask if user wants to continue
                Console.WriteLine();
                Console.Write("Do you want to run more tools? (y/n): ");
                var response = Console.ReadLine()?.Trim().ToLowerInvariant();
                continueRunning = response == "y" || response == "yes";
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in main loop: {ex.Message}");
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine("Please try again.");
                Console.WriteLine();
            }
        }

        _logger.Log("ToolRunner stopped.");
        Console.WriteLine("Thank you for using the Steam DI Container Tool System!");
    }

    /// <summary>
    /// Displays the list of available tools
    /// </summary>
    private void DisplayAvailableTools()
    {
        Console.WriteLine("Available tools:");
        var toolNames = _availableTools.Keys.ToList();
        
        for (int i = 0; i < toolNames.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {toolNames[i]}");
        }
        
        Console.WriteLine("0. Exit");
        Console.WriteLine();
    }

    /// <summary>
    /// Gets the user's tool selection
    /// </summary>
    /// <returns>List of selected tool names</returns>
    private List<string>? GetUserSelection()
    {
        Console.Write("Enter tool numbers to run (comma-separated, e.g., 1,3 or type 0 to exit): ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            return new List<string>();
        }

        // Handle exit
        if (input == "0")
        {
            return null;
        }

        var selectedTools = new List<string>();
        var toolNames = _availableTools.Keys.ToList();
        var selections = input.Split(',', StringSplitOptions.RemoveEmptyEntries);

        foreach (var selection in selections)
        {
            if (int.TryParse(selection.Trim(), out var toolNumber))
            {
                if (toolNumber > 0 && toolNumber <= toolNames.Count)
                {
                    var toolName = toolNames[toolNumber - 1];
                    if (!selectedTools.Contains(toolName))
                    {
                        selectedTools.Add(toolName);
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid tool number: {toolNumber}. Ignoring...");
                }
            }
            else
            {
                Console.WriteLine($"Invalid input: '{selection.Trim()}'. Ignoring...");
            }
        }

        return selectedTools;
    }

    /// <summary>
    /// Executes the selected tools asynchronously with scoped context
    /// </summary>
    /// <param name="selectedToolNames">List of tool names to execute</param>
    private void ExecuteSelectedTools(List<string> selectedToolNames)
    {
        Console.WriteLine();
        Console.WriteLine($"Executing {selectedToolNames.Count} tool(s)...");
        Console.WriteLine();

        foreach (var toolName in selectedToolNames)
        {
            ExecuteToolInScopeAsync(toolName).GetAwaiter().GetResult();
        }
    }

    /// <summary>
    /// Executes a single tool within its own scoped context
    /// </summary>
    /// <param name="toolName">The name of the tool to execute</param>
    private async Task ExecuteToolInScopeAsync(string toolName)
    {
        using (var scope = _container.CreateScope())
        {
            try
            {
                Console.WriteLine($"--- Executing {toolName} ---");
                _logger.LogInfo($"[Scoped Context] Creating {toolName}...");
                
                var toolType = _availableTools[toolName];
                var tool = (ITool)scope.ServiceProvider.Resolve(toolType);
                
                await Task.Run(() => tool.Execute());
                
                Console.WriteLine($"--- {toolName} completed ---");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error executing tool '{toolName}': {ex.Message}");
                Console.WriteLine($"Error executing {toolName}: {ex.Message}");
                Console.WriteLine();
            }
        }
    }

    /// <summary>
    /// Gets information about available tools without creating instances
    /// </summary>
    /// <returns>Dictionary of tool information</returns>
    public Dictionary<string, string> GetToolInformation()
    {
        var toolInfo = new Dictionary<string, string>();
        
        foreach (var toolName in _availableTools.Keys)
        {
            toolInfo[toolName] = $"Tool: {toolName} (Lazy-loaded)";
        }
        
        return toolInfo;
    }

    /// <summary>
    /// Gets the number of available tools
    /// </summary>
    /// <returns>Number of available tools</returns>
    public int GetToolCount()
    {
        return _availableTools.Count;
    }
}