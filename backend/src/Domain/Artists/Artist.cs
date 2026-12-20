namespace DiscographIQ.Domain.Artists;

public sealed class Artist
{
    private Artist(
        Guid id,
        string name,
        ArtistType type,
        string? countryOfOrigin,
        int? startYear,
        string? description)
    {
        Id = id;
        Name = name;
        Type = type;
        CountryOfOrigin = countryOfOrigin;
        StartYear = startYear;
        Description = description;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public ArtistType Type { get; private set; }
    public string? CountryOfOrigin { get; private set; }
    public int? StartYear { get; private set; }
    public string? Description { get; private set; }

    public static Artist Create(
        Guid id,
        string? name,
        ArtistType type,
        string? countryOfOrigin,
        int? startYear,
        string? description,
        int currentUtcYear)
    {
        if (id == Guid.Empty)
        {
            throw new ArtistRuleViolationException("id", "O identificador do artista é inválido.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArtistRuleViolationException("name", "O nome é obrigatório.");
        }

        var normalizedName = name.Trim();
        if (normalizedName.Length > ArtistRules.NameMaxLength)
        {
            throw new ArtistRuleViolationException("name", $"O nome deve ter no máximo {ArtistRules.NameMaxLength} caracteres.");
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArtistRuleViolationException("type", "O tipo de artista é inválido.");
        }

        var normalizedCountry = ArtistRules.NormalizeOptionalText(countryOfOrigin);
        if (normalizedCountry is { Length: > ArtistRules.CountryOfOriginMaxLength })
        {
            throw new ArtistRuleViolationException("countryOfOrigin", $"O país de origem deve ter no máximo {ArtistRules.CountryOfOriginMaxLength} caracteres.");
        }

        var normalizedDescription = ArtistRules.NormalizeOptionalText(description);
        if (normalizedDescription is { Length: > ArtistRules.DescriptionMaxLength })
        {
            throw new ArtistRuleViolationException("description", $"A descrição deve ter no máximo {ArtistRules.DescriptionMaxLength} caracteres.");
        }

        if (startYear is <= 0)
        {
            throw new ArtistRuleViolationException("startYear", "O ano de início deve ser um inteiro positivo.");
        }

        if (startYear > currentUtcYear)
        {
            throw new ArtistRuleViolationException("startYear", "O ano de início não pode ser posterior ao ano atual em UTC.");
        }

        return new Artist(id, normalizedName, type, normalizedCountry, startYear, normalizedDescription);
    }
}
