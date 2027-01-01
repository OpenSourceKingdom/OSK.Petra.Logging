using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OSK.Petra.Godot.Logging.Internal.Services;
using OSK.Petra.Godot.Logging.Options;
using OSK.Petra.Logging;
using OSK.Petra.Logging.Options;
using OSK.Petra.Logging.Ports;
using System;

namespace OSK.Petra.Godot.Logging;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Logging related services for the Petra Logging framework and game suite, with default settings for logging in Godot
    /// </summary>
    /// <param name="services">The services to add the DI to</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddGodotLogging(this IServiceCollection services)
        => services.AddGodotLogging(options => { });

    /// <summary>
    /// Adds Logging related services for the Petra Logging framework and game suite, with default settings for logging in Godot
    /// </summary>
    /// <param name="services">The services to add the DI to</param>
    /// <param name="configurator">The configurator to configure godot logging</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddGodotLogging(this IServiceCollection services, Action<GodotLoggingOptions> configurator)
    {
        ArgumentNullException.ThrowIfNull(configurator);

        services.Configure(configurator);
        services.AddSingleton<IOptions<PetraLoggingOptions>>(sp =>
        {
            var godot = sp.GetRequiredService<IOptions<GodotLoggingOptions>>();
            return new OptionsWrapper<PetraLoggingOptions>(godot.Value);
        });

        services.TryAddEnumerable(ServiceDescriptor.Transient<ILogSink, GodotConsoleLogSink>());

        services
            .AddLogging(builder =>
            {
                builder.AddPetraLogging();
            });

        return services;
    }
}
