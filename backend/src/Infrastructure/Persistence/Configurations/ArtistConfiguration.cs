using DiscographIQ.Domain.Artists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DiscographIQ.Infrastructure.Persistence.Configurations;

public sealed class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public const string NameCollation = "discographiq_pt_br";

    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.ToTable("artists");
        builder.HasKey(artist => artist.Id);

        builder.Property(artist => artist.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(artist => artist.Name)
            .HasColumnName("name")
            .HasMaxLength(ArtistRules.NameMaxLength)
            .UseCollation(NameCollation)
            .IsRequired();

        builder.Property(artist => artist.Type)
            .HasColumnName("type")
            .HasConversion(new ValueConverter<ArtistType, string>(
                value => ArtistTypeNames.ToWireValue(value),
                value => ParseArtistType(value)))
            .HasMaxLength(ArtistTypeNames.SoloArtist.Length)
            .IsRequired();

        builder.Property(artist => artist.CountryOfOrigin)
            .HasColumnName("country_of_origin")
            .HasMaxLength(ArtistRules.CountryOfOriginMaxLength);

        builder.Property(artist => artist.StartYear)
            .HasColumnName("start_year");

        builder.Property(artist => artist.Description)
            .HasColumnName("description")
            .HasMaxLength(ArtistRules.DescriptionMaxLength);

        builder.HasIndex(artist => new { artist.Name, artist.Id })
            .HasDatabaseName("ix_artists_name_id");
    }

    private static ArtistType ParseArtistType(string value) => ArtistTypeNames.TryParse(value, out var parsed)
        ? parsed
        : throw new InvalidOperationException($"Tipo de artista persistido inválido: {value}.");
}
