using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Logging.Internal.Services;

internal class PetraLoggerProvider(IServiceProvider serviceProvider) : ILoggerProvider
{
    #region ILoggerProvider

    public ILogger CreateLogger(string categoryName)
        => ActivatorUtilities.CreateInstance<PetraLogger>(serviceProvider, categoryName);

    public void Dispose()
    {
        // Nothing to release: the provider does not own the loggers' collector, sinks, or time provider
    }

    #endregion
}
