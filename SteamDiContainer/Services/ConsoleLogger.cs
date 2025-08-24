namespace SteamDiContainer.Services;

/// <summary>
/// Console-based implementation of the ILogger interface
/// </summary>
public class ConsoleLogger : ILogger
{
    private readonly object _lockObject = new object();

    /// <summary>
    /// Logs a message to the console
    /// </summary>
    /// <param name="message">The message to log</param>
    public void Log(string message)
    {
        lock (_lockObject)
        {
            Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {message}");
        }
    }

    /// <summary>
    /// Logs an information message to the console
    /// </summary>
    /// <param name="message">The message to log</param>
    public void LogInfo(string message)
    {
        lock (_lockObject)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss} - {message}");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Logs an error message to the console
    /// </summary>
    /// <param name="message">The error message to log</param>
    public void LogError(string message)
    {
        lock (_lockObject)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss} - {message}");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Logs a warning message to the console
    /// </summary>
    /// <param name="message">The warning message to log</param>
    public void LogWarning(string message)
    {
        lock (_lockObject)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARN] {DateTime.Now:HH:mm:ss} - {message}");
            Console.ResetColor();
        }
    }
}