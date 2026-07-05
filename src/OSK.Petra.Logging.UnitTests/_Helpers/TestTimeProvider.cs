using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Ports;

namespace OSK.Petra.Logging.UnitTests._Helpers;

public class TestTimeProvider : ITimeProvider
{
    public DateTime CurrentTime { get; set; }

    public TestTimeProvider(DateTime time) => CurrentTime = time;

    public DateTime GetTime() => CurrentTime;
}
