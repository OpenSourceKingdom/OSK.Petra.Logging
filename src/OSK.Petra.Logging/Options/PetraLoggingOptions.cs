using OSK.Petra.Logging.Ports;
using System;

namespace OSK.Petra.Logging.Options;

/// <summary>
/// Specific options associated with the Petra logging system
/// </summary>
public class PetraLoggingOptions
{
    #region Variables

    /// <summary>
    /// The total number of logs to retain in a <see cref="ILogCollector"/>. Once the limit has been reached, logs will be removed to keep within the limit.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Defaults to 0, so no log history is kept unless a capacity is set; retaining logs is opt-in.</item>
    /// </list>
    /// </remarks>
    public int MaxLogRetentionCapacity { get; set; }

    /// <summary>
    /// A retention period for the logs; i.e. logs will be cleaned and logs outside this time period will be removed
    /// </summary>
    public TimeSpan? LogRetentionPeriod { get; set; }

    #endregion
}
