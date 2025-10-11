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
    public void Constructor_ValidDependencies_CreatesInstance()
    {
        // Act
        var tool = CreateMathTool();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("MathTool"));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var expressionEvaluator = new NCalcExpressionEvaluator(logger);
        var inputValidator = new InputValidator(logger);
        var basicCalculator = new BasicCalculator(logger);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new MathTool(null!, expressionEvaluator, inputValidator, basicCalculator));
        Assert.That(exception.ParamName, Is.EqualTo("logger"));
    }

    [Test]
    public void Constructor_NullExpressionEvaluator_ThrowsArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var inputValidator = new InputValidator(logger);
        var basicCalculator = new BasicCalculator(logger);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new MathTool(logger, null!, inputValidator, basicCalculator));
        Assert.That(exception.ParamName, Is.EqualTo("expressionEvaluator"));
    }

    [Test]
    public void Name_GetProperty_ReturnsCorrectValue()
    {
        // Arrange
        var tool = CreateMathTool();
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.That(name, Is.EqualTo("MathTool"));
    }

    [Test]
    public void Execute_ValidInput_DoesNotThrowException()
    {
        // Arrange
        var tool = CreateMathTool();
        
        // Simulate user input: Mode 2 (Basic), numbers 5 and 3, operation +
        var input = "2\n5\n3\n+\nn\n"; // Mode 2, 5, 3, +, no more calculations
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.That(() => tool.Execute(), Throws.Nothing);
    }

    [Test]
    public void Tool_Instance_ImplementsIToolInterface()
    {
        // Arrange
        var tool = CreateMathTool();
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ContainerResolution_ResolvesCorrectly()
    {
        // Arrange
        var container = CreateConfiguredContainer();
        
        // Act
        var tool = container.Resolve<MathTool>();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("MathTool"));
    }

    [Test]
    public void Tool_ContainerResolution_InjectsAllDependencies()
    {
        // Arrange
        var container = CreateConfiguredContainer();
        
        // Act
        var tool = container.Resolve<MathTool>();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        // The fact that creation succeeds proves all dependencies were injected correctly
        Assert.That(tool.Name, Is.EqualTo("MathTool"));
    }
}