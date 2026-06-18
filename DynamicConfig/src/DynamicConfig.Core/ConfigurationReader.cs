using DynamicConfig.Core.Abstractions;
using DynamicConfig.Core.Conversion;
using DynamicConfig.Core.Models;
using DynamicConfig.Core.Storage;

namespace DynamicConfig.Core;

public sealed class ConfigurationReader : IDisposable
{
    private readonly string _applicationName;
    private readonly IConfigurationRepository _repository;
    private readonly int _refreshTimerIntervalInMs;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    private volatile IReadOnlyDictionary<string, ConfigurationItem> _cache =
        new Dictionary<string, ConfigurationItem>(StringComparer.OrdinalIgnoreCase);

    private Task? _refreshTask;
    private bool _disposed;

    public ConfigurationReader(
        string applicationName,
        string connectionString,
        int refreshTimerIntervalInMs)
        : this(
            applicationName,
            connectionString,
            refreshTimerIntervalInMs,
            new PostgresConfigurationRepository(connectionString))
    {
    }

    internal ConfigurationReader(
        string applicationName,
        string connectionString,
        int refreshTimerIntervalInMs,
        IConfigurationRepository repository)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationName);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        if (refreshTimerIntervalInMs <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(refreshTimerIntervalInMs),
                "Refresh interval must be greater than zero.");
        }

        _applicationName = applicationName;
        _repository = repository;
        _refreshTimerIntervalInMs = refreshTimerIntervalInMs;

        RefreshAsync(CancellationToken.None).GetAwaiter().GetResult();
        _refreshTask = Task.Run(() => RefreshLoopAsync(_cancellationTokenSource.Token));
    }

    public T GetValue<T>(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var snapshot = _cache;
        if (!snapshot.TryGetValue(key, out var item))
        {
            throw new KeyNotFoundException(
                $"Configuration key '{key}' was not found for application '{_applicationName}'.");
        }

        return ConfigurationTypeConverter.Convert<T>(item);
    }

    private async Task RefreshLoopAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(_refreshTimerIntervalInMs));

        while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
        {
            await RefreshAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var items = await _repository
                .GetActiveByApplicationAsync(_applicationName, cancellationToken)
                .ConfigureAwait(false);

            var nextCache = items.ToDictionary(
                item => item.Name,
                item => item,
                StringComparer.OrdinalIgnoreCase);

            _cache = nextCache;
        }
        catch
        {
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cancellationTokenSource.Cancel();

        try
        {
            _refreshTask?.Wait(TimeSpan.FromSeconds(2));
        }
        catch (AggregateException)
        {
            // Background refresh cancellation is expected during dispose.
        }

        _cancellationTokenSource.Dispose();
        _refreshLock.Dispose();
    }
}
