using System;

namespace OSK.Petra.Logging.Options;

public class PetraLoggingOptions
{
    #region Variables

    public int MaxLogRetentionCapacity { get; set; }

    public TimeSpan? LogRetentionPeriod { get; set; }

    #endregion
}
