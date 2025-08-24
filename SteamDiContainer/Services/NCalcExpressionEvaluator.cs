using NCalc;

namespace SteamDiContainer.Services;

/// <summary>
/// NCalc-based implementation of mathematical expression evaluator
/// Follows Single Responsibility Principle - only handles expression evaluation
/// </summary>
public class NCalcExpressionEvaluator : IMathExpressionEvaluator
{
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of NCalcExpressionEvaluator
    /// </summary>
    /// <param name="logger">Logger for tracking operations</param>
    public NCalcExpressionEvaluator(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Evaluates a mathematical expression using NCalc
    /// </summary>
    /// <param name="expression">Mathematical expression to evaluate</param>
    /// <returns>Result of the evaluation</returns>
    /// <exception cref="ArgumentException">Thrown when expression is invalid</exception>
    public double Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ArgumentException("Expression cannot be null or empty", nameof(expression));
        }

        try
        {
            _logger.Log($"Evaluating expression: {expression}");
            
            var ncalcExpression = new Expression(expression);
            var result = ncalcExpression.Evaluate();

            // Convert result to double, handling various numeric types
            double doubleResult = ConvertToDouble(result);
            
            _logger.Log($"Expression '{expression}' evaluated to: {doubleResult}");
            return doubleResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error evaluating expression '{expression}': {ex.Message}");
            throw new ArgumentException($"Invalid mathematical expression: {ex.Message}", nameof(expression), ex);
        }
    }

    /// <summary>
    /// Validates if an expression is syntactically correct
    /// </summary>
    /// <param name="expression">Expression to validate</param>
    /// <returns>True if valid, false otherwise</returns>
    public bool IsValidExpression(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return false;
        }

        try
        {
            var ncalcExpression = new Expression(expression);
            var result = ncalcExpression.Evaluate();
            ConvertToDouble(result); // Ensure result can be converted to double
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Converts NCalc result to double, handling various numeric types
    /// </summary>
    /// <param name="result">Result from NCalc evaluation</param>
    /// <returns>Double representation of the result</returns>
    private static double ConvertToDouble(object result)
    {
        return result switch
        {
            double d => d,
            float f => f,
            int i => i,
            long l => l,
            decimal m => (double)m,
            _ => Convert.ToDouble(result)
        };
    }
}