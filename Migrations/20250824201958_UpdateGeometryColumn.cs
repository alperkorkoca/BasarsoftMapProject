using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace GeoApiProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGeometryColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Point>(
                name: "Geometry",
                table: "Points",
                type: "geometry(Point,4326)",
                nullable: true,
                oldClrType: typeof(Geometry),
                oldType: "geometry",
                oldNullable: true
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Geometry>(
                name: "Geometry",
                table: "Points",
                type: "geometry",
                nullable: true,
                oldClrType: typeof(Point),
                oldType: "geometry(Point,4326)",
                oldNullable: true
            );
        }

    }
}
