using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using OSK.Petra.Logging.Internal.Services;

namespace OSK.Petra.Logging.UnitTests;

public class ServiceCollectionExtensionsTests
{
    #region Variables

    private readonly ServiceCollection _services;

    #endregion

    #region Constructors

    public ServiceCollectionExtensionsTests()
    {
        _services = new ServiceCollection();
    }

    #endregion

    #region AddPetraLogging

    [Fact]
    public void AddPetraLogging_OtherLoggerProviderAlreadyRegistered_RegistersBothProviders()
    {
        // Arrange
        var otherProvider = Mock.Of<ILoggerProvider>();
        _services.AddSingleton(otherProvider);

        // Act
        _services.AddPetraLogging();

        // Assert
        var providers = _services.BuildServiceProvider().GetServices<ILoggerProvider>().ToList();
        Assert.Equal(2, providers.Count);
        Assert.Contains(otherProvider, providers);
        Assert.Single(providers, provider => provider is PetraLoggerProvider);
    }

    [Fact]
    public void AddPetraLogging_PetraLoggingAlreadyAdded_RegistersProviderOnce()
    {
        // Arrange
        _services.AddPetraLogging();

        // Act
        _services.AddPetraLogging();

        // Assert
        var providers = _services.BuildServiceProvider().GetServices<ILoggerProvider>();
        Assert.IsType<PetraLoggerProvider>(Assert.Single(providers));
    }

    #endregion
}
