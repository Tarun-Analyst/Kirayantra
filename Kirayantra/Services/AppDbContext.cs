using Kirayantra.Models;
using Microsoft.EntityFrameworkCore;

namespace Kirayantra.Services;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Building> Buildings => Set<Building>();

    protected override void ConfigureConventions(
        ModelConfigurationBuilder builder)
    {
        builder.Properties<decimal>().HavePrecision(10, 2);
    }
}