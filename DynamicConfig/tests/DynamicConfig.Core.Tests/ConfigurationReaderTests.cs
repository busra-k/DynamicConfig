using DynamicConfig.Core;
using DynamicConfig.Core.Models;
using DynamicConfig.Core.Tests.Fakes;

namespace DynamicConfig.Core.Tests;

public class ConfigurationReaderTests
{
    [Fact]
    public void GetValue_ReturnsOnlyActiveItemsForApplication()
    {
        var repository = new FakeConfigurationRepository((applicationName, _) =>
        {
            Assert.Equal("SERVICE-A", applicationName);

            IReadOnlyList<ConfigurationItem> items =
            [
                new()
                {
                    Id = 1,
                    Name = "SiteName",
                    Type = "string",
                    Value = "soty.io",
                    IsActive = true,
                    ApplicationName = "SERVICE-A",
                    UpdatedAt = DateTime.UtcNow
                }
            ];

            return Task.FromResult(items);
        });

        using var reader = new ConfigurationReader(
            "SERVICE-A",
            "Host=localhost;Database=test",
            60_000,
            repository);

        var value = reader.GetValue<string>("SiteName");

        Assert.Equal("soty.io", value);
    }

    [Fact]
    public void GetValue_UsesLastSuccessfulCache_WhenStorageFailsOnRefresh()
    {
        var callCount = 0;

        var repository = new FakeConfigurationRepository((_, _) =>
        {
            callCount++;

            if (callCount == 1)
            {
                IReadOnlyList<ConfigurationItem> items =
                [
                    new()
                    {
                        Id = 1,
                        Name = "SiteName",
                        Type = "string",
                        Value = "soty.io",
                        IsActive = true,
                        ApplicationName = "SERVICE-A",
                        UpdatedAt = DateTime.UtcNow
                    }
                ];

                return Task.FromResult(items);
            }

            throw new InvalidOperationException("Storage is unavailable.");
        });

        using var reader = new ConfigurationReader(
            "SERVICE-A",
            "Host=localhost;Database=test",
            50,
            repository);

        Thread.Sleep(200);

        var value = reader.GetValue<string>("SiteName");

        Assert.Equal("soty.io", value);
        Assert.True(callCount > 1);
    }

    [Fact]
    public void GetValue_Throws_WhenKeyDoesNotExist()
    {
        var repository = new FakeConfigurationRepository((_, _) =>
            Task.FromResult<IReadOnlyList<ConfigurationItem>>([]));

        using var reader = new ConfigurationReader(
            "SERVICE-A",
            "Host=localhost;Database=test",
            60_000,
            repository);

        Assert.Throws<KeyNotFoundException>(() => reader.GetValue<string>("MissingKey"));
    }
}
