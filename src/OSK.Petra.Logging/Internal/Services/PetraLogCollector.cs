using Microsoft.Extensions.Options;
using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Options;
using OSK.Petra.Logging.Ports;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Logging.Internal.Services;

internal class PetraLogCollector : ILogCollector
{
    #region Variables

    private readonly ITimeProvider _timeProvider;
    private readonly IOptions<PetraLoggingOptions> _options;
    private readonly List<LogEntry> _logEntries = [];

    #endregion

    #region Constructors

    public PetraLogCollector(ITimeProvider timeProvider, IOptions<PetraLoggingOptions> options)
    {
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        if (options?.Value is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        _options = options;
    }

    #endregion

    #region ILogCollector

    public void Log(LogEntry entry)
    {
        _logEntries.Add(entry);
        CleanLogs();
    }

    public PaginatedOutput<LogEntry> GetLogEntries(int skip = 0, int take = 100)
    {
        CleanLogs();

        take = Math.Min(take, _logEntries.Count - skip);
        take = take < 0
            ? 0
            : take;

        var page = take == _logEntries.Count 
            ? _logEntries 
            : _logEntries.Skip(skip).Take(take);
        return Out.Page(page.ToArray(), skip, take, _logEntries.Count);
    }

    #endregion

    #region Helpers

    private void CleanLogs()
    {
        while (_logEntries.Count > 0 && _logEntries.Count > _options.Value.MaxLogRetentionCapacity)
        {
            _logEntries.RemoveAt(0);
        }

        if (!_options.Value.LogRetentionPeriod.HasValue)
        {
            return;
        }

        var now = _timeProvider.GetTime();
        for (var index = 0; index < _logEntries.Count; index++)
        {
            if (now - _logEntries[index].TimeStamp <= _options.Value.LogRetentionPeriod)
            {
                break;
            }

            _logEntries.RemoveAt(index);
            index--;
        }
    }

    #endregion
}
