using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Internal.Services;
using OSK.Petra.Logging.Options;
using OSK.Petra.Logging.Ports;
using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Logging;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPetraLogging(this IServiceCollection services)
        => services.AddPetraLogging(_ => { });

    public static IServiceCollection AddPetraLogging(this IServiceCollection services, Action<PetraLoggingOptions> configurator)
    {
        if (configurator is null)
        {
            throw new ArgumentNullException(nameof(configurator));
        }

        services.TryAddSingleton<ILoggerProvider, PetraLoggerProvider>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ILogSink, PetraLogCollector>());
        services.Configure(configurator);

        return services;
    }
}
