using System.Globalization;

namespace SteamDiContainer.Services;

/// <summary>
/// Input validation and normalization service
/// Follows Single Responsibility Principle - only handles input validation
/// </summary>
public class InputValidator : IInputValidator
{
    private readonly ILogger _logger;
    private static readonly string[] ValidOperations = { "+", "-", "*", "/", "^", "%", "sqrt", "sin", "cos", "tan", "log" };

    /// <summary>
    /// Initializes a new instance of InputValidator
    /// </summary>
    /// <param name="logger">Logger for tracking validation operations</param>
    public InputValidator(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Validates and normalizes user input to a double value
    /// Handles different number formats and cultures
    /// </summary>
    /// <param name="input">Raw user input</param>
    /// <returns>Validated and normalized double value</returns>
    /// <exception cref="ArgumentException">Thrown when input cannot be converted to double</exception>
    public double ValidateAndNormalizeNumber(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input cannot be null or empty", nameof(input));
        }

        var trimmedInput = input.Trim();
        
        try
        {
            // Try parsing with current culture first
            if (double.TryParse(trimmedInput, NumberStyles.Float, CultureInfo.CurrentCulture, out double result))
            {
                _logger.Log($"Successfully parsed '{input}' as {result} using current culture");
                return result;
            }

            // Try parsing with invariant culture
            if (double.TryParse(trimmedInput, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                _logger.Log($"Successfully parsed '{input}' as {result} using invariant culture");
                return result;
            }

            // Try replacing common separators
            var normalizedInput = NormalizeNumberFormat(trimmedInput);
            if (double.TryParse(normalizedInput, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                _logger.Log($"Successfully parsed '{input}' as {result} after normalization");
                return result;
            }

            _logger.LogError($"Failed to parse '{input}' as a number");
            throw new ArgumentException($"'{input}' is not a valid number format", nameof(input));
        }
        catch (Exception ex) when (!(ex is ArgumentException))
        {
            _logger.LogError($"Error parsing '{input}': {ex.Message}");
            throw new ArgumentException($"Error parsing '{input}' as number: {ex.Message}", nameof(input), ex);
        }
    }

    /// <summary>
    /// Validates if the input is a valid mathematical operation
    /// </summary>
    /// <param name="operation">Operation to validate</param>
    /// <returns>True if valid, false otherwise</returns>
    public bool IsValidOperation(string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            return false;
        }

        var normalizedOperation = operation.Trim().ToLowerInvariant();
        return ValidOperations.Contains(normalizedOperation);
    }

    /// <summary>
    /// Normalizes number format by replacing common separators
    /// </summary>
    /// <param name="input">Input to normalize</param>
    /// <returns>Normalized input</returns>
    private static string NormalizeNumberFormat(string input)
    {
        // Replace comma with dot for decimal separator
        var normalized = input.Replace(',', '.');
        
        // Remove any spaces
        normalized = normalized.Replace(" ", "");
        
        // Handle scientific notation
        normalized = normalized.Replace('e', 'E');
        
        return normalized;
    }
}