using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Internal.Services;
using OSK.Petra.Logging.Options;
using OSK.Petra.Logging.Ports;
using System;

namespace OSK.Petra.Logging;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Add petra logging services, using default <see cref="PetraLoggingOptions"/>
    /// </summary>
    /// <param name="services">The services to add the DI to</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddPetraLogging(this IServiceCollection services)
        => services.AddPetraLogging(_ => { });

    /// <summary>
    /// Add petra logging services, using custom <see cref="PetraLoggingOptions"/>
    /// </summary>
    /// <param name="services">The services to add the DI to</param>
    /// <param name="configurator">The configurator for the options</param>
    /// <returns>The services for chaining</returns>
    /// <exception cref="ArgumentNullException">The configurator can not be null</exception>
    public static IServiceCollection AddPetraLogging(this IServiceCollection services, Action<PetraLoggingOptions> configurator)
    {
        if (configurator is null)
        {
            throw new ArgumentNullException(nameof(configurator));
        }

        services.TryAddSingleton<ILoggerProvider, PetraLoggerProvider>();
        services.TryAddSingleton<ILogCollector, PetraLogCollector>();
        services.TryAddTransient<ITimeProvider, DefaultTimeProvider>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<ILogSink>(sp => sp.GetRequiredService<ILogCollector>()));

        services.Configure(configurator);

        return services;
    }
}
