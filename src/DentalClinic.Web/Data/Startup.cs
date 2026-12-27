using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Data;

public static class Startup
{
  /// <summary>Brings the database up to date, and fills a new one with the first texts and the first account.</summary>
  public static async Task PrepareDatabaseAsync(this IServiceProvider services)
  {
    await using var scope = services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ClinicDb>();
    await db.Database.MigrateAsync();

    if (!await db.Settings.AnyAsync()) db.Settings.Add(new() { HomeAr = FirstTexts.HomeAr, HomeEn = FirstTexts.HomeEn });
    if (!await db.Treatments.AnyAsync()) db.Treatments.AddRange(FirstTexts.Treatments);
    await db.SaveChangesAsync();

    if (await db.Users.AnyAsync()) return;

    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DentalClinic.Startup");
    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    if (configuration["Admin:Email"] is not { Length: > 0 } email || configuration["Admin:Password"] is not { Length: > 0 } password)
    {
      logger.LogWarning("Nobody can sign in to the admin yet. Set Admin:Email and Admin:Password, and start again.");
      return;
    }

    var result = await scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>()
      .CreateAsync(new IdentityUser { UserName = email, Email = email }, password);
    if (!result.Succeeded)
    {
      logger.LogError("The first account was not made: {Errors}", string.Join(" ", result.Errors.Select(e => e.Description)));
    }
  }
}
