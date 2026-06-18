using DynamicConfig.AdminWeb.Models;
using DynamicConfig.AdminWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicConfig.AdminWeb.Endpoints;

public static class ConfigurationEndpoints
{
    public static void MapConfigurationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/configurations");

        group.MapGet("/", async (ConfigurationItemService service, CancellationToken cancellationToken) =>
        {
            var items = await service.GetAllAsync(cancellationToken);
            return Results.Ok(items);
        });

        group.MapGet("/{id:int}", async (
            int id,
            ConfigurationItemService service,
            CancellationToken cancellationToken) =>
        {
            var item = await service.GetByIdAsync(id, cancellationToken);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        group.MapPost("/", async (
            [FromBody] CreateConfigurationItemRequest request,
            ConfigurationItemService service,
            CancellationToken cancellationToken) =>
        {
            var created = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/configurations/{created.Id}", created);
        });

        group.MapPut("/{id:int}", async (
            int id,
            [FromBody] UpdateConfigurationItemRequest request,
            ConfigurationItemService service,
            CancellationToken cancellationToken) =>
        {
            var updated = await service.UpdateAsync(id, request, cancellationToken);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        });
    }
}
