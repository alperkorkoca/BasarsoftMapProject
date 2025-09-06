using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace GeoApiProject.Migrations
{
    public partial class AddNewChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Önce NULL Geometry değerlerini güvenli bir değerle güncelle
            migrationBuilder.Sql(@"
                UPDATE ""Points"" 
                SET ""Geometry"" = ST_GeomFromText('POINT(0 0)', 4326) 
                WHERE ""Geometry"" IS NULL;
            ");

            // WKT sütununu kaldır
            migrationBuilder.DropColumn(
                name: "WKT",
                table: "Points");

            // Geometry sütununu NOT NULL yap
            migrationBuilder.AlterColumn<Geometry>(
                name: "Geometry",
                table: "Points",
                type: "geometry",
                nullable: false,
                oldClrType: typeof(Geometry),
                oldType: "geometry",
                oldNullable: true);

            // Name sütununu VARCHAR(50) ve NOT NULL yap
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Points",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Name sütununu eski haline döndür
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Points",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            // Geometry sütununu nullable yap
            migrationBuilder.AlterColumn<Geometry>(
                name: "Geometry",
                table: "Points",
                type: "geometry",
                nullable: true,
                oldClrType: typeof(Geometry),
                oldType: "geometry");

            // WKT sütununu geri ekle (nullable ve default değeriyle)
            migrationBuilder.AddColumn<string>(
                name: "WKT",
                table: "Points",
                type: "text",
                nullable: true,
                defaultValue: null);
        }
    }
}
