namespace DynamicConfig.AdminWeb.Data;

public sealed class ConfigurationItemEntity
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Value { get; set; }
    public bool IsActive { get; set; }
    public required string ApplicationName { get; set; }
    public DateTime UpdatedAt { get; set; }
}
