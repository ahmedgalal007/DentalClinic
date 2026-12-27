using System.Net;
using DentalClinic.Web.Videos;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Tests;

public class VideoTests
{
  private static Dictionary<string, string> Video(string id, string title, bool hasConsent = true, string? english = null) => new()
  {
    ["Form.Address"] = $"https://youtu.be/{id}",
    ["Form.TreatmentSlug"] = "dental-crowns",
    ["Form.TitleAr"] = title,
    ["Form.SummaryAr"] = "وصف الحالة",
    ["Form.TitleEn"] = english ?? "",
    ["Form.SummaryEn"] = english ?? "",
    ["Form.HasConsent"] = hasConsent ? "true" : "false"
  };

  [Theory]
  [InlineData("https://www.youtube.com/watch?v=abc_DEF-123&t=5s", "abc_DEF-123")]
  [InlineData("https://m.youtube.com/watch?app=desktop&v=abc_DEF-123", "abc_DEF-123")]
  [InlineData("https://youtu.be/abc_DEF-123?si=xyz", "abc_DEF-123")]
  [InlineData("https://youtube.com/shorts/abc_DEF-123?feature=share", "abc_DEF-123")]
  [InlineData("abc_DEF-123", "abc_DEF-123")]
  [InlineData("https://www.youtube.com/@clinic", null)]
  [InlineData("https://evil.example/watch?v=abc_DEF-123", null)]
  [InlineData("https://www.facebook.com/watch/?v=12345678901", null)]
  [InlineData(null, null)]
  public void Video_addresses_give_the_id(string? address, string? id) => Assert.Equal(id, YouTubeAddress.ReadId(address));

  [Fact]
  public async Task Home_page_shows_the_main_video_large_and_lists_the_others()
  {
    await using var site = new ClinicSite();
    var staff = await site.StaffAsync();
    var visitor = site.Browser();
    Assert.DoesNotContain("data-player", await visitor.GetStringAsync("/", TestContext.Current.CancellationToken));

    await ClinicSite.PostAsync(staff, "/admin/video", Video("aaaaaaaaaaa", "الأول", english: "First"));
    await ClinicSite.PostAsync(staff, "/admin/video", Video("bbbbbbbbbbb", "الثاني"));
    var first = await site.InDatabaseAsync(db => db.Videos.Where(v => v.YouTubeId == "aaaaaaaaaaa").Select(v => v.Id).SingleAsync());
    await ClinicSite.PostAsync(staff, "/admin/videos", new() { ["id"] = $"{first}" }, "/admin/videos?handler=Main");

    var home = await visitor.GetStringAsync("/", TestContext.Current.CancellationToken);
    Assert.Contains($"href=\"/videos/{first}\" data-player=\"https://www.youtube-nocookie.com/embed/aaaaaaaaaaa", home);
    Assert.Contains("الثاني", home);
    var english = await visitor.GetStringAsync("/en", TestContext.Current.CancellationToken);
    Assert.Contains("data-player=\"https://www.youtube-nocookie.com/embed/aaaaaaaaaaa", english);
    Assert.DoesNotContain("الثاني", english);
  }

  [Fact]
  public async Task Video_page_describes_the_video_to_search_engines()
  {
    await using var site = new ClinicSite();
    await ClinicSite.PostAsync(await site.StaffAsync(), "/admin/video", Video("aaaaaaaaaaa", "تاج لسن أمامي"));
    var id = await site.InDatabaseAsync(db => db.Videos.Select(v => v.Id).SingleAsync());
    var visitor = site.Browser();

    var html = await visitor.GetStringAsync($"/videos/{id}", TestContext.Current.CancellationToken);

    Assert.Contains("<iframe", html);
    var video = PublicPagesTests.Data(html).Single(n => n.TryGetProperty("mainEntity", out _)).GetProperty("mainEntity");
    Assert.Equal("VideoObject", video.GetProperty("@type").GetString());
    Assert.Equal("تاج لسن أمامي", video.GetProperty("name").GetString());
    Assert.Equal("2027-01-04T08:00:00Z", video.GetProperty("uploadDate").GetString());
    var cover = video.GetProperty("thumbnailUrl").GetString()!;
    Assert.Equal(HttpStatusCode.OK, (await visitor.GetAsync(cover[ClinicSite.Url.Length..], TestContext.Current.CancellationToken)).StatusCode);
    Assert.Contains($"{ClinicSite.Url}/videos/{id}<", await visitor.GetStringAsync("/sitemap.xml", TestContext.Current.CancellationToken));
    Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/en/videos/{id}", TestContext.Current.CancellationToken)).StatusCode);
  }

  [Fact]
  public async Task Video_without_consent_stays_hidden()
  {
    await using var site = new ClinicSite();
    await ClinicSite.PostAsync(await site.StaffAsync(), "/admin/video", Video("aaaaaaaaaaa", "حالة", hasConsent: false));
    var id = await site.InDatabaseAsync(db => db.Videos.Select(v => v.Id).SingleAsync());
    var visitor = site.Browser();

    Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/videos/{id}", TestContext.Current.CancellationToken)).StatusCode);
    Assert.DoesNotContain("data-player", await visitor.GetStringAsync("/", TestContext.Current.CancellationToken));
  }
}
