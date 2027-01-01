using Godot;
using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Models;
using OSK.Petra.Godot.Logging.Options;
using OSK.Petra.Godot.Logging.Internal.Services;

namespace OSK.Petra.Godot.Logging.UnitTests.Internal.Services;

public class GodotConsoleLogSinkTests
{
    #region Variables

    private static readonly DateTime FixedTimestamp = new(2026, 7, 5, 14, 30, 45);

    #endregion

    #region GetLogMessage

    [Theory]
    [InlineData(LogLevel.Trace)]
    [InlineData(LogLevel.Debug)]
    [InlineData(LogLevel.Information)]
    [InlineData(LogLevel.Warning)]
    [InlineData(LogLevel.Error)]
    [InlineData(LogLevel.Critical)]
    public void GetLogMessage_WithDefaultFormatter_ReturnsRichTextFormat(LogLevel logLevel)
    {
        // Arrange
        LogEntry entry = new(
            eventId: default,
            logLevel: logLevel,
            category: "TestCat",
            exception: null,
            formattedMessage: "Hello World",
            timeStamp: FixedTimestamp);
        GodotLoggingOptions options = new();

        // Act
        string result = GodotConsoleLogSink.GetLogMessage(entry, options);

        // Assert
        Color expectedColor = GetDefaultColor(logLevel);
        
        Assert.StartsWith($"[color={expectedColor.ToHtml()}]", result);
        Assert.Contains("[14:30:45]", result);
        Assert.Contains("[b] ", result);
        Assert.Contains($"] [{logLevel}] [TestCat] [/b] | Hello World [/color]", result);
    }

    [Fact]
    public void GetLogMessage_WithCustomFormatter_UsesCustomFormat()
    {
        // Arrange
        LogEntry entry = new(
            eventId: default,
            logLevel: LogLevel.Information,
            category: "TestCat",
            exception: null,
            formattedMessage: "Hello World",
            timeStamp: FixedTimestamp);
        GodotLoggingOptions options = new()
        {
            CustomRichTextFormatter = (e, c) => $"CUSTOM:{e.LogLevel}:{c.ToHtml()}"
        };

        // Act
        string result = GodotConsoleLogSink.GetLogMessage(entry, options);

        // Assert
        Assert.Equal("CUSTOM:Information:40e0d0ff", result);
    }

    #endregion

    #region GetLogColor

    [Theory]
    [InlineData(LogLevel.Trace)]
    [InlineData(LogLevel.Debug)]
    [InlineData(LogLevel.Information)]
    [InlineData(LogLevel.Warning)]
    [InlineData(LogLevel.Error)]
    [InlineData(LogLevel.Critical)]
    public void GetLogColor_WithDefaultOptions_ReturnsDefaultColor(LogLevel logLevel)
    {
        // Arrange
        GodotLoggingOptions options = new();

        // Act
        Color result = GodotConsoleLogSink.GetLogColor(logLevel, options);

        // Assert
        Color expected = GetDefaultColor(logLevel);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetLogColor_WithOverride_UseOverrideColor()
    {
        // Arrange
        GodotLoggingOptions options = new()
        {
            LogColorOverrides = { [LogLevel.Error] = Colors.White }
        };

        // Act
        Color result = GodotConsoleLogSink.GetLogColor(LogLevel.Error, options);

        // Assert
        Assert.Equal(Colors.White, result);
    }

    [Fact]
    public void GetLogColor_WithPartialOverride_UseDefaultForNonOverridden()
    {
        // Arrange
        GodotLoggingOptions options = new()
        {
            LogColorOverrides = { [LogLevel.Error] = Colors.White }
        };

        // Act
        Color result = GodotConsoleLogSink.GetLogColor(LogLevel.Warning, options);

        // Assert
        Assert.Equal(Colors.Gold, result);
    }

    #endregion

    #region Helpers

    private static Color GetDefaultColor(LogLevel logLevel)
        => logLevel switch
        {
            LogLevel.Trace => Colors.Gray,
            LogLevel.Debug => Colors.SlateGray,
            LogLevel.Information => Colors.Turquoise,
            LogLevel.Warning => Colors.Gold,
            LogLevel.Error => Colors.OrangeRed,
            LogLevel.Critical => Colors.Red,
            _ => Colors.White
        };

    #endregion
}
