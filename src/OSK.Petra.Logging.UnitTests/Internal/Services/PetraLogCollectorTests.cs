using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using OSK.Petra.Logging.Internal.Services;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Options;
using OSK.Petra.Logging.UnitTests._Helpers;

namespace OSK.Petra.Logging.UnitTests.Internal.Services;

public class PetraLogCollectorTests
{
    #region Variables

    private readonly TestTimeProvider _timeProvider;
    private readonly DateTime _testTime;
    private readonly Mock<IOptions<PetraLoggingOptions>> _defaultOptionsMock;
    private readonly PetraLogCollector _collector;

    #endregion

    #region Constructors

    public PetraLogCollectorTests()
    {
        _testTime = new DateTime(2025, 1, 1);
        _timeProvider = new TestTimeProvider(_testTime);
        _defaultOptionsMock = new Mock<IOptions<PetraLoggingOptions>>();
        _defaultOptionsMock.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = int.MaxValue });
        _collector = new PetraLogCollector(_timeProvider, _defaultOptionsMock.Object);
    }

    #endregion

    #region Constructor

    [Fact]
    public void Constructor_NullTimeProvider_ThrowsArgumentNullException()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value)
            .Returns(new PetraLoggingOptions());

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new PetraLogCollector(null!, options.Object));
    }

    [Fact]
    public void Constructor_NullOptionsValue_ThrowsArgumentNullException()
    {
        // Arrange
        var nullOptions = new Mock<IOptions<PetraLoggingOptions>>();
        nullOptions.Setup(m => m.Value)
            .Returns((PetraLoggingOptions)null!);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new PetraLogCollector(_timeProvider, nullOptions.Object));
    }

    [Fact]
    public void Constructor_ValidInputs_CreatesInstance()
    {
        // Arrange & Act
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions());
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        // Assert
        Assert.NotNull(collector);
    }

    #endregion

    #region Log

    [Fact]
    public void Log_AddsEntryToInternalStorage()
    {
        // Arrange
        var entry = new LogEntry(default, LogLevel.Information, "Test", null, "message", _testTime);

        // Act
        _collector.Log(entry);

        // Assert
        var result = _collector.GetLogEntries();
        Assert.Single(result.Data);
    }

    [Fact]
    public void Log_EntriesStoredInFIFOOrder()
    {
        // Arrange
        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 1);
        var entry1 = new LogEntry(default, LogLevel.Information, "Test", null, "first", _testTime);

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 2);
        var entry2 = new LogEntry(default, LogLevel.Debug, "Test", null, "second", _testTime);

        // Act
        _collector.Log(entry1);
        _collector.Log(entry2);

        // Assert
        var result = _collector.GetLogEntries();
        Assert.Equal("first", result.Data[0].Message);
        Assert.Equal("second", result.Data[1].Message);
    }

    [Fact]
    public void Log_TriggersCapacityEviction()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = 3 });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 1);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "one", _testTime));

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 2);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "two", _testTime));

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 3);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "three", _testTime));

        // Act
        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 4);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "four", _testTime));

        // Assert
        var result = collector.GetLogEntries();
        Assert.Equal(3, result.Data.Count);
        Assert.Equal("two", result.Data[0].Message);
    }

    [Fact]
    public void Log_AtCapacityLimit_DoesNotTriggersCapacityEviction()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = 2 });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 1);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "one", _testTime));

        // Act
        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 2);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "two", _testTime));

        // Assert
        var result = collector.GetLogEntries();
        Assert.Equal(2, result.Data.Count);
    }

    [Fact]
    public void Log_TriggersTimeBasedEviction()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = int.MaxValue, LogRetentionPeriod = TimeSpan.FromMinutes(5) });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 0);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "old", new DateTime(2025, 1, 1, 0, 0, 0)));

        // Act
        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 6, 0);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "new", new DateTime(2025, 1, 1, 0, 6, 0)));

        // Assert
        var result = collector.GetLogEntries();
        Assert.Single(result.Data);
        Assert.Equal("new", result.Data[0].Message);
    }

    [Fact]
    public void Log_NoEvictionWhenUnderLimit()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = 10 });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        for (var i = 0; i < 5; i++)
        {
            collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, $"msg{i}", _testTime));
        }

        // Act
        var result = collector.GetLogEntries();

        // Assert
        Assert.Equal(5, result.Data.Count);
    }

    #endregion

    #region GetLogEntries

    [Fact]
    public void GetLogEntries_ReturnsAllEntries_WhenTakeExceedsCount()
    {
        // Arrange
        _collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "one", _testTime));
        _collector.Log(new LogEntry(default, LogLevel.Debug, "Test", null, "two", _testTime));

        // Act
        var result = _collector.GetLogEntries(skip: 0, take: 100);

        // Assert
        Assert.Equal(2, result.Data.Count);
    }

    [Fact]
    public void GetLogEntries_ReturnsCorrectPage_WithSkip()
    {
        // Arrange
        _collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "one", _testTime));
        _collector.Log(new LogEntry(default, LogLevel.Debug, "Test", null, "two", _testTime));
        _collector.Log(new LogEntry(default, LogLevel.Error, "Test", null, "three", _testTime));

        // Act
        var result = _collector.GetLogEntries(skip: 1, take: 1);

        // Assert
        Assert.Single(result.Data);
        Assert.Equal("two", result.Data[0].Message);
    }

    [Fact]
    public void GetLogEntries_RespectsTakeLimit()
    {
        // Arrange
        for (var i = 0; i < 5; i++)
        {
            _collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, $"msg{i}", _testTime));
        }

        // Act
        var result = _collector.GetLogEntries(skip: 0, take: 3);

        // Assert
        Assert.Equal(3, result.Data.Count);
    }

    [Theory]
    [InlineData(9999)]
    [InlineData(-1)]
    public void GetLogEntries_ClampsTakeToAvailableEntries(int take)
    {
        // Arrange
        _collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "only", _testTime));

        var expectedTake = take < 0 ? 0 : 1;

        // Act
        var result = _collector.GetLogEntries(skip: 0, take: take);

        // Assert
        if (take <= 0)
        {
            Assert.Empty(result.Data);
        }
        else
        {
            Assert.Single(result.Data);
        }
        Assert.Equal(expectedTake, result.Take);
    }

    [Fact]
    public void GetLogEntries_ReturnsCorrectSkip()
    {
        // Arrange
        for (var i = 0; i < 7; i++)
        {
            _collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, $"msg{i}", _testTime));
        }

        // Act
        var result = _collector.GetLogEntries(skip: 2, take: 3);

        // Assert
        Assert.Equal(3, result.Data.Count);
        Assert.Equal("msg2", result.Data[0].Message);
    }

    [Fact]
    public void GetLogEntries_EmptyCollector_ReturnsEmpty()
    {
        // Arrange & Act
        var result = _collector.GetLogEntries();

        // Assert
        Assert.Empty(result.Data);
        Assert.Equal(0, result.Total);
    }

    [Fact]
    public void GetLogEntries_TriggersCleanLogsBeforeReturning()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = 2 });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 1);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "one", _testTime));

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 2);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "two", _testTime));

        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 0, 3);
        collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, "three", _testTime));

        // Act - eviction removes "one", so GetLogEntries sees only 2
        var result = collector.GetLogEntries();

        // Assert
        Assert.Equal(2, result.Data.Count);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void GetLogEntries_AllEntriesExpired_ReturnsEmpty()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = int.MaxValue, LogRetentionPeriod = TimeSpan.FromMinutes(5) });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        for (var i = 0; i < 3; i++)
        {
            collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, $"msg{i}", new DateTime(2025, 1, 1, 0, 0, 0)));
        }

        // Act
        _timeProvider.CurrentTime = new DateTime(2025, 1, 1, 0, 6, 0);
        var result = collector.GetLogEntries();

        // Assert
        Assert.Empty(result.Data);
    }

    [Fact]
    public void Log_RapidFireLogging_MultipleEvictions()
    {
        // Arrange
        var options = new Mock<IOptions<PetraLoggingOptions>>();
        options.Setup(m => m.Value).Returns(new PetraLoggingOptions { MaxLogRetentionCapacity = 2, LogRetentionPeriod = TimeSpan.FromMinutes(1) });
        var collector = new PetraLogCollector(_timeProvider, options.Object);

        // Act
        for (var i = 0; i < 10; i++)
        {
            var t = _testTime.AddSeconds(15 * (i + 1));
            _timeProvider.CurrentTime = t;
            collector.Log(new LogEntry(default, LogLevel.Information, "Test", null, $"msg{i}", t));
        }

        // Assert
        var result = collector.GetLogEntries();
        Assert.Equal(2, result.Data.Count);
    }

    #endregion
}
