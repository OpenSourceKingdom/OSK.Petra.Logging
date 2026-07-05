using OSK.Petra.Logging.Ports;
using System;

namespace OSK.Petra.Logging.Internal.Services;

internal class DefaultTimeProvider : ITimeProvider
{
    #region ITimeProvider

    public DateTime GetTime()
        => DateTime.Now;

    #endregion
}
