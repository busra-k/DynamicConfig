namespace DynamicConfig.Core.Models;

public sealed class ConfigurationItem
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Value { get; init; }
    public bool IsActive { get; init; }
    public required string ApplicationName { get; init; }
    public DateTime UpdatedAt { get; init; }
}
