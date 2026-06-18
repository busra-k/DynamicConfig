using DynamicConfig.Core;

var builder = WebApplication.CreateBuilder(args);

var applicationName = builder.Configuration["ServiceName"] ?? "SERVICE-A";
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");
var refreshInterval = builder.Configuration.GetValue("RefreshTimerIntervalInMs", 5000);

var configurationReader = new ConfigurationReader(applicationName, connectionString, refreshInterval);
builder.Services.AddSingleton(configurationReader);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    applicationName,
    siteName = configurationReader.GetValue<string>("SiteName"),
    maxItemCount = configurationReader.GetValue<int>("MaxItemCount")
}));

app.MapGet("/config/{key}", (string key, ConfigurationReader reader) =>
{
    try
    {
        var value = reader.GetValue<string>(key);
        return Results.Ok(new { key, value });
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound(new { message = $"Key '{key}' not found." });
    }
});

app.Run();
