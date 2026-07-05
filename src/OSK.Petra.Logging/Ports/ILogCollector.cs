using OSK.Operations.Outputs.Models;
using OSK.Petra.Logging.Models;

namespace OSK.Petra.Logging.Ports;

public interface ILogCollector: ILogSink
{
    PaginatedOutput<LogEntry> GetLogEntries(int skip = 0, int take = 100);
}
