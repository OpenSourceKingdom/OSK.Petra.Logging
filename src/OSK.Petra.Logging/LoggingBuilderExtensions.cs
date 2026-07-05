using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Internal.Services;
using OSK.Petra.Logging.Options;
using System;

namespace OSK.Petra.Logging;

public static class LoggingBuilderExtensions
{
    public static ILoggingBuilder AddPetraLogging(this ILoggingBuilder builder)
        => builder.AddPetraLogging(_ => { });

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
