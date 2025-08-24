namespace SteamDiContainer.Tools;

/// <summary>
/// Interface that all tools must implement
/// </summary>
public interface ITool
{
    /// <summary>
    /// Gets the unique name of the tool
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Executes the tool's main logic
    /// </summary>
    void Execute();
}