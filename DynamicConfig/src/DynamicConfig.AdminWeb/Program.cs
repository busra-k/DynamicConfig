using DynamicConfig.AdminWeb.Data;
using DynamicConfig.AdminWeb.Endpoints;
using DynamicConfig.AdminWeb.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

builder.Services.AddDbContext<ConfigurationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ConfigurationItemService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
    await dbContext.Database.MigrateAsync();
    await SeedDataAsync(dbContext);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapConfigurationEndpoints();

app.Run();

static async Task SeedDataAsync(ConfigurationDbContext dbContext)
{
    var now = DateTime.UtcNow;

    var seedItems = new[]
    {
        // SERVICE-A: E-ticaret sitesi ayarları
        new ConfigurationItemEntity { Name = "SiteName", Type = "string", Value = "soty.io", IsActive = true, ApplicationName = "SERVICE-A", UpdatedAt = now },
        new ConfigurationItemEntity { Name = "SupportEmail", Type = "string", Value = "destek@soty.io", IsActive = true, ApplicationName = "SERVICE-A", UpdatedAt = now },
        new ConfigurationItemEntity { Name = "MaxItemCount", Type = "int", Value = "50", IsActive = true, ApplicationName = "SERVICE-A", UpdatedAt = now },
        new ConfigurationItemEntity { Name = "MinOrderAmount", Type = "double", Value = "149.90", IsActive = true, ApplicationName = "SERVICE-A", UpdatedAt = now },
        
        // SERVICE-B: Sepet ayarları
        new ConfigurationItemEntity { Name = "IsBasketEnabled", Type = "bool", Value = "1", IsActive = true, ApplicationName = "SERVICE-B", UpdatedAt = now },
        new ConfigurationItemEntity { Name = "MaxBasketItems", Type = "int", Value = "100", IsActive = true, ApplicationName = "SERVICE-B", UpdatedAt = now },
        new ConfigurationItemEntity { Name = "TaxRate", Type = "double", Value = "20.0", IsActive = true, ApplicationName = "SERVICE-B", UpdatedAt = now },
    };

    var existingKeys = await dbContext.ConfigurationItems
        .Select(x => new { x.ApplicationName, x.Name })
        .ToListAsync();

    var existingSet = existingKeys
        .Select(x => $"{x.ApplicationName}:{x.Name}")
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    var itemsToAdd = seedItems
        .Where(item => !existingSet.Contains($"{item.ApplicationName}:{item.Name}"))
        .ToList();

    if (itemsToAdd.Count == 0)
    {
        return;
    }

    dbContext.ConfigurationItems.AddRange(itemsToAdd);
    await dbContext.SaveChangesAsync();
}
