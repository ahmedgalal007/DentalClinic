using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalClinic.Web.Data.Migrations;

/// <inheritdoc />
public partial class CaseVideos : Migration
{
  /// <inheritdoc />
  protected override void Up(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.CreateTable(
        name: "Videos",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          YouTubeId = table.Column<string>(type: "TEXT", nullable: false),
          TreatmentSlug = table.Column<string>(type: "TEXT", nullable: false),
          TitleAr = table.Column<string>(type: "TEXT", nullable: false),
          SummaryAr = table.Column<string>(type: "TEXT", nullable: false),
          TitleEn = table.Column<string>(type: "TEXT", nullable: true),
          SummaryEn = table.Column<string>(type: "TEXT", nullable: true),
          CoverPhotoId = table.Column<Guid>(type: "TEXT", nullable: false),
          IsUpright = table.Column<bool>(type: "INTEGER", nullable: false),
          IsMain = table.Column<bool>(type: "INTEGER", nullable: false),
          IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
          CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Videos", x => x.Id);
        });
  }

  /// <inheritdoc />
  protected override void Down(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.DropTable(
        name: "Videos");
  }
}
