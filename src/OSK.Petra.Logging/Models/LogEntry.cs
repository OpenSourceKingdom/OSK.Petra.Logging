using Microsoft.Extensions.Logging;
using System;

namespace OSK.Petra.Logging.Models;

public readonly struct LogEntry(EventId eventId, LogLevel logLevel, string category, Exception? exception, string formattedMessage, DateTime timeStamp)
{
    #region Variables

    public EventId Id { get; } = eventId;

    public LogLevel LogLevel { get; } = logLevel;

    public string Category { get; } = category;

    public Exception? Exception { get; } = exception;

    public string Message { get; } = formattedMessage;

    public DateTime TimeStamp { get; } = timeStamp;

    #endregion
}
