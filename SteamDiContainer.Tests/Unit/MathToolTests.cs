using NUnit.Framework;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.DependencyInjection;
using System.IO;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Unit tests for MathTool
/// </summary>
[TestFixture]
public class MathToolTests
{
    private static MathTool CreateMathTool()
    {
        var logger = new ConsoleLogger();
        var expressionEvaluator = new NCalcExpressionEvaluator(logger);
        var inputValidator = new InputValidator(logger);
        var basicCalculator = new BasicCalculator(logger);
        
        return new MathTool(logger, expressionEvaluator, inputValidator, basicCalculator);
    }
    
    private static Container CreateConfiguredContainer()
    {
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>(ServiceLifetime.Singleton);
        container.Register<IInputValidator, InputValidator>(ServiceLifetime.Singleton);
        container.Register<IBasicCalculator, BasicCalculator>(ServiceLifetime.Singleton);
        container.Register<MathTool>(ServiceLifetime.Transient);
        return container;
    }

    [Test]
    public void Constructor_WithValidDependencies_ShouldCreateInstance()
    {
        // Act
        var tool = CreateMathTool();
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("MathTool", tool.Name);
    }

    [Test]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var expressionEvaluator = new NCalcExpressionEvaluator(logger);
        var inputValidator = new InputValidator(logger);
        var basicCalculator = new BasicCalculator(logger);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new MathTool(null!, expressionEvaluator, inputValidator, basicCalculator));
        Assert.AreEqual("logger", exception.ParamName);
    }

    [Test]
    public void Constructor_WithNullExpressionEvaluator_ShouldThrowArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var inputValidator = new InputValidator(logger);
        var basicCalculator = new BasicCalculator(logger);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new MathTool(logger, null!, inputValidator, basicCalculator));
        Assert.AreEqual("expressionEvaluator", exception.ParamName);
    }

    [Test]
    public void Name_ShouldReturnCorrectValue()
    {
        // Arrange
        var tool = CreateMathTool();
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.AreEqual("MathTool", name);
    }

    [Test]
    public void Execute_WithValidInput_ShouldNotThrowException()
    {
        // Arrange
        var tool = CreateMathTool();
        
        // Simulate user input: Mode 2 (Basic), numbers 5 and 3, operation +
        var input = "2\n5\n3\n+\nn\n"; // Mode 2, 5, 3, +, no more calculations
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.DoesNotThrow(() => tool.Execute());
    }

    [Test]
    public void Tool_ShouldImplementIToolInterface()
    {
        // Arrange
        var tool = CreateMathTool();
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ShouldBeResolvableFromContainer()
    {
        // Arrange
        var container = CreateConfiguredContainer();
        
        // Act
        var tool = container.Resolve<MathTool>();
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("MathTool", tool.Name);
    }

    [Test]
    public void Tool_ShouldInjectAllDependencies()
    {
        // Arrange
        var container = CreateConfiguredContainer();
        
        // Act
        var tool = container.Resolve<MathTool>();
        
        // Assert
        Assert.NotNull(tool);
        // The fact that creation succeeds proves all dependencies were injected correctly
        Assert.AreEqual("MathTool", tool.Name);
    }
}