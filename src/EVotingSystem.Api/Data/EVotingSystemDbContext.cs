using EVotingSystem.Api.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Api.Data;

public class EVotingSystemDbContext : DbContext
{
    public DbSet<WeatherForecast> WeatherForecasts { get; set; }

    public EVotingSystemDbContext(DbContextOptions<EVotingSystemDbContext> options) : base(options)
    {
    }
}
