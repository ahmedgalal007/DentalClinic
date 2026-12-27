using System.Net;
using System.Text.RegularExpressions;
using DentalClinic.Web.Data;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace DentalClinic.Tests;

/// <summary>The whole site with a new database, on Monday 4 January 2027 at 10:00 in Cairo.</summary>
public partial class ClinicSite : WebApplicationFactory<Program>
{
  public const string Url = "https://clinic.example";
  public const string Email = "staff@clinic.example";
  public const string Password = "a-test-password";

  private readonly string _directory = Directory.CreateTempSubdirectory("clinic-").FullName;

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.UseEnvironment("Production");
    builder.UseSetting("Logging:LogLevel:Default", "Error");
    builder.UseSetting("Site:Url", Url);
    builder.UseSetting("Data:Directory", _directory);
    builder.UseSetting("Admin:Email", Email);
    builder.UseSetting("Admin:Password", Password);
    builder.ConfigureTestServices(services =>
    {
      services.AddSingleton<TimeProvider>(new StoppedClock());
      services.AddHttpClient<YouTubeCovers>().ConfigurePrimaryHttpMessageHandler(() => new FakeYouTube());
    });
  }

  public HttpClient Browser() => CreateClient(new() { AllowAutoRedirect = false, BaseAddress = new("https://localhost") });

  public async Task<HttpClient> StaffAsync()
  {
    var browser = Browser();
    var answer = await PostAsync(browser, "/admin/signin", new() { ["Email"] = Email, ["Password"] = Password });
    Assert.Equal("/admin", answer.Headers.Location?.OriginalString);
    return browser;
  }

  /// <summary>Opens the page, and sends its form with these fields.</summary>
  public static async Task<HttpResponseMessage> PostAsync(HttpClient browser, string page, Dictionary<string, string> fields, string? to = null)
  {
    var html = await browser.GetStringAsync(page);
    fields["__RequestVerificationToken"] = Token().Match(html).Groups[1].Value;
    return await browser.PostAsync(to ?? page, new FormUrlEncodedContent(fields));
  }

  public async Task<T> InDatabaseAsync<T>(Func<ClinicDb, Task<T>> work)
  {
    await using var scope = Services.CreateAsyncScope();
    return await work(scope.ServiceProvider.GetRequiredService<ClinicDb>());
  }

  public Task ChangeSettingsAsync(Action<ClinicSettings> change) => InDatabaseAsync(async db =>
  {
    change(await db.Settings.SingleAsync());
    return await db.SaveChangesAsync();
  });

  protected override void Dispose(bool disposing)
  {
    base.Dispose(disposing);
    SqliteConnection.ClearAllPools();
    if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
  }

  [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
  private static partial Regex Token();

  /// <summary>Has a small picture of every video, but not the largest size.</summary>
  private class FakeYouTube : HttpMessageHandler
  {
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
      if (request.RequestUri!.AbsolutePath.Contains("maxresdefault")) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));

      using var picture = new SKBitmap(64, 48);
      using var file = picture.Encode(SKEncodedImageFormat.Jpeg, 80);
      return Task.FromResult(new HttpResponseMessage { Content = new ByteArrayContent(file.ToArray()) });
    }
  }

  private class StoppedClock : TimeProvider
  {
    public override DateTimeOffset GetUtcNow() => new(2027, 1, 4, 8, 0, 0, TimeSpan.Zero);
  }
}
