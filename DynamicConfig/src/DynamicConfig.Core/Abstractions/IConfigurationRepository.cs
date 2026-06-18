using DynamicConfig.Core.Models;

namespace DynamicConfig.Core.Abstractions;

public interface IConfigurationRepository
{
    Task<IReadOnlyList<ConfigurationItem>> GetActiveByApplicationAsync(
        string applicationName,
        CancellationToken cancellationToken = default);
}
