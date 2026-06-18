using DynamicConfig.AdminWeb.Data;
using DynamicConfig.AdminWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace DynamicConfig.AdminWeb.Services;

public sealed class ConfigurationItemService
{
    private readonly ConfigurationDbContext _dbContext;

    public ConfigurationItemService(ConfigurationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ConfigurationItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.ConfigurationItems
            .AsNoTracking()
            .OrderBy(x => x.ApplicationName)
            .ThenBy(x => x.Name)
            .Select(x => ToDto(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<ConfigurationItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.ConfigurationItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is null ? null : ToDto(entity);
    }

    public async Task<ConfigurationItemDto> CreateAsync(
        CreateConfigurationItemRequest request,
        CancellationToken cancellationToken)
    {
        var entity = new ConfigurationItemEntity
        {
            Name = request.Name.Trim(),
            Type = request.Type.Trim().ToLowerInvariant(),
            Value = request.Value,
            IsActive = request.IsActive,
            ApplicationName = request.ApplicationName.Trim(),
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.ConfigurationItems.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(entity);
    }

    public async Task<ConfigurationItemDto?> UpdateAsync(
        int id,
        UpdateConfigurationItemRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _dbContext.ConfigurationItems
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Type = request.Type.Trim().ToLowerInvariant();
        entity.Value = request.Value;
        entity.IsActive = request.IsActive;
        entity.ApplicationName = request.ApplicationName.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    private static ConfigurationItemDto ToDto(ConfigurationItemEntity entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.Type,
            entity.Value,
            entity.IsActive,
            entity.ApplicationName,
            entity.UpdatedAt);
}
