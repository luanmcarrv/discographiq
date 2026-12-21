using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiscographIQ.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219200553_InitialArtistCatalog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:CollationDefinition:discographiq_pt_br", "pt-BR,pt-BR,icu,")
            .Annotation("Npgsql:CollationSchemasResolved", true)
            .Annotation("Npgsql:PostgresExtension:unaccent", ",,");

        migrationBuilder.CreateTable(
            name: "artists",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, collation: "discographiq_pt_br"),
                type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                country_of_origin = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                start_year = table.Column<int>(type: "integer", nullable: true),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_artists", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ix_artists_name_id",
            table: "artists",
            columns: new[] { "name", "id" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "artists");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:CollationDefinition:discographiq_pt_br", "pt-BR,pt-BR,icu,")
            .OldAnnotation("Npgsql:CollationSchemasResolved", true)
            .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");
    }
}
