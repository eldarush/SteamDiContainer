namespace SteamDiContainer.Services;

/// <summary>
/// Basic calculator implementation
/// Follows Single Responsibility Principle - only handles basic arithmetic operations
/// </summary>
public class BasicCalculator : IBasicCalculator
{
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of BasicCalculator
    /// </summary>
    /// <param name="logger">Logger for tracking calculations</param>
    public BasicCalculator(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Performs basic arithmetic operations
    /// </summary>
    /// <param name="firstNumber">First operand</param>
    /// <param name="secondNumber">Second operand</param>
    /// <param name="operation">Operation to perform (+, -, *, /)</param>
    /// <returns>Result of the operation</returns>
    /// <exception cref="ArgumentException">Thrown for invalid operations</exception>
    /// <exception cref="DivideByZeroException">Thrown for division by zero</exception>
    public double Calculate(double firstNumber, double secondNumber, string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            throw new ArgumentException("Operation cannot be null or empty", nameof(operation));
        }

        var normalizedOperation = operation.Trim();
        
        _logger.Log($"Calculating: {firstNumber} {normalizedOperation} {secondNumber}");

        double result = normalizedOperation switch
        {
            "+" => Add(firstNumber, secondNumber),
            "-" => Subtract(firstNumber, secondNumber),
            "*" => Multiply(firstNumber, secondNumber),
            "/" => Divide(firstNumber, secondNumber),
            "^" => Power(firstNumber, secondNumber),
            "%" => Modulo(firstNumber, secondNumber),
            _ => throw new ArgumentException($"Unsupported operation: {operation}", nameof(operation))
        };

        _logger.Log($"Result: {firstNumber} {normalizedOperation} {secondNumber} = {result}");
        return result;
    }

    /// <summary>
    /// Adds two numbers
    /// </summary>
    private static double Add(double a, double b) => a + b;

    /// <summary>
    /// Subtracts second number from first
    /// </summary>
    private static double Subtract(double a, double b) => a - b;

    /// <summary>
    /// Multiplies two numbers
    /// </summary>
    private static double Multiply(double a, double b) => a * b;

    /// <summary>
    /// Divides first number by second
    /// </summary>
    /// <exception cref="DivideByZeroException">Thrown when divisor is zero</exception>
    private static double Divide(double a, double b)
    {
        if (Math.Abs(b) < double.Epsilon)
        {
            throw new DivideByZeroException("Division by zero is not allowed");
        }
        return a / b;
    }

    /// <summary>
    /// Raises first number to the power of second
    /// </summary>
    private static double Power(double a, double b) => Math.Pow(a, b);

    /// <summary>
    /// Calculates modulo of two numbers
    /// </summary>
    /// <exception cref="DivideByZeroException">Thrown when divisor is zero</exception>
    private static double Modulo(double a, double b)
    {
        if (Math.Abs(b) < double.Epsilon)
        {
            throw new DivideByZeroException("Modulo by zero is not allowed");
        }
        return a % b;
    }
}