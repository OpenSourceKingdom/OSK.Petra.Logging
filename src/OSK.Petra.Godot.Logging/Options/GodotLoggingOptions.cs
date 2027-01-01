using Godot;
using Microsoft.Extensions.Logging;
using OSK.Petra.Logging.Models;
using OSK.Petra.Logging.Options;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Godot.Logging.Options;

/// <summary>
/// Godot logging options that also serve as the <see cref="PetraLoggingOptions"/>
/// </summary>
public class GodotLoggingOptions: PetraLoggingOptions
{
    /// <summary>
    /// A custom text formatter, utilized with the GD Print Rich Text call
    /// </summary>
    public Func<LogEntry, Color, string>? CustomRichTextFormatter { get; set; }

    /// <summary>
    /// A set of color overrides for the log level
    /// </summary>
    public Dictionary<LogLevel, Color> LogColorOverrides { get; set; } = [];
}
