# OSK.Petra.Logging

Logging for games, through the standard .NET `ILogger`. It sends each log to any number of log sinks, such as the Godot console or a file, and can
keep recent logs in memory, so a game can show them while it runs.

## Packages

| Package | What it contains |
|---|---|
| `OSK.Petra.Logging` | The engine-agnostic logging provider, log sinks and log collection |
| `OSK.Petra.Godot.Logging` | Prints logs to the Godot console |

## Concepts

- `ILogger<T>`: The standard .NET logger that the game's code writes to.
- `ILogSink`: Receives every log, to print it, save it or send it somewhere. Add as many as you need.
- `ILogCollector`: Keeps recent logs in memory, so they can be read while the game runs.
- `LogEntry`: A single log, with its level, category, message, exception and local time.

## Getting started in Godot

Add the logging services. Logs are then printed to the Godot console, with a color for each level:

```csharp
services.AddGodotLogging();
```

Any service can then use a logger:

```csharp
public class EnemySpawner(ILogger<EnemySpawner> logger)
{
    public void Spawn(string enemy) => logger.LogInformation("Spawned {Enemy}", enemy);
}
```

To change the colors or the format, set the `GodotLoggingOptions`:

```csharp
services.AddGodotLogging(options =>
{
    options.LogColorOverrides[LogLevel.Warning] = Colors.Orange;
    options.CustomRichTextFormatter = (entry, color) => $"[color={color.ToHtml()}]{entry.Category}: {entry.Message} {entry.Exception}[/color]";
});
```

The default format doesn't include the exception of a log, so use a format such as this one to see it in the console.

## Getting started in other engines

Add the Petra provider, and a log sink for the output of the engine:

```csharp
services.AddLogging(builder => builder.AddPetraLogging());
services.AddSingleton<ILogSink, FileLogSink>();
```

`AddPetraLogging` can also be called on the services directly, but `AddLogging` is still needed for loggers to be available.

## Choosing what is logged

Only logs of level `Information` and above are logged by default, as is standard in .NET. To change the level, for all logs or only for some categories:

```csharp
services.AddLogging(builder => builder
    .SetMinimumLevel(LogLevel.Debug)
    .AddFilter("MyGame.Ai", LogLevel.Warning));
```

The level applies to every sink and the collector. See [Logging in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/overview)
for more ways to filter logs.

## Adding a log sink

Implement `ILogSink` to handle logs in your own way:

```csharp
public class FileLogSink : ILogSink
{
    public void Log(LogEntry entry)
        => File.AppendAllText("game.log", $"[{entry.TimeStamp:T}] {entry.LogLevel} {entry.Category}: {entry.Message} {entry.Exception}\n");
}
```

```csharp
services.AddSingleton<ILogSink, FileLogSink>();
```

Register it as a singleton if it holds on to something, such as an open file. A transient sink is created again for each log category.

## Showing logs in the game

The collector doesn't keep any logs until you set how many to keep:

```csharp
services.AddGodotLogging(options =>
{
    options.MaxLogRetentionCapacity = 500;
    options.LogRetentionPeriod = TimeSpan.FromMinutes(10);
});
```

`AddPetraLogging` has the same two options. The period is optional, and only shortens how long logs are kept. Inject the `ILogCollector` to read
them, one page at a time:

```csharp
var page = logCollector.GetLogEntries(skip: 0, take: 50);
foreach (var entry in page.Data)
{
    console.AddLine(entry.Message);
}
```

Logs are in the order they were logged, oldest first. `page.Total` is the number of logs that are kept.

## Good to know

- Other logging providers, such as `AddConsole` or `AddDebug`, can be used alongside Petra's.
- Log scopes aren't supported. Calling `BeginScope` is safe, but has no effect.

# Documentation
A [Docs Page](https://opensourcekingdom.github.io/OSK.Petra.Logging/index.html) is available to help with code search

# Contributions and Issues
Any and all contributions are appreciated! Please be sure to follow the branch naming convention OSK-{issue number}-{deliminated}-{branch}-{name} as current workflows rely on it for automatic issue closure. Please submit issues for discussion and tracking using the github issue tracker.
