using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalClinic.Web.Data.Migrations;

/// <inheritdoc />
public partial class Alexandria : Migration
{
  /// <inheritdoc />
  protected override void Up(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.AddColumn<string>(
        name: "LandmarkAr",
        table: "Settings",
        type: "TEXT",
        nullable: true);

    migrationBuilder.AddColumn<string>(
        name: "LandmarkEn",
        table: "Settings",
        type: "TEXT",
        nullable: true);

    migrationBuilder.AddColumn<string>(
        name: "SecondPhone",
        table: "Settings",
        type: "TEXT",
        nullable: true);

    // The first texts named 6th of October City, where the clinic is not. New databases get theirs from FirstTexts.
    foreach (var (from, to) in new[]
    {
              ("في الحي السابع بمدينة 6 أكتوبر", "في العصافرة بحري بالإسكندرية"),
              ("في 6 أكتوبر", "في الإسكندرية"),
              ("in the 7th District, 6th of October City", "in Asafra Bahri, Alexandria"),
              ("in 6th of October", "in Alexandria")
          })
    {
      migrationBuilder.Sql($"UPDATE \"Treatments\" SET \"Ar\" = replace(\"Ar\", '{from}', '{to}'), \"En\" = replace(\"En\", '{from}', '{to}');");
    }

    // Keeps what staff have entered already.
    migrationBuilder.Sql("""
              UPDATE "Settings" SET
                  "AddressAr" = '14 شارع الملازم بسيوني، برج ريجنسي استايل',
                  "AddressEn" = '14 El-Molazem Bassiouny Street, Regency Style Tower',
                  "LandmarkAr" = 'ناصية فندق ريجينسي وناصية مطعم بازوكا',
                  "LandmarkEn" = 'On the corner of the Regency Hotel and Bazooka restaurant',
                  "Phone" = '01005229681',
                  "WhatsApp" = coalesce("WhatsApp", '01005229681'),
                  "SecondPhone" = '01555543164',
                  "WorkingDays" = '[{"Day":4,"Opens":"18:00:00","Closes":"22:00:00"},{"Day":5,"Opens":"18:00:00","Closes":"22:00:00"},{"Day":6,"Opens":"18:00:00","Closes":"22:00:00"}]'
              WHERE "AddressAr" IS NULL AND "Phone" IS NULL AND "WorkingDays" = '[]';
              """);
  }

  /// <inheritdoc />
  protected override void Down(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.DropColumn(
        name: "LandmarkAr",
        table: "Settings");

    migrationBuilder.DropColumn(
        name: "LandmarkEn",
        table: "Settings");

    migrationBuilder.DropColumn(
        name: "SecondPhone",
        table: "Settings");
  }
}
