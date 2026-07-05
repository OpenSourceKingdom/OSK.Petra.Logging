using OSK.Operations.Outputs.Models;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Options;

namespace OSK.Petra.Logging.Ports;

/// <summary>
/// A log collector that stores and retrieves logs. Used with a <see cref="PetraLoggingOptions"/> to fine tune specific log settings with the collector.
/// These logs can then be retrieved at runtime for various needs, namely showing in-game logging for developers or similar needs
/// </summary>
public interface ILogCollector: ILogSink
{
    /// <summary>
    /// Gets a page of log entries from the collector
    /// </summary>
    /// <param name="skip">The logs to skip</param>
    /// <param name="take">The total number of logs to take</param>
    /// <returns>A page of <see cref="LogEntry"/></returns>
    PaginatedOutput<LogEntry> GetLogEntries(int skip = 0, int take = 100);
}
