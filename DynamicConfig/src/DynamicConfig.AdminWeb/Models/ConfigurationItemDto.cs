namespace DynamicConfig.AdminWeb.Models;

public sealed record ConfigurationItemDto(
    int Id,
    string Name,
    string Type,
    string Value,
    bool IsActive,
    string ApplicationName,
    DateTime UpdatedAt);

public sealed record CreateConfigurationItemRequest(
    string Name,
    string Type,
    string Value,
    bool IsActive,
    string ApplicationName);

public sealed record UpdateConfigurationItemRequest(
    string Name,
    string Type,
    string Value,
    bool IsActive,
    string ApplicationName);
