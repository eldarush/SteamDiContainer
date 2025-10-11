using SteamDiContainer.Services;

namespace SteamDiContainer.Tools;

/// <summary>
/// A tool that analyzes files and provides statistics like line count and word count
/// </summary>
public class FileStatsTool : ITool
{
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of FileStatsTool with logger dependency
    /// </summary>
    /// <param name="logger">The logger service</param>
    public FileStatsTool(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets the name of the tool
    /// </summary>
    public string Name => "FileStatsTool";

    /// <summary>
    /// Executes the file statistics analysis
    /// </summary>
    public void Execute()
    {
        _logger.LogInfo($"[Lazy Init] Creating {Name}...");
        _logger.Log("Executing FileStatsTool...");

        try
        {
            // Get file path from user
            Console.Write("Enter file path: ");
            var filePath = Console.ReadLine()?.Trim();
            filePath = filePath?.Trim('"', '\'');
            // Normalize to absolute path
            if (!string.IsNullOrEmpty(filePath))
                filePath = Path.GetFullPath(filePath);

            if (string.IsNullOrEmpty(filePath))
            {
                _logger.LogError("No file path provided.");
                Console.WriteLine("No file path provided!");
                return;
            }

            // Check if file exists
            if (!File.Exists(filePath))
            {
                _logger.LogError($"File not found: {filePath}");
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            _logger.Log($"Analyzing file: {filePath}");

            // Analyze the file
            var stats = AnalyzeFile(filePath);

            // Display results
            Console.WriteLine();
            Console.WriteLine("=== FILE STATISTICS ===");
            
            Console.WriteLine($"File: {Path.GetFileName(filePath)}");
            Console.WriteLine($"Full Path: {filePath}");
            Console.WriteLine($"Size: {stats.FileSize} bytes");
            Console.WriteLine($"Lines: {stats.LineCount}");
            Console.WriteLine($"Words: {stats.WordCount}");
            Console.WriteLine($"Characters: {stats.CharacterCount}");
            Console.WriteLine($"Characters (no spaces): {stats.CharacterCountNoSpaces}");
            
            if (stats.IsEmpty)
            {
                Console.WriteLine("Status: File is empty");
            }
            else
            {
                Console.WriteLine($"Average words per line: {stats.AverageWordsPerLine:F2}");
                Console.WriteLine($"Average characters per line: {stats.AverageCharactersPerLine:F2}");
            }

            Console.WriteLine();

            _logger.Log($"File analysis completed - Lines: {stats.LineCount}, Words: {stats.WordCount}, Characters: {stats.CharacterCount}");
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError($"Access denied to file: {ex.Message}");
            Console.WriteLine("Access denied. You don't have permission to read this file.");
        }
        catch (IOException ex)
        {
            _logger.LogError($"I/O error reading file: {ex.Message}");
            Console.WriteLine($"Error reading file: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during file analysis: {ex.Message}");
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        _logger.Log("FileStatsTool execution completed.");
    }

    /// <summary>
    /// Analyzes a file and returns statistics
    /// </summary>
    /// <param name="filePath">Path to the file to analyze</param>
    /// <returns>File statistics</returns>
    private FileStatistics AnalyzeFile(string filePath)
    {
        var fileInfo = new FileInfo(filePath);
        var stats = new FileStatistics
        {
            FileSize = fileInfo.Length
        };

        if (fileInfo.Length == 0)
        {
            stats.IsEmpty = true;
            return stats;
        }

        var content = File.ReadAllText(filePath);
        var lines = File.ReadAllLines(filePath);

        stats.LineCount = lines.Length;
        stats.CharacterCount = content.Length;
        stats.CharacterCountNoSpaces = content.Count(c => !char.IsWhiteSpace(c));

        // Count words
        var words = content.Split([' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?'], 
                                 StringSplitOptions.RemoveEmptyEntries);
        stats.WordCount = words.Length;

        // Calculate averages
        if (stats.LineCount > 0)
        {
            stats.AverageWordsPerLine = (double)stats.WordCount / stats.LineCount;
            stats.AverageCharactersPerLine = (double)stats.CharacterCount / stats.LineCount;
        }

        return stats;
    }
    
    private class FileStatistics
    {
        public long FileSize { get; set; }
        public int LineCount { get; set; }
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
        public int CharacterCountNoSpaces { get; set; }
        public double AverageWordsPerLine { get; set; }
        public double AverageCharactersPerLine { get; set; }
        public bool IsEmpty { get; set; }
    }
}