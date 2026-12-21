namespace DiscographIQ.Domain.Artists;

public static class ArtistRules
{
    public const int NameMaxLength = 200;
    public const int CountryOfOriginMaxLength = 100;
    public const int DescriptionMaxLength = 2000;
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static string? NormalizeOptionalText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}
