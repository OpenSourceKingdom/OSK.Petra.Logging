using Microsoft.Extensions.Logging;
using System;

namespace OSK.Petra.Logging.Models;

/// <summary>
/// Represents a log entry in the system
/// </summary>
/// <param name="eventId">The log event id</param>
/// <param name="logLevel">The level the log is logged at</param>
/// <param name="category">A category for the log</param>
/// <param name="exception">An exception, if one was raised</param>
/// <param name="formattedMessage">The log message to record</param>
/// <param name="timeStamp">The time the log entry was created</param>
public readonly struct LogEntry(EventId eventId, LogLevel logLevel, string category, Exception? exception, string formattedMessage, DateTime timeStamp)
{
    #region Variables

    /// <summary>
    /// The log event id
    /// </summary>
    public EventId Id { get; } = eventId;

    /// <summary>
    /// The level the log is logged at
    /// </summary>
    public LogLevel LogLevel { get; } = logLevel;

    /// <summary>
    /// A category for the log
    /// </summary>
    public string Category { get; } = category;

    /// <summary>
    /// An exception, if one was raised
    /// </summary>
    public Exception? Exception { get; } = exception;

    /// <summary>
    /// The log message to record
    /// </summary>
    public string Message { get; } = formattedMessage;

    /// <summary>
    /// The time the log entry was created
    /// </summary>
    public DateTime TimeStamp { get; } = timeStamp;

    #endregion
}
