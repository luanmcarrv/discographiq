using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Domain.Artists;
using Microsoft.EntityFrameworkCore;

namespace DiscographIQ.Infrastructure.Persistence.Repositories;

public sealed class EfArtistRepository(DiscographIQDbContext dbContext) : IArtistRepository
{
    public async Task AddAsync(Artist artist, CancellationToken cancellationToken)
    {
        dbContext.Artists.Add(artist);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Artist?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Artists.AsNoTracking().SingleOrDefaultAsync(artist => artist.Id == id, cancellationToken);

    public async Task<ArtistPage<Artist>> BrowseAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        IQueryable<Artist> query = dbContext.Artists.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var escapedSearch = search.Replace("\\", "\\\\", StringComparison.Ordinal)
                .Replace("%", "\\%", StringComparison.Ordinal)
                .Replace("_", "\\_", StringComparison.Ordinal);
            var pattern = $"%{escapedSearch}%";
            query = query.Where(artist => EF.Functions.ILike(
                EF.Functions.Unaccent(artist.Name),
                EF.Functions.Unaccent(pattern),
                "\\"));
        }

        var totalItems = await query.LongCountAsync(cancellationToken);
        var offset = checked(((long)page - 1L) * pageSize);
        if (offset > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "A página solicitada excede o limite de paginação suportado.");
        }

        var items = await query
            .OrderBy(artist => artist.Name)
            .ThenBy(artist => artist.Id)
            .Skip(checked((int)offset))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var totalPages = totalItems == 0 ? 0 : (totalItems + pageSize - 1L) / pageSize;
        return new ArtistPage<Artist>(items, page, pageSize, totalItems, totalPages);
    }
}
