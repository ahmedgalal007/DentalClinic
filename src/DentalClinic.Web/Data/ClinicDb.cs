using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalClinic.Web.Data;

public class ClinicDb(DbContextOptions<ClinicDb> options) : IdentityUserContext<IdentityUser>(options)
{
  private static readonly JsonSerializerOptions _json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

  public DbSet<ClinicSettings> Settings => Set<ClinicSettings>();
  public DbSet<Treatment> Treatments => Set<Treatment>();
  public DbSet<Case> Cases => Set<Case>();
  public DbSet<CaseVideo> Videos => Set<CaseVideo>();
  public DbSet<Article> Articles => Set<Article>();
  public DbSet<Photo> Photos => Set<Photo>();
  public DbSet<Booking> Bookings => Set<Booking>();

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.Entity<ClinicSettings>(settings =>
    {
      AsJson(settings.Property(s => s.WorkingDays));
      AsJson(settings.Property(s => s.DaysOff));
      AsJson(settings.Property(s => s.HomeAr));
      AsJson(settings.Property(s => s.HomeEn));
    });

    builder.Entity<Treatment>(treatment =>
    {
      treatment.HasIndex(t => t.Slug).IsUnique();
      AsJson(treatment.Property(t => t.Ar));
      AsJson(treatment.Property(t => t.En));
    });

    builder.Entity<Article>().HasIndex(a => a.Slug).IsUnique();

    // Two visitors can press the button for the same time at once. The database lets only one of them in.
    builder.Entity<Booking>().HasIndex(b => b.StartsAt).IsUnique()
      .HasFilter($"\"StartsAt\" IS NOT NULL AND \"Status\" <> {(int)BookingStatus.Cancelled}");
  }

  private static void AsJson<T>(PropertyBuilder<T> property) where T : class => property.HasConversion(
    value => JsonSerializer.Serialize(value, _json),
    json => JsonSerializer.Deserialize<T>(json, _json)!,
    new ValueComparer<T>(
      (a, b) => JsonSerializer.Serialize(a, _json) == JsonSerializer.Serialize(b, _json),
      value => JsonSerializer.Serialize(value, _json).GetHashCode(),
      value => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, _json), _json)!));
}
