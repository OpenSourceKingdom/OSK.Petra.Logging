using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Logging.Internal.Services;

internal class PetraLogger(string category, ILogCollector logCollector, IEnumerable<ILogSink> logSinks, ITimeProvider timeProvider) : ILogger
{
    #region ILogger

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        => NoOpScope.Instance;

    public bool IsEnabled(LogLevel logLevel)
        => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        var message = formatter(state, exception);
        var entry = new LogEntry(eventId, logLevel, category, exception, message, timeProvider.GetTime());

        logCollector.Log(entry);
        foreach (var sink in logSinks)
        {
            sink.Log(entry);
        }
    }

    #endregion

    #region Helpers

    // Scopes are not supported, so callers get a shared scope whose disposal does nothing
    private sealed class NoOpScope : IDisposable
    {
        public static readonly NoOpScope Instance = new();

        #region IDisposable

        public void Dispose()
        {
        }

        #endregion
    }

    #endregion
}
