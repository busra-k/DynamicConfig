using DynamicConfig.Core.Abstractions;
using DynamicConfig.Core.Models;

namespace DynamicConfig.Core.Tests.Fakes;

internal sealed class FakeConfigurationRepository : IConfigurationRepository
{
    private readonly Func<string, CancellationToken, Task<IReadOnlyList<ConfigurationItem>>> _loader;

    public FakeConfigurationRepository(
        Func<string, CancellationToken, Task<IReadOnlyList<ConfigurationItem>>> loader)
    {
        _loader = loader;
    }

    public Task<IReadOnlyList<ConfigurationItem>> GetActiveByApplicationAsync(
        string applicationName,
        CancellationToken cancellationToken = default) =>
        _loader(applicationName, cancellationToken);
}
