namespace DiscographIQ.Domain.Artists;

public enum ArtistType
{
    Band,
    SoloArtist
}

public static class ArtistTypeNames
{
    public const string Band = "band";
    public const string SoloArtist = "soloArtist";

    public static bool TryParse(string? value, out ArtistType artistType)
    {
        if (string.Equals(value, Band, StringComparison.Ordinal))
        {
            artistType = ArtistType.Band;
            return true;
        }

        if (string.Equals(value, SoloArtist, StringComparison.Ordinal))
        {
            artistType = ArtistType.SoloArtist;
            return true;
        }

        artistType = default;
        return false;
    }

    public static string ToWireValue(ArtistType artistType) => artistType switch
    {
        ArtistType.Band => Band,
        ArtistType.SoloArtist => SoloArtist,
        _ => throw new ArgumentOutOfRangeException(nameof(artistType), artistType, "Tipo de artista inválido.")
    };
}
