using DiscographIQ.Application.Abstractions.Commands.Artists.CreateArtist;
using DiscographIQ.Application.Abstractions.Repositories;
using DiscographIQ.Domain.Artists;
using FluentValidation;

namespace DiscographIQ.Application.Artists.Commands.CreateArtist;

public sealed class CreateArtistCommandHandler(
    IArtistRepository artistRepository,
    IValidator<CreateArtistCommand> validator,
    TimeProvider timeProvider)
{
    public async Task<Artist> HandleAsync(CreateArtistCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var type = ArtistTypeNames.TryParse(command.Type, out var parsedType)
            ? parsedType
            : throw new InvalidOperationException("O validador aceitou um tipo de artista não reconhecido.");

        var artist = Artist.Create(
            Guid.NewGuid(),
            command.Name,
            type,
            command.CountryOfOrigin,
            command.StartYear,
            command.Description,
            timeProvider.GetUtcNow().Year);

        await artistRepository.AddAsync(artist, cancellationToken);
        return artist;
    }
}
