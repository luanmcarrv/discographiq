using DiscographIQ.Domain.Artists;
using Xunit;

namespace DiscographIQ.Domain.Tests;

public sealed class ArtistTests
{
    [Fact]
    public void Create_TrimsNameAndNormalizesOptionalText_WhilePreservingNameCharacters()
    {
        var id = Guid.NewGuid();
        var artist = Artist.Create(id, "  Érika & Os Fósseis  ", ArtistType.Band, "  ", 1998, " \t ", 2026);

        Assert.Equal(id, artist.Id);
        Assert.Equal("Érika & Os Fósseis", artist.Name);
        Assert.Equal(ArtistType.Band, artist.Type);
        Assert.Null(artist.CountryOfOrigin);
        Assert.Equal(1998, artist.StartYear);
        Assert.Null(artist.Description);
    }

    [Fact]
    public void Create_AcceptsMaximumUtf16NameLength()
    {
        var name = string.Concat(Enumerable.Repeat("😀", 100));

        var artist = Artist.Create(Guid.NewGuid(), name, ArtistType.SoloArtist, null, null, null, 2026);

        Assert.Equal(200, artist.Name.Length);
    }

    [Fact]
    public void Create_AcceptsMaximumOptionalTextLengths()
    {
        var country = new string('c', 100);
        var description = new string('d', 2000);

        var artist = Artist.Create(Guid.NewGuid(), "Artista", ArtistType.Band, country, null, description, 2026);

        Assert.Equal(country, artist.CountryOfOrigin);
        Assert.Equal(description, artist.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsMissingOrWhitespaceName(string? name)
    {
        var exception = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.NewGuid(), name, ArtistType.Band, null, null, null, 2026));

        Assert.Equal("name", exception.PropertyName);
    }

    [Fact]
    public void Create_RejectsNameLongerThan200Utf16Units()
    {
        var name = string.Concat(Enumerable.Repeat("😀", 101));

        var exception = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.NewGuid(), name, ArtistType.Band, null, null, null, 2026));

        Assert.Equal("name", exception.PropertyName);
    }

    [Fact]
    public void Create_RejectsEmptyIdAndUndefinedType()
    {
        var idException = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.Empty, "Artista", ArtistType.Band, null, null, null, 2026));
        var typeException = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.NewGuid(), "Artista", (ArtistType)100, null, null, null, 2026));

        Assert.Equal("id", idException.PropertyName);
        Assert.Equal("type", typeException.PropertyName);
    }

    [Fact]
    public void Create_RejectsOptionalTextBeyondLimits()
    {
        var countryException = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.NewGuid(), "Artista", ArtistType.Band, new string('x', 101), null, null, 2026));
        var descriptionException = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.NewGuid(), "Artista", ArtistType.Band, null, null, new string('x', 2001), 2026));

        Assert.Equal("countryOfOrigin", countryException.PropertyName);
        Assert.Equal("description", descriptionException.PropertyName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(2027)]
    public void Create_RejectsInvalidStartYear(int year)
    {
        var exception = Assert.Throws<ArtistRuleViolationException>(() =>
            Artist.Create(Guid.NewGuid(), "Artista", ArtistType.Band, null, year, null, 2026));

        Assert.Equal("startYear", exception.PropertyName);
    }

    [Fact]
    public void Create_UsesProvidedUtcYearAsDeterministicBoundary()
    {
        var artist = Artist.Create(Guid.NewGuid(), "Artista", ArtistType.Band, null, 2026, null, 2026);

        Assert.Equal(2026, artist.StartYear);
    }

    [Fact]
    public void ArtistTypeNames_MapsExactWireValuesAndRejectsUnknownValues()
    {
        Assert.True(ArtistTypeNames.TryParse("band", out var band));
        Assert.Equal(ArtistType.Band, band);
        Assert.True(ArtistTypeNames.TryParse("soloArtist", out var soloArtist));
        Assert.Equal(ArtistType.SoloArtist, soloArtist);
        Assert.False(ArtistTypeNames.TryParse("Band", out _));
        Assert.False(ArtistTypeNames.TryParse("0", out _));
        Assert.Equal("band", ArtistTypeNames.ToWireValue(ArtistType.Band));
        Assert.Equal("soloArtist", ArtistTypeNames.ToWireValue(ArtistType.SoloArtist));
        Assert.Throws<ArgumentOutOfRangeException>(() => ArtistTypeNames.ToWireValue((ArtistType)5));
    }

    [Fact]
    public void ArtistRules_NormalizeOptionalTextOnlyWhenBlank()
    {
        Assert.Null(ArtistRules.NormalizeOptionalText(null));
        Assert.Null(ArtistRules.NormalizeOptionalText(" \t\r\n"));
        Assert.Equal(" Brasil ", ArtistRules.NormalizeOptionalText(" Brasil "));
    }

    [Fact]
    public void RuleViolationExposesPropertyAndMessage()
    {
        var exception = new ArtistRuleViolationException("name", "Nome inválido.");

        Assert.Equal("name", exception.PropertyName);
        Assert.Equal("Nome inválido.", exception.Message);
    }
}
