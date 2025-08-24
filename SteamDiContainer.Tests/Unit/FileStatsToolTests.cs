using NUnit.Framework;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.DependencyInjection;
using System.IO;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Unit tests for FileStatsTool
/// </summary>
[TestFixture]
public class FileStatsToolTests
{
    [Test]
    public void Constructor_WithValidLogger_ShouldCreateInstance()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act
        var tool = new FileStatsTool(logger);
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("FileStatsTool", tool.Name);
    }

    [Test]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new FileStatsTool(null!));
        Assert.AreEqual("logger", exception.ParamName);
    }

    [Test]
    public void Name_ShouldReturnCorrectValue()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.AreEqual("FileStatsTool", name);
    }

    [Test]
    public void Execute_WithValidTestFile_ShouldNotThrowException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Create a test file
        var testFilePath = Path.GetTempFileName();
        File.WriteAllText(testFilePath, "This is a test file.\nIt has multiple lines.\nFor testing purposes.");
        
        try
        {
            // Redirect input to provide the file path
            var input = testFilePath + "\n";
            var inputReader = new StringReader(input);
            Console.SetIn(inputReader);
            
            // Act & Assert
            Assert.DoesNotThrow(() => tool.Execute());
        }
        finally
        {
            // Cleanup
            File.Delete(testFilePath);
        }
    }

    [Test]
    public void Execute_WithNonexistentFile_ShouldNotThrowException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Redirect input to provide a nonexistent file path
        var input = "nonexistent_file.txt\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.DoesNotThrow(() => tool.Execute());
    }

    [Test]
    public void Tool_ShouldImplementIToolInterface()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ShouldBeResolvableFromContainer()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<FileStatsTool>(ServiceLifetime.Transient);
        
        // Act
        var tool = container.Resolve<FileStatsTool>();
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("FileStatsTool", tool.Name);
    }
}