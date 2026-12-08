using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using OSK.Petra.Logging.Internal.Services;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Ports;

namespace OSK.Petra.Logging.UnitTests.Internal.Services;

public class PetraLoggerProviderTests
{
    #region Variables

    private readonly Mock<ITimeProvider> _timeProviderMock;
    private readonly Mock<ILogSink> _logSinkMock;
    private readonly PetraLoggerProvider _provider;

    #endregion

    #region Constructors

    public PetraLoggerProviderTests()
    {
        _timeProviderMock = new Mock<ITimeProvider>();
        _timeProviderMock.Setup(m => m.GetTime()).Returns(new DateTime(2025, 1, 1));
        _logSinkMock = new Mock<ILogSink>();

        var services = new ServiceCollection();
        services.AddSingleton(_timeProviderMock.Object);
        services.AddSingleton(_logSinkMock.Object);
        services.AddSingleton<PetraLoggerProvider>();
        services.AddSingleton(_ => Mock.Of<ILogCollector>());

        var sp = services.BuildServiceProvider();
        _provider = sp.GetRequiredService<PetraLoggerProvider>();
    }

    #endregion

    #region CreateLogger

    [Fact]
    public void CreateLogger_ReturnsNonNullLogger()
    {
        // Arrange & Act
        var logger = _provider.CreateLogger("TestCategory");

        // Assert
        Assert.NotNull(logger);
    }

    [Fact]
    public void CreateLogger_PassesCategoryCorrectly()
    {
        // Arrange
        var sink = new Mock<ILogSink>();
        sink.Setup(m => m.Log(It.IsAny<LogEntry>())).Verifiable();

        var services = new ServiceCollection();
        services.AddSingleton(_timeProviderMock.Object);
        services.AddSingleton(sink.Object);
        services.AddSingleton<PetraLoggerProvider>();
        services.AddSingleton(_ => Mock.Of<ILogCollector>());

        var sp = services.BuildServiceProvider();
        var provider = sp.GetRequiredService<PetraLoggerProvider>();

        // Act
        var logger = provider.CreateLogger("MySpecificCategory");
        logger.Log(LogLevel.Information, default, "state", null, (s, ex) => "msg");

        // Assert
        sink.Verify(m => m.Log(It.Is<LogEntry>(e => e.Category == "MySpecificCategory")), Times.Once);
    }

    [Fact]
    public void CreateLogger_SharesLogSinksAcrossInstances()
    {
        // Arrange
        var sink1 = new Mock<ILogSink>();
        sink1.Setup(m => m.Log(It.IsAny<LogEntry>())).Verifiable();
        var sink2 = new Mock<ILogSink>();
        sink2.Setup(m => m.Log(It.IsAny<LogEntry>())).Verifiable();

        var services = new ServiceCollection();
        services.AddSingleton(_timeProviderMock.Object);
        services.AddSingleton(sink1.Object);
        services.AddSingleton(sink2.Object);
        services.AddSingleton<PetraLoggerProvider>();
        services.AddSingleton(_ => Mock.Of<ILogCollector>());

        var sp = services.BuildServiceProvider();
        var provider = sp.GetRequiredService<PetraLoggerProvider>();

        // Act
        var logger1 = provider.CreateLogger("CatA");
        var logger2 = provider.CreateLogger("CatB");
        logger1.Log(LogLevel.Information, default, "state", null, (s, ex) => "msg1");
        logger2.Log(LogLevel.Debug, default, "state", null, (s, ex) => "msg2");

        // Assert
        sink1.Verify(m => m.Log(It.IsAny<LogEntry>()), Times.Exactly(2));
        sink2.Verify(m => m.Log(It.IsAny<LogEntry>()), Times.Exactly(2));
    }

    #endregion

    #region Dispose

    [Fact]
    public void Dispose_NoOwnedResources_ProviderRemainsUsable()
    {
        // Arrange

        // Act
        _provider.Dispose();

        // Assert
        _provider.CreateLogger("TestCategory").Log(LogLevel.Information, default, "state", null, (s, ex) => "msg");
        _logSinkMock.Verify(m => m.Log(It.IsAny<LogEntry>()), Times.Once);
    }

    #endregion
}
