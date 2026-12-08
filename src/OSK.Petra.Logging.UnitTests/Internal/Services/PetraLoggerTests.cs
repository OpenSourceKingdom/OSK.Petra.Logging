using Microsoft.Extensions.Logging;
using Moq;
using OSK.Petra.Logging.Internal.Services;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Ports;

namespace OSK.Petra.Logging.UnitTests.Internal.Services;

public class PetraLoggerTests
{
    #region Variables

    private readonly Mock<ITimeProvider> _timeProviderMock;
    private readonly DateTime _testTime;
    private readonly Mock<ILogSink> _logSinkMock;
    private readonly Mock<ILogCollector> _logCollectorMock;
    private readonly PetraLogger _logger;

    #endregion

    #region Constructors

    public PetraLoggerTests()
    {
        _testTime = new DateTime(2025, 1, 1, 12, 0, 0);
        _timeProviderMock = new();
        _timeProviderMock.Setup(m => m.GetTime())
            .Returns(_testTime);
        _logCollectorMock = new();
        _logSinkMock = new();
        var sinks = new[] { _logSinkMock.Object };
        _logger = new PetraLogger("TestCategory", _logCollectorMock.Object, sinks, _timeProviderMock.Object);
    }

    #endregion

    #region Log

    [Fact]
    public void Log_CreatesEntryWithCorrectProperties()
    {
        // Arrange
        var eventId = new EventId(42, "TestEvent");
        var logLevel = LogLevel.Warning;
        var exception = new InvalidOperationException("oops");

        _logSinkMock.Setup(m => m.Log(It.IsAny<LogEntry>())).Verifiable();

        // Act
        _logger.Log(logLevel, eventId, "test state", exception, (s, ex) => $"{ex!.Message}");

        // Assert
        _logSinkMock.Verify(m => m.Log(It.Is<LogEntry>(e =>
            e.Id == eventId &&
            e.LogLevel == logLevel &&
            e.Category == "TestCategory" &&
            e.Exception == exception &&
            e.Message == "oops"
        )), Times.Once);
    }

    [Fact]
    public void Log_CreatesEntryWithCorrectTimestamp()
    {
        // Arrange
        var expectedTime = new DateTime(2025, 6, 15, 10, 30, 45);
        _timeProviderMock.Setup(m => m.GetTime()).Returns(expectedTime);

        _logSinkMock.Setup(m => m.Log(It.IsAny<LogEntry>())).Verifiable();

        // Act
        _logger.Log(LogLevel.Information, default, "state", null, (s, ex) => "msg");

        // Assert
        _logSinkMock.Verify(m => m.Log(It.Is<LogEntry>(e => e.TimeStamp == expectedTime)), Times.Once);
    }

    [Fact]
    public void Log_ForwardsEntryToAllSinks()
    {
        // Arrange
        var sink2 = new Mock<ILogSink>();
        sink2.Setup(m => m.Log(It.IsAny<LogEntry>())).Verifiable();
        var sinks = new ILogSink[] { _logSinkMock.Object, sink2.Object };
        var logger = new PetraLogger("TestCategory", _logCollectorMock.Object, sinks, _timeProviderMock.Object);

        // Act
        logger.Log(LogLevel.Information, default, "state", null, (s, ex) => "msg");

        // Assert
        _logSinkMock.Verify(m => m.Log(It.IsAny<LogEntry>()), Times.Once);
        _logCollectorMock.Verify(m => m.Log(It.IsAny<LogEntry>()), Times.Once);
        sink2.Verify(m => m.Log(It.IsAny<LogEntry>()), Times.Once);
    }

    #endregion

    #region IsEnabled

    [Fact]
    public void IsEnabled_AlwaysReturnsTrue()
    {
        // Arrange & Act
        var result = _logger.IsEnabled(LogLevel.Trace);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region BeginScope

    [Fact]
    public void BeginScope_AnyState_ReturnsDisposableScope()
    {
        // Arrange

        // Act
        var scope = _logger.BeginScope("scope");

        // Assert
        Assert.NotNull(scope);
    }

    #endregion
}
