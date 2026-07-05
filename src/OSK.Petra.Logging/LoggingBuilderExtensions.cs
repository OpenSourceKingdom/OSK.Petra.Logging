using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Options;
using System;

namespace OSK.Petra.Logging;

public static class LoggingBuilderExtensions
{
    /// <summary>
    /// Add petra logging services, using default <see cref="PetraLoggingOptions"/>
    /// </summary>
    /// <param name="builder">The builder to add the DI to</param>
    /// <returns>The builder for chaining</returns>
    public static ILoggingBuilder AddPetraLogging(this ILoggingBuilder builder)
        => builder.AddPetraLogging(_ => { });

    /// <summary>
    /// Add petra logging services, using custom <see cref="PetraLoggingOptions"/>
    /// </summary>
    /// <param name="builder">The builder to add the DI to</param>
    /// <param name="configurator">The configurator for the logging options</param>
    /// <returns>The builder for chaining</returns>
    public static ILoggingBuilder AddPetraLogging(this ILoggingBuilder builder, Action<PetraLoggingOptions> configurator)
    {
        if (configurator is null)
        {
            throw new ArgumentNullException(nameof(configurator));
        }

        builder.Services.AddPetraLogging(configurator);

        return builder;
    }   
}
