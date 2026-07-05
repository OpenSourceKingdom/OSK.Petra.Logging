using System;

namespace OSK.Petra.Logging.Ports;

/// <summary>
/// Provides an abstraction to get the current time from the machine
/// </summary>
public interface ITimeProvider
{
    /// <summary>
    /// Gets the current time from the local machine
    /// </summary>
    /// <returns>The current date time</returns>
    DateTime GetTime();
}
