using Godot;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OSK.Petra.Godot.Logging.Options;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Ports;

namespace OSK.Petra.Godot.Logging.Internal.Services;

internal class GodotConsoleLogSink(IOptions<GodotLoggingOptions> options): ILogSink
{
    #region ILogSink

    public void Log(LogEntry entry)
        => GD.PrintRich(GetLogMessage(entry, options.Value));

    #endregion

    #region Helpers

    internal static string GetLogMessage(LogEntry entry, GodotLoggingOptions options)
        => options.CustomRichTextFormatter is null
            ? $"[color={GetLogColor(entry.LogLevel, options).ToHtml()}][{entry.TimeStamp:HH:mm:ss}] [b] {$"[{entry.LogLevel}]",-4} {$"[{entry.Category}]"} [/b] | {entry.Message} [/color]"
            : options.CustomRichTextFormatter(entry, GetLogColor(entry.LogLevel, options));

    internal static Color GetLogColor(LogLevel logLevel, GodotLoggingOptions options)
        => options.LogColorOverrides.TryGetValue(logLevel, out var color)
            ? color
            : GetDefaultColor(logLevel);

    private static Color GetDefaultColor(LogLevel logLevel)
        => logLevel switch
        {
            LogLevel.Trace => Colors.Gray,
            LogLevel.Debug => Colors.SlateGray,
            LogLevel.Information => Colors.Turquoise,
            LogLevel.Warning => Colors.Gold,
            LogLevel.Error => Colors.OrangeRed,
            LogLevel.Critical => Colors.Red,
            _ => Colors.White
        };

    #endregion
}
