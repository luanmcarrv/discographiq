using DiscographIQ.Domain.Artists;
using DiscographIQ.Application.Abstractions.Queries.Artists.BrowseArtists;
using FluentValidation;

namespace DiscographIQ.Application.Artists.Queries.BrowseArtists;

public sealed class BrowseArtistsQueryValidator : AbstractValidator<BrowseArtistsQuery>
{
    public BrowseArtistsQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(ArtistRules.DefaultPage)
            .WithMessage("A página deve ser maior ou igual a 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, ArtistRules.MaxPageSize)
            .WithMessage($"O tamanho da página deve estar entre 1 e {ArtistRules.MaxPageSize}.");

        RuleFor(query => query)
            .Must(query => query.PageSize < 1 || ((long)query.Page - 1L) * query.PageSize <= int.MaxValue)
            .WithName("page")
            .WithMessage("A página solicitada excede o limite de paginação suportado.");
    }
}
