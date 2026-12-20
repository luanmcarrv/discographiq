using DiscographIQ.Domain.Artists;
using DiscographIQ.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DiscographIQ.Infrastructure.Persistence;

public sealed class DiscographIQDbContext(DbContextOptions<DiscographIQDbContext> options) : DbContext(options)
{
    public DbSet<Artist> Artists => Set<Artist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasCollation(ArtistConfiguration.NameCollation, locale: "pt-BR", provider: "icu");
        modelBuilder.HasPostgresExtension("unaccent");
        modelBuilder.ApplyConfiguration(new ArtistConfiguration());
    }
}
