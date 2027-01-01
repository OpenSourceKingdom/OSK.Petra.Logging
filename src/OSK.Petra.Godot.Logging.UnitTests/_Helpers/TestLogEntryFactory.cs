using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Models;

namespace OSK.Petra.Godot.Logging.UnitTests._Helpers;

public static class TestLogEntryFactory
{
    public static LogEntry Create(
        LogLevel logLevel = LogLevel.Information,
        string? category = "TestCategory",
        string? message = "Test message",
        DateTime? timestamp = null)
    {
        return new LogEntry(
            eventId: default,
            logLevel: logLevel,
            category: category ?? "TestCategory",
            exception: null,
            formattedMessage: message ?? "Test message",
            timeStamp: timestamp ?? DateTime.Now);
    }
}
