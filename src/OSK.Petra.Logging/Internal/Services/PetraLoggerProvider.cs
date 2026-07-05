using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Logging.Internal.Services;

internal class PetraLoggerProvider(IEnumerable<ILogSink> logSinks) : ILoggerProvider
{
    #region ILoggerProvider

    public ILogger CreateLogger(string categoryName)
        => new PetraLogger(categoryName, logSinks);

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    #endregion
}
