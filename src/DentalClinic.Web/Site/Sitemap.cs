using System.Xml.Linq;
using DentalClinic.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Site;

public static class Sitemap
{
  private static readonly XNamespace _map = "http://www.sitemaps.org/schemas/sitemap/0.9";
  private static readonly XNamespace _html = "http://www.w3.org/1999/xhtml";

  public static void MapSitemap(this IEndpointRouteBuilder app)
  {
    app.MapGet("/sitemap.xml", async (SiteContext site, ClinicDb db) =>
    {
      List<XElement> pages = [];
      void Add(string path, bool hasEnglish = true, DateTime? changed = null)
      {
        foreach (var english in hasEnglish ? new[] { false, true } : [false])
        {
          var url = new XElement(_map + "url", new XElement(_map + "loc", site.BaseUrl + SiteContext.PathIn(english, path)));
          if (changed is { } day) url.Add(new XElement(_map + "lastmod", day.ToString("yyyy-MM-dd")));
          if (hasEnglish) url.Add(Alternate("ar", false), Alternate("en", true), Alternate("x-default", false));
          pages.Add(url);
        }

        XElement Alternate(string language, bool english) => new(_html + "link",
          new XAttribute("rel", "alternate"), new XAttribute("hreflang", language),
          new XAttribute("href", site.BaseUrl + SiteContext.PathIn(english, path)));
      }

      Add(Paths.Home);
      foreach (var treatment in (await site.GetTreatmentsAsync()).Where(t => t.ReviewedOn is not null)) Add("/" + treatment.Slug);
      Add(Paths.Doctor);
      if (await db.Cases.AnyAsync(c => c.IsPublished)) Add(Paths.Cases);
      var videos = await db.Videos.AsNoTracking().Where(v => v.IsPublished).ToListAsync();
      if (videos.Count > 0) Add(Paths.Videos, videos.Any(v => v.HasEnglish));
      foreach (var video in videos) Add(Paths.Video(video.Id), video.HasEnglish);
      Add(Paths.Contact);
      var articles = await db.Articles.AsNoTracking().Where(a => a.PublishedAt != null).ToListAsync();
      if (articles.Count > 0) Add(Paths.Articles, articles.Any(a => a.HasEnglish));
      foreach (var article in articles) Add($"{Paths.Articles}/{article.Slug}", article.HasEnglish, article.UpdatedAt);

      var document = new XElement(_map + "urlset", new XAttribute(XNamespace.Xmlns + "xhtml", _html), pages);
      return Results.Text($"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n{document}", "application/xml");
    });

    app.MapGet("/robots.txt", (SiteContext site, IHostEnvironment environment) => Results.Text(environment.IsProduction()
      ? $"User-agent: *\nDisallow: /admin\n\nSitemap: {site.BaseUrl}/sitemap.xml\n"
      // A test copy of the site must not compete with the real one.
      : "User-agent: *\nDisallow: /\n"));
  }
}
