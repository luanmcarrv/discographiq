using DiscographIQ.Domain.Artists;
using DiscographIQ.Application.Abstractions.Commands.Artists.CreateArtist;
using FluentValidation;

namespace DiscographIQ.Application.Artists.Commands.CreateArtist;

public sealed class CreateArtistCommandValidator : AbstractValidator<CreateArtistCommand>
{
    public CreateArtistCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(name => name is not null && name.Trim().Length <= ArtistRules.NameMaxLength)
            .WithMessage($"O nome deve ter entre 1 e {ArtistRules.NameMaxLength} caracteres após remover espaços das extremidades.");

        RuleFor(command => command.Type)
            .Must(type => ArtistTypeNames.TryParse(type, out _))
            .WithMessage("O tipo deve ser 'band' ou 'soloArtist'.");

        When(command => !string.IsNullOrWhiteSpace(command.CountryOfOrigin), () =>
        {
            RuleFor(command => command.CountryOfOrigin)
                .Must(value => value!.Length <= ArtistRules.CountryOfOriginMaxLength)
                .WithMessage($"O país de origem deve ter no máximo {ArtistRules.CountryOfOriginMaxLength} caracteres.");
        });

        When(command => !string.IsNullOrWhiteSpace(command.Description), () =>
        {
            RuleFor(command => command.Description)
                .Must(value => value!.Length <= ArtistRules.DescriptionMaxLength)
                .WithMessage($"A descrição deve ter no máximo {ArtistRules.DescriptionMaxLength} caracteres.");
        });

        RuleFor(command => command.StartYear)
            .Must(year => year is null or > 0)
            .WithMessage("O ano de início deve ser um inteiro positivo.");

        RuleFor(command => command.StartYear)
            .Must(year => year is null || year <= timeProvider.GetUtcNow().Year)
            .WithMessage("O ano de início não pode ser posterior ao ano atual em UTC.");
    }
}
