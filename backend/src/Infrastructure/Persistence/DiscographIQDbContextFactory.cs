using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DiscographIQ.Infrastructure.Persistence;

public sealed class DiscographIQDbContextFactory : IDesignTimeDbContextFactory<DiscographIQDbContext>
{
    public DiscographIQDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DiscographIQ")
            ?? "Host=localhost;Database=discographiq;Username=discographiq";
        var options = new DbContextOptionsBuilder<DiscographIQDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new DiscographIQDbContext(options);
    }
}
