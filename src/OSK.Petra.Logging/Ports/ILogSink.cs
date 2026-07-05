using OSK.Petra.Logging.Models;

namespace OSK.Petra.Logging.Ports;

public interface ILogSink
{
    void Log(LogEntry entry);
}
