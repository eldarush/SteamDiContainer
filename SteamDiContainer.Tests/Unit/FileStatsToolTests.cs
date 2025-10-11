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
    public void Constructor_ValidLogger_CreatesInstance()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act
        var tool = new FileStatsTool(logger);
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("FileStatsTool"));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new FileStatsTool(null!));
        Assert.That(exception.ParamName, Is.EqualTo("logger"));
    }

    [Test]
    public void Name_GetProperty_ReturnsCorrectValue()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.That(name, Is.EqualTo("FileStatsTool"));
    }

    [Test]
    public void Execute_ValidTestFile_DoesNotThrowException()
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
            Assert.That(() => tool.Execute(), Throws.Nothing);
        }
        finally
        {
            // Cleanup
            File.Delete(testFilePath);
        }
    }

    [Test]
    public void Execute_NonexistentFile_DoesNotThrowException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Redirect input to provide a nonexistent file path
        const string input = "nonexistent_file.txt\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.That(() => tool.Execute(), Throws.Nothing);
    }

    [Test]
    public void Tool_Instance_ImplementsIToolInterface()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new FileStatsTool(logger);
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ContainerResolution_ResolvesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<FileStatsTool>();
        
        // Act
        var tool = container.Resolve<FileStatsTool>();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("FileStatsTool"));
    }
}