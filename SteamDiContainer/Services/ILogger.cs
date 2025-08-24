namespace SteamDiContainer.Services;

/// <summary>
/// Interface for logging services
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Logs a message
    /// </summary>
    /// <param name="message">The message to log</param>
    void Log(string message);

    /// <summary>
    /// Logs an information message
    /// </summary>
    /// <param name="message">The message to log</param>
    void LogInfo(string message);

    /// <summary>
    /// Logs an error message
    /// </summary>
    /// <param name="message">The error message to log</param>
    void LogError(string message);

    /// <summary>
    /// Logs a warning message
    /// </summary>
    /// <param name="message">The warning message to log</param>
    void LogWarning(string message);
}