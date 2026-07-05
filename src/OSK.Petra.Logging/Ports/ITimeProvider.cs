using OSK.Hexagonal.MetaData;
using System;

namespace OSK.Petra.Logging.Ports;

/// <summary>
/// Provides an abstraction to get the current time from the machine
/// </summary>
[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided)]
public interface ITimeProvider
{
    /// <summary>
    /// Gets the current time from the local machine
    /// </summary>
    /// <returns>The current date time</returns>
    DateTime GetTime();
}
