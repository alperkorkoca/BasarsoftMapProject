using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using NetTopologySuite.Geometries;

#nullable disable

namespace GeoApiProject.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Points",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Geometry = table.Column<Geometry>(type: "geometry", nullable: false) // nullable false
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Points", x => x.Id);
                });

            // Opsiyonel: varsayılan geometri ekleyebilirsin
            migrationBuilder.Sql(
                "ALTER TABLE \"Points\" ALTER COLUMN \"Geometry\" TYPE geometry(Point, 4326) USING ST_SetSRID(\"Geometry\", 4326);"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Points");
        }
    }
}
