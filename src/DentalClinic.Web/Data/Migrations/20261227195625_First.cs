using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalClinic.Web.Data.Migrations;

/// <inheritdoc />
public partial class First : Migration
{
  /// <inheritdoc />
  protected override void Up(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.CreateTable(
        name: "Articles",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          Slug = table.Column<string>(type: "TEXT", nullable: false),
          TitleAr = table.Column<string>(type: "TEXT", nullable: false),
          SummaryAr = table.Column<string>(type: "TEXT", nullable: false),
          BodyAr = table.Column<string>(type: "TEXT", nullable: false),
          TitleEn = table.Column<string>(type: "TEXT", nullable: true),
          SummaryEn = table.Column<string>(type: "TEXT", nullable: true),
          BodyEn = table.Column<string>(type: "TEXT", nullable: true),
          PhotoId = table.Column<Guid>(type: "TEXT", nullable: true),
          PublishedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
          UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Articles", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "AspNetUsers",
        columns: table => new
        {
          Id = table.Column<string>(type: "TEXT", nullable: false),
          UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
          NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
          Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
          NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
          EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
          PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
          SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
          ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
          PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
          PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
          TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
          LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
          LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
          AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_AspNetUsers", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "Bookings",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          Name = table.Column<string>(type: "TEXT", nullable: false),
          Phone = table.Column<string>(type: "TEXT", nullable: false),
          TreatmentSlug = table.Column<string>(type: "TEXT", nullable: true),
          Note = table.Column<string>(type: "TEXT", nullable: true),
          StartsAt = table.Column<DateTime>(type: "TEXT", nullable: true),
          Status = table.Column<int>(type: "INTEGER", nullable: false),
          CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Bookings", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "Cases",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          TreatmentSlug = table.Column<string>(type: "TEXT", nullable: false),
          NoteAr = table.Column<string>(type: "TEXT", nullable: true),
          NoteEn = table.Column<string>(type: "TEXT", nullable: true),
          BeforePhotoId = table.Column<Guid>(type: "TEXT", nullable: false),
          AfterPhotoId = table.Column<Guid>(type: "TEXT", nullable: false),
          IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
          CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Cases", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "Photos",
        columns: table => new
        {
          Id = table.Column<Guid>(type: "TEXT", nullable: false),
          Large = table.Column<byte[]>(type: "BLOB", nullable: false),
          Small = table.Column<byte[]>(type: "BLOB", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Photos", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "Settings",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          AddressAr = table.Column<string>(type: "TEXT", nullable: true),
          AddressEn = table.Column<string>(type: "TEXT", nullable: true),
          Latitude = table.Column<double>(type: "REAL", nullable: true),
          Longitude = table.Column<double>(type: "REAL", nullable: true),
          Phone = table.Column<string>(type: "TEXT", nullable: true),
          WhatsApp = table.Column<string>(type: "TEXT", nullable: true),
          GoogleProfileUrl = table.Column<string>(type: "TEXT", nullable: true),
          FacebookUrl = table.Column<string>(type: "TEXT", nullable: true),
          InstagramUrl = table.Column<string>(type: "TEXT", nullable: true),
          DegreesAr = table.Column<string>(type: "TEXT", nullable: true),
          DegreesEn = table.Column<string>(type: "TEXT", nullable: true),
          YearsOfExperience = table.Column<int>(type: "INTEGER", nullable: true),
          SyndicateNumber = table.Column<string>(type: "TEXT", nullable: true),
          DoctorPhotoId = table.Column<Guid>(type: "TEXT", nullable: true),
          EntrancePhotoId = table.Column<Guid>(type: "TEXT", nullable: true),
          WorkingDays = table.Column<string>(type: "TEXT", nullable: false),
          DaysOff = table.Column<string>(type: "TEXT", nullable: false),
          OnlineBooking = table.Column<bool>(type: "INTEGER", nullable: false),
          RealAppointments = table.Column<bool>(type: "INTEGER", nullable: false),
          SlotMinutes = table.Column<int>(type: "INTEGER", nullable: false),
          HomeAr = table.Column<string>(type: "TEXT", nullable: false),
          HomeEn = table.Column<string>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Settings", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "Treatments",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          Slug = table.Column<string>(type: "TEXT", nullable: false),
          Order = table.Column<int>(type: "INTEGER", nullable: false),
          Ar = table.Column<string>(type: "TEXT", nullable: false),
          En = table.Column<string>(type: "TEXT", nullable: false),
          ReviewedOn = table.Column<DateOnly>(type: "TEXT", nullable: true)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Treatments", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "AspNetUserClaims",
        columns: table => new
        {
          Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
          UserId = table.Column<string>(type: "TEXT", nullable: false),
          ClaimType = table.Column<string>(type: "TEXT", nullable: true),
          ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
          table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
        });

    migrationBuilder.CreateTable(
        name: "AspNetUserLogins",
        columns: table => new
        {
          LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
          ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
          ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
          UserId = table.Column<string>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
          table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
        });

    migrationBuilder.CreateTable(
        name: "AspNetUserTokens",
        columns: table => new
        {
          UserId = table.Column<string>(type: "TEXT", nullable: false),
          LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
          Name = table.Column<string>(type: "TEXT", nullable: false),
          Value = table.Column<string>(type: "TEXT", nullable: true)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
          table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
        });

    migrationBuilder.CreateIndex(
        name: "IX_Articles_Slug",
        table: "Articles",
        column: "Slug",
        unique: true);

    migrationBuilder.CreateIndex(
        name: "IX_AspNetUserClaims_UserId",
        table: "AspNetUserClaims",
        column: "UserId");

    migrationBuilder.CreateIndex(
        name: "IX_AspNetUserLogins_UserId",
        table: "AspNetUserLogins",
        column: "UserId");

    migrationBuilder.CreateIndex(
        name: "EmailIndex",
        table: "AspNetUsers",
        column: "NormalizedEmail");

    migrationBuilder.CreateIndex(
        name: "UserNameIndex",
        table: "AspNetUsers",
        column: "NormalizedUserName",
        unique: true);

    migrationBuilder.CreateIndex(
        name: "IX_Bookings_StartsAt",
        table: "Bookings",
        column: "StartsAt",
        unique: true,
        filter: "\"StartsAt\" IS NOT NULL AND \"Status\" <> 2");

    migrationBuilder.CreateIndex(
        name: "IX_Treatments_Slug",
        table: "Treatments",
        column: "Slug",
        unique: true);
  }

  /// <inheritdoc />
  protected override void Down(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.DropTable(
        name: "Articles");

    migrationBuilder.DropTable(
        name: "AspNetUserClaims");

    migrationBuilder.DropTable(
        name: "AspNetUserLogins");

    migrationBuilder.DropTable(
        name: "AspNetUserTokens");

    migrationBuilder.DropTable(
        name: "Bookings");

    migrationBuilder.DropTable(
        name: "Cases");

    migrationBuilder.DropTable(
        name: "Photos");

    migrationBuilder.DropTable(
        name: "Settings");

    migrationBuilder.DropTable(
        name: "Treatments");

    migrationBuilder.DropTable(
        name: "AspNetUsers");
  }
}
