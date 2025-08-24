using SteamDiContainer.Services;

namespace SteamDiContainer.Tools;

/// <summary>
/// Enhanced mathematical tool with expression evaluation and SOLID principles
/// Demonstrates Dependency Inversion Principle by depending on abstractions
/// </summary>
public class MathTool : ITool
{
    private readonly ILogger _logger;
    private readonly IMathExpressionEvaluator _expressionEvaluator;
    private readonly IInputValidator _inputValidator;
    private readonly IBasicCalculator _basicCalculator;

    /// <summary>
    /// Initializes a new instance of MathTool with all required dependencies
    /// Constructor Injection demonstrates Dependency Inversion Principle
    /// </summary>
    /// <param name="logger">Logger service for tracking operations</param>
    /// <param name="expressionEvaluator">Service for evaluating mathematical expressions</param>
    /// <param name="inputValidator">Service for validating and normalizing user input</param>
    /// <param name="basicCalculator">Service for basic arithmetic operations</param>
    public MathTool(ILogger logger, IMathExpressionEvaluator expressionEvaluator, 
                   IInputValidator inputValidator, IBasicCalculator basicCalculator)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _expressionEvaluator = expressionEvaluator ?? throw new ArgumentNullException(nameof(expressionEvaluator));
        _inputValidator = inputValidator ?? throw new ArgumentNullException(nameof(inputValidator));
        _basicCalculator = basicCalculator ?? throw new ArgumentNullException(nameof(basicCalculator));
    }

    /// <summary>
    /// Gets the name of the tool
    /// </summary>
    public string Name => "MathTool";

    /// <summary>
    /// Executes the enhanced math tool with multiple calculation modes
    /// Follows Open/Closed Principle - extensible without modification
    /// </summary>
    public void Execute()
    {
        _logger.LogInfo($"[Lazy Init] Creating {Name}...");
        _logger.Log("Executing Enhanced MathTool...");

        try
        {
            DisplayWelcomeMessage();
            
            bool continueCalculating = true;
            while (continueCalculating)
            {
                var mode = GetCalculationMode();
                
                switch (mode)
                {
                    case CalculationMode.Expression:
                        HandleExpressionMode();
                        break;
                    case CalculationMode.Basic:
                        HandleBasicMode();
                        break;
                    case CalculationMode.Exit:
                        continueCalculating = false;
                        break;
                }

                if (continueCalculating)
                {
                    continueCalculating = PromptForContinuation();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during math tool execution: {ex.Message}");
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        _logger.Log("Enhanced MathTool execution completed.");
    }

    /// <summary>
    /// Displays welcome message and available modes
    /// Follows Single Responsibility Principle
    /// </summary>
    private static void DisplayWelcomeMessage()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Enhanced Mathematical Calculator ===");
        Console.ResetColor();
        Console.WriteLine("Features:");
        Console.WriteLine("1. Expression Mode - Evaluate complex mathematical expressions");
        Console.WriteLine("2. Basic Mode - Simple two-number operations");
        Console.WriteLine("Examples:");
        Console.WriteLine("  Expression: '2 + 3 * 4', 'sqrt(16)', 'sin(3.14159/2)'");
        Console.WriteLine("  Basic: Two numbers with operation (+, -, *, /, ^, %)");
        Console.WriteLine();
    }

    /// <summary>
    /// Gets the calculation mode from user
    /// Follows Single Responsibility Principle
    /// </summary>
    private CalculationMode GetCalculationMode()
    {
        while (true)
        {
            Console.WriteLine("Select calculation mode:");
            Console.WriteLine("1. Expression Mode (e.g., '2 + 3 * sqrt(16)')");
            Console.WriteLine("2. Basic Mode (two numbers + operation)");
            Console.WriteLine("0. Exit");
            Console.Write("Choice (1/2/0): ");
            
            var input = Console.ReadLine()?.Trim();
            
            switch (input)
            {
                case "1":
                    return CalculationMode.Expression;
                case "2":
                    return CalculationMode.Basic;
                case "0":
                    return CalculationMode.Exit;
                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 0.");
                    break;
            }
        }
    }

    /// <summary>
    /// Handles expression evaluation mode
    /// Demonstrates delegation to specialized service
    /// </summary>
    private void HandleExpressionMode()
    {
        Console.WriteLine("\n--- Expression Mode ---");
        Console.Write("Enter mathematical expression: ");
        var expression = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(expression))
        {
            _logger.LogError("No expression provided.");
            Console.WriteLine("No expression provided!");
            return;
        }

        try
        {
            if (!_expressionEvaluator.IsValidExpression(expression))
            {
                _logger.LogError($"Invalid expression: {expression}");
                Console.WriteLine("Invalid mathematical expression!");
                return;
            }

            var result = _expressionEvaluator.Evaluate(expression);
            DisplayResult($"Expression: {expression}", result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Expression evaluation error: {ex.Message}");
            Console.WriteLine($"Error evaluating expression: {ex.Message}");
        }
    }

    /// <summary>
    /// Handles basic two-number calculation mode
    /// Demonstrates use of multiple specialized services
    /// </summary>
    private void HandleBasicMode()
    {
        Console.WriteLine("\n--- Basic Mode ---");
        
        try
        {
            var firstNumber = GetValidatedNumber("first");
            var secondNumber = GetValidatedNumber("second");
            var operation = GetValidatedOperation();

            var result = _basicCalculator.Calculate(firstNumber, secondNumber, operation);
            DisplayResult($"{firstNumber} {operation} {secondNumber}", result);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Basic calculation error: {ex.Message}");
            Console.WriteLine($"Error in calculation: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets and validates a number from user input
    /// Delegates validation to specialized service
    /// </summary>
    private double GetValidatedNumber(string numberName)
    {
        while (true)
        {
            Console.Write($"Enter {numberName} number: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            try
            {
                return _inputValidator.ValidateAndNormalizeNumber(input);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid number format: {ex.Message}");
                Console.WriteLine("Please try again with a valid number.");
            }
        }
    }

    /// <summary>
    /// Gets and validates an operation from user input
    /// </summary>
    private string GetValidatedOperation()
    {
        while (true)
        {
            Console.Write("Operation (+, -, *, /, ^, %): ");
            var operation = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(operation))
            {
                Console.WriteLine("Please enter a valid operation.");
                continue;
            }

            if (_inputValidator.IsValidOperation(operation))
            {
                return operation;
            }

            Console.WriteLine("Invalid operation. Supported operations: +, -, *, /, ^, %");
        }
    }

    /// <summary>
    /// Displays calculation result in a formatted way
    /// Follows Single Responsibility Principle
    /// </summary>
    private static void DisplayResult(string calculation, double result)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Result: {calculation} = {result:G15}"); // G15 for high precision
        Console.ResetColor();
        Console.WriteLine();
    }

    /// <summary>
    /// Prompts user to continue with more calculations
    /// </summary>
    private static bool PromptForContinuation()
    {
        Console.Write("Perform another calculation? (y/n): ");
        var response = Console.ReadLine()?.Trim().ToLowerInvariant();
        return response == "y" || response == "yes";
    }

    /// <summary>
    /// Enumeration for calculation modes
    /// </summary>
    private enum CalculationMode
    {
        Expression,
        Basic,
        Exit
    }
}