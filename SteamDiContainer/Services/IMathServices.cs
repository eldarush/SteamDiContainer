namespace SteamDiContainer.Services;

/// <summary>
/// Interface for mathematical expression evaluation
/// </summary>
public interface IMathExpressionEvaluator
{
    /// <summary>
    /// Evaluates a mathematical expression and returns the result
    /// </summary>
    /// <param name="expression">The mathematical expression to evaluate</param>
    /// <returns>The result of the evaluation</returns>
    double Evaluate(string expression);

    /// <summary>
    /// Validates if a mathematical expression is syntactically correct
    /// </summary>
    /// <param name="expression">The expression to validate</param>
    /// <returns>True if valid, false otherwise</returns>
    bool IsValidExpression(string expression);
}

/// <summary>
/// Interface for input validation and formatting
/// </summary>
public interface IInputValidator
{
    /// <summary>
    /// Validates and normalizes user input to a double value
    /// </summary>
    /// <param name="input">Raw user input</param>
    /// <returns>Validated and normalized double value</returns>
    double ValidateAndNormalizeNumber(string input);

    /// <summary>
    /// Validates if the input is a valid mathematical operation
    /// </summary>
    /// <param name="operation">Operation to validate</param>
    /// <returns>True if valid, false otherwise</returns>
    bool IsValidOperation(string operation);
}

/// <summary>
/// Interface for mathematical calculations
/// </summary>
public interface IBasicCalculator
{
    /// <summary>
    /// Performs basic arithmetic operations
    /// </summary>
    /// <param name="firstNumber">First operand</param>
    /// <param name="secondNumber">Second operand</param>
    /// <param name="operation">Operation to perform</param>
    /// <returns>Result of the operation</returns>
    double Calculate(double firstNumber, double secondNumber, string operation);
}