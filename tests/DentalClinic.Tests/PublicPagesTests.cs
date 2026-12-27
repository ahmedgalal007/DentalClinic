using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using DentalClinic.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Tests;

public partial class PublicPagesTests(ClinicSite site) : IClassFixture<ClinicSite>
{
  public static TheoryData<string> Pages =>
  [
    "/", "/dental-implants", "/dental-crowns", "/dental-bridges", "/dentures", "/dentures/complete", "/dentures/partial",
    "/dental-treatment", "/dr-mohamed-galal", "/cases", "/videos", "/articles", "/contact", "/privacy"
  ];

  [Theory, MemberData(nameof(Pages))]
  public async Task Page_works_in_both_languages_with_one_heading_and_valid_data(string path)
  {
    foreach (var (address, language) in new[] { (path, "ar"), (path == "/" ? "/en" : "/en" + path, "en") })
    {
      var html = await site.Browser().GetStringAsync(address, TestContext.Current.CancellationToken);

      Assert.Contains($"<html lang=\"{language}\"", html);
      Assert.Single(Regex.Matches(html, "<h1"));
      Assert.Matches("<title>.{10,}</title>", html);
      Assert.Matches("<meta name=\"description\" content=\".{20,}\">", html);
      var types = Data(html).Select(node => node.GetProperty("@type").GetString()).ToList();
      Assert.Contains("Dentist", types);
      Assert.Contains("WebSite", types);
    }
  }

  [Fact]
  public async Task Pages_point_to_themselves_and_to_the_other_language()
  {
    var html = await site.Browser().GetStringAsync("/en/contact", TestContext.Current.CancellationToken);

    Assert.Contains($"<link rel=\"canonical\" href=\"{ClinicSite.Url}/en/contact\">", html);
    Assert.Contains($"hreflang=\"ar\" href=\"{ClinicSite.Url}/contact\"", html);
    Assert.Contains($"hreflang=\"en\" href=\"{ClinicSite.Url}/en/contact\"", html);
    Assert.Contains($"hreflang=\"x-default\" href=\"{ClinicSite.Url}/contact\"", html);
  }

  [Theory]
  [InlineData("/no-such-page", "الصفحة غير موجودة")]
  [InlineData("/en/dentures/no-such-page", "Page not found")]
  public async Task Unknown_address_is_answered_with_404_in_its_language(string path, string heading)
  {
    var answer = await site.Browser().GetAsync(path, TestContext.Current.CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, answer.StatusCode);
    Assert.Contains(heading, await answer.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
  }

  [Fact]
  public async Task Treatment_reaches_search_engines_only_after_the_doctor_approved_it()
  {
    var browser = site.Browser();
    const string path = "/dental-crowns";
    Assert.Contains("content=\"noindex\"", await browser.GetStringAsync(path, TestContext.Current.CancellationToken));
    Assert.DoesNotContain(path, await browser.GetStringAsync("/sitemap.xml", TestContext.Current.CancellationToken));

    await site.InDatabaseAsync(db => db.Treatments.Where(t => t.Slug == "dental-crowns")
      .ExecuteUpdateAsync(t => t.SetProperty(x => x.ReviewedOn, new DateOnly(2027, 1, 2))));

    var html = await browser.GetStringAsync(path, TestContext.Current.CancellationToken);
    Assert.DoesNotContain("noindex", html);
    Assert.Contains("2 يناير 2027", html);
    Assert.Contains(Data(html), node => node.TryGetProperty("lastReviewed", out var day) && day.GetString() == "2027-01-02");
    var map = XDocument.Parse(await browser.GetStringAsync("/sitemap.xml", TestContext.Current.CancellationToken));
    Assert.Contains(map.Descendants(), e => e.Name.LocalName == "loc" && e.Value == $"{ClinicSite.Url}/en{path}");
  }

  [Fact]
  public async Task Clinic_details_appear_on_the_page_and_in_its_data()
  {
    await site.ChangeSettingsAsync(settings =>
    {
      settings.WhatsApp = "010 1234 5678";
      settings.Phone = "03 512 3456";
      settings.SecondPhone = null;
      settings.AddressAr = "شارع التجربة";
      (settings.Latitude, settings.Longitude) = (29.97, 30.94);
      settings.WorkingDays = [new(DayOfWeek.Saturday, new(12, 0), new(21, 0)), new(DayOfWeek.Sunday, new(12, 0), new(21, 0))];
    });

    var html = await site.Browser().GetStringAsync("/contact", TestContext.Current.CancellationToken);

    Assert.Contains("https://wa.me/201012345678?text=", html);
    Assert.Contains("tel:&#x2B;2035123456", html.Replace("tel:+", "tel:&#x2B;"));
    Assert.Contains("https://www.google.com/maps/dir/?api=1&amp;destination=29.97,30.94", html);
    var clinic = Data(html).Single(node => node.GetProperty("@type").GetString() == "Dentist");
    Assert.Equal("+2035123456", clinic.GetProperty("telephone").GetString());
    Assert.Equal(29.97, clinic.GetProperty("geo").GetProperty("latitude").GetDouble());
    Assert.StartsWith("شارع التجربة", clinic.GetProperty("address").GetProperty("streetAddress").GetString());
    var hours = Assert.Single(clinic.GetProperty("openingHoursSpecification").EnumerateArray());
    Assert.Equal("12:00", hours.GetProperty("opens").GetString());
    Assert.Equal(2, hours.GetProperty("dayOfWeek").GetArrayLength());
    Assert.False(clinic.TryGetProperty("aggregateRating", out _));
  }

  [Fact]
  public async Task New_site_has_the_clinics_own_details()
  {
    await using var untouched = new ClinicSite();

    var html = await untouched.Browser().GetStringAsync("/contact", TestContext.Current.CancellationToken);

    Assert.Contains("https://wa.me/201005229681", html);
    var clinic = Data(html).Single(node => node.GetProperty("@type").GetString() == "Dentist");
    Assert.Equal(["+201005229681", "+201555543164"], clinic.GetProperty("telephone").EnumerateArray().Select(p => p.GetString()));
    Assert.Equal("الإسكندرية", clinic.GetProperty("address").GetProperty("addressLocality").GetString());
    Assert.Equal(
      ["العصافرة بحري", "العصافرة قبلي", "المندرة", "المنتزه", "سيدي بشر", "ميامي"],
      clinic.GetProperty("areaServed").EnumerateArray().Select(a => a.GetProperty("name").GetString()));
    var hours = Assert.Single(clinic.GetProperty("openingHoursSpecification").EnumerateArray());
    Assert.Equal("18:00", hours.GetProperty("opens").GetString());
    Assert.Equal(3, hours.GetProperty("dayOfWeek").GetArrayLength());
  }

  [Fact]
  public async Task Article_without_English_has_only_an_Arabic_address()
  {
    await site.InDatabaseAsync(db =>
    {
      db.Articles.Add(new() { Slug = "after-care", TitleAr = "العناية </script>", SummaryAr = "ملخص", BodyAr = "<p>نص</p>", PublishedAt = new(2027, 1, 1), UpdatedAt = new(2027, 1, 1) });
      db.Articles.Add(new() { Slug = "a-draft", TitleAr = "مسودة", UpdatedAt = new(2027, 1, 1) });
      return db.SaveChangesAsync();
    });
    var browser = site.Browser();

    var html = await browser.GetStringAsync("/articles/after-care", TestContext.Current.CancellationToken);
    Assert.DoesNotContain("hreflang=\"x-default\"", html);
    Assert.Contains(Data(html), node => node.GetProperty("@type").GetString() == "Article");
    Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync("/en/articles/after-care", TestContext.Current.CancellationToken)).StatusCode);
    Assert.Equal(HttpStatusCode.NotFound, (await browser.GetAsync("/articles/a-draft", TestContext.Current.CancellationToken)).StatusCode);
  }

  [Fact]
  public async Task Only_the_public_address_is_for_search_engines()
  {
    var token = TestContext.Current.CancellationToken;
    var browser = site.Browser();

    var page = await browser.GetAsync($"{ClinicSite.Url}/contact", token);
    Assert.False(page.Headers.Contains("X-Robots-Tag"));
    Assert.Contains($"Sitemap: {ClinicSite.Url}/sitemap.xml", await browser.GetStringAsync($"{ClinicSite.Url}/robots.txt", token));

    var copy = await browser.GetAsync("https://clinic.hosting.example/contact", token);
    Assert.Equal(["noindex, nofollow"], copy.Headers.GetValues("X-Robots-Tag"));
    var robots = await browser.GetStringAsync("https://clinic.hosting.example/robots.txt", token);
    Assert.DoesNotContain("Sitemap", robots);
    // They have to open a page to see that they may not list it.
    Assert.DoesNotMatch(@"Disallow: /\s", robots);
  }

  internal static List<JsonElement> Data(string html)
  {
    var script = Assert.Single(Script().Matches(html));
    return [.. JsonDocument.Parse(script.Groups[1].Value).RootElement.GetProperty("@graph").EnumerateArray()];
  }

  [GeneratedRegex("<script type=\"application/ld\\+json\">(.*?)</script>", RegexOptions.Singleline)]
  private static partial Regex Script();
}
