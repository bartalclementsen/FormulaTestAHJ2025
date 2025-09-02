using EVotingSystem.Api.Data;
using EVotingSystem.Api.Model;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add and configure DbContext
string sqlitePath = Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EVotingSystem.db");
Console.WriteLine($"SQLite Path is {sqlitePath}");

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<EVotingSystemDbContext>(options =>
    options.UseSqlite($"Data Source = {sqlitePath}") // Using SQLite instead of SQL Server
                                                     // options.UseSqlServer(connectionString) // Using SQL Server instead of SQLite
);
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Add OpenAPI/Swagger support
builder.Services.AddOpenApi("evoting-system-api");

// Build application
WebApplication app = builder.Build();

// Configure EF Core to create or migrate the database during startup
// Can be removed if you prefer to manage the database manually
using IServiceScope scope = app.Services.CreateScope();
EVotingSystemDbContext dbContext = scope.ServiceProvider.GetRequiredService<EVotingSystemDbContext>();
await dbContext.Database.MigrateAsync();

// Seed some data for testing
// NB! This is just for demo purposes to ensure we start with a clean DB each time
string[] summaries =
[
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
];

dbContext.Database.ExecuteSqlRaw("DELETE FROM WeatherForecasts");
dbContext.WeatherForecasts.AddRange([.. Enumerable
    .Range(1, 5)
    .Select(index =>
        new EVotingSystem.Api.Data.Model.WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = summaries[Random.Shared.Next(summaries.Length)]
        })]);

await dbContext.SaveChangesAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}

// Enable middleware to serve the generated OpenAPI JSON
app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "EVoting API";
    options.OpenApiRoutePattern = "/openapi/evoting-system-api.json";
});

app.UseHttpsRedirection();

app.MapGet("/weatherforecast", async (EVotingSystemDbContext dbContext) =>
{
    // Load from DB
    List<EVotingSystem.Api.Data.Model.WeatherForecast> forecast = await dbContext.WeatherForecasts.ToListAsync();

    // Return DTO (Data Transfer Object)
    return forecast.Select(f => new WeatherForecast(f.Date, f.TemperatureC, f.Summary));
})
.WithName("GetWeatherForecast");

app.Run();
