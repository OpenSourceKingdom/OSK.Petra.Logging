using OSK.Hexagonal.MetaData;
using OSK.Petra.Logging.Models;

namespace OSK.Petra.Logging.Ports;

/// <summary>
/// A log sink that handles and processes logs while using the petra logger provider
/// </summary>
[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided, HexagonalIntegrationType.ConsumerOptional)]
public interface ILogSink
{
    /// <summary>
    /// Log a given entry with the sink
    /// </summary>
    /// <param name="entry">The log data to proces</param>
    void Log(LogEntry entry);
}
