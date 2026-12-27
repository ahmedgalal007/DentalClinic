using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using DentalClinic.Web.Data;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Html;

namespace DentalClinic.Web.Site;

/// <summary>
/// Describes the pages to search engines, as JSON-LD with the vocabulary of https://schema.org.
/// It may only say what the visitor also sees on the page, or search engines can ignore the whole site's data.
/// It holds no ratings: Google ignores those that a business gives about itself.
/// </summary>
public class StructuredData(SiteContext site)
{
  // Escapes < and &, so that no title can close the script element. Arabic stays readable.
  private static readonly JsonSerializerOptions _json = new() { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };

  // One clinic, doctor and site for both languages, so their names in the data don't depend on the page's.
  private string ClinicId => $"{site.BaseUrl}/#clinic";
  private string DoctorId => $"{site.BaseUrl}/#doctor";
  private string SiteId => $"{site.BaseUrl}/#website";

  public JsonObject Page(string type, string title, string? description) => new()
  {
    ["@type"] = type,
    ["@id"] = $"{site.Absolute(site.Path)}#page",
    ["url"] = site.Absolute(site.Path),
    ["name"] = title,
    ["description"] = description,
    ["inLanguage"] = site.Language,
    ["isPartOf"] = Reference(SiteId),
    ["about"] = Reference(ClinicId)
  };

  public JsonObject Doctor(ClinicSettings settings)
  {
    var doctor = new JsonObject
    {
      ["@type"] = "Person",
      ["@id"] = DoctorId,
      ["name"] = site.DoctorName,
      ["alternateName"] = site.T(Clinic.DoctorEn, Clinic.DoctorAr),
      ["jobTitle"] = new JsonArray([.. site.DoctorTitles.Select(t => JsonValue.Create(t))]),
      ["url"] = site.Absolute(Paths.Doctor),
      ["worksFor"] = Reference(ClinicId)
    };
    if (settings.DoctorPhotoId is { } photo) doctor["image"] = $"{site.BaseUrl}{Paths.Photo(photo)}";
    if (site.T(settings.DegreesAr ?? "", settings.DegreesEn ?? "") is { Length: > 0 } degrees)
    {
      doctor["hasCredential"] = new JsonObject { ["@type"] = "EducationalOccupationalCredential", ["name"] = degrees };
    }

    return doctor;
  }

  public JsonObject Service(TreatmentText text) => new()
  {
    ["@type"] = "Service",
    ["@id"] = $"{site.Absolute(site.Path)}#service",
    ["name"] = text.Name,
    ["serviceType"] = text.Name,
    ["description"] = text.Summary,
    ["url"] = site.Absolute(site.Path),
    ["provider"] = Reference(ClinicId),
    ["areaServed"] = Areas()
  };

  public JsonObject Video(CaseVideo video, string title, string summary) => new()
  {
    ["@type"] = "VideoObject",
    ["@id"] = $"{site.Absolute(site.Path)}#video",
    ["name"] = title,
    ["description"] = summary,
    ["thumbnailUrl"] = $"{site.BaseUrl}{Paths.Photo(video.CoverPhotoId)}",
    ["uploadDate"] = Iso(video.CreatedAt),
    ["embedUrl"] = YouTubeAddress.Player(video.YouTubeId),
    ["inLanguage"] = site.Language,
    ["publisher"] = Reference(ClinicId)
  };

  public JsonObject Article(Article article, string title, string summary)
  {
    var node = new JsonObject
    {
      ["@type"] = "Article",
      ["@id"] = $"{site.Absolute(site.Path)}#article",
      ["headline"] = title,
      ["description"] = summary,
      ["inLanguage"] = site.Language,
      ["datePublished"] = Iso(article.PublishedAt!.Value),
      ["dateModified"] = Iso(article.UpdatedAt),
      ["mainEntityOfPage"] = site.Absolute(site.Path),
      ["author"] = Reference(DoctorId),
      ["publisher"] = Reference(ClinicId)
    };
    if (article.PhotoId is { } photo) node["image"] = $"{site.BaseUrl}{Paths.Photo(photo)}";
    return node;
  }

  /// <param name="steps">From the home page to this one, each with its address without the language.</param>
  public JsonObject Trail(IEnumerable<(string Name, string Path)> steps) => new()
  {
    ["@type"] = "BreadcrumbList",
    ["itemListElement"] = new JsonArray([.. steps.Select((step, index) => new JsonObject
    {
      ["@type"] = "ListItem",
      ["position"] = index + 1,
      ["name"] = step.Name,
      ["item"] = site.Absolute(step.Path)
    })])
  };

  /// <summary>The script element for the page, which also describes the clinic and its site.</summary>
  public IHtmlContent ToHtml(ClinicSettings settings, IEnumerable<Treatment> treatments, IEnumerable<JsonObject> nodes)
  {
    var website = new JsonObject
    {
      ["@type"] = "WebSite",
      ["@id"] = SiteId,
      ["url"] = $"{site.BaseUrl}/",
      ["name"] = site.ClinicName,
      ["inLanguage"] = new JsonArray("ar", "en"),
      ["publisher"] = Reference(ClinicId)
    };
    var data = new JsonObject
    {
      ["@context"] = "https://schema.org",
      ["@graph"] = new JsonArray([Dentist(settings, treatments), website, .. nodes])
    };
    return new HtmlString($"<script type=\"application/ld+json\">{data.ToJsonString(_json)}</script>");
  }

  private JsonObject Dentist(ClinicSettings settings, IEnumerable<Treatment> treatments)
  {
    var address = new JsonObject
    {
      ["@type"] = "PostalAddress",
      ["addressLocality"] = site.T(Clinic.CityAr, Clinic.CityEn),
      ["addressRegion"] = site.T(Clinic.RegionAr, Clinic.RegionEn),
      ["addressCountry"] = "EG"
    };
    var district = site.T(Clinic.DistrictAr, Clinic.DistrictEn);
    var street = site.T(settings.AddressAr ?? "", settings.AddressEn ?? "");
    address["streetAddress"] = street.Length == 0 ? district : $"{street}{site.T("، ", ", ")}{district}";

    var clinic = new JsonObject
    {
      ["@type"] = "Dentist",
      ["@id"] = ClinicId,
      ["name"] = site.ClinicName,
      ["alternateName"] = site.T(Clinic.NameEn, Clinic.NameAr),
      ["url"] = $"{site.BaseUrl}/",
      ["image"] = settings.EntrancePhotoId is { } photo
        ? $"{site.BaseUrl}{Paths.Photo(photo)}" : $"{site.BaseUrl}{Paths.SharePicture}",
      ["address"] = address,
      ["areaServed"] = Areas(),
      ["employee"] = Reference(DoctorId),
      ["hasOfferCatalog"] = new JsonObject
      {
        ["@type"] = "OfferCatalog",
        ["name"] = site.T("العلاجات", "Treatments"),
        ["itemListElement"] = new JsonArray([.. treatments.Select(t => new JsonObject
        {
          ["@type"] = "Offer",
          ["itemOffered"] = new JsonObject
          {
            ["@type"] = "Service",
            ["name"] = site.Text(t).Name,
            ["url"] = site.Absolute("/" + t.Slug)
          }
        })])
      }
    };

    string?[] numbers = [settings.Phone ?? settings.WhatsApp, settings.SecondPhone];
    var phones = numbers.Select(PhoneNumber.Normalize).OfType<string>().Select(number => JsonValue.Create($"+{number}")).ToArray();
    if (phones.Length > 0) clinic["telephone"] = phones.Length == 1 ? phones[0] : new JsonArray(phones);
    if (settings is { Latitude: { } latitude, Longitude: { } longitude })
    {
      clinic["geo"] = new JsonObject
      {
        ["@type"] = "GeoCoordinates",
        ["latitude"] = latitude,
        ["longitude"] = longitude
      };
      clinic["hasMap"] = $"https://www.google.com/maps/search/?api=1&query={MapLocation.Format(latitude, longitude)}";
    }

    if (settings.WorkingDays.Count > 0)
    {
      clinic["openingHoursSpecification"] = new JsonArray([.. settings.WorkingDays
        .GroupBy(d => (d.Opens, d.Closes))
        .Select(hours => new JsonObject
        {
          ["@type"] = "OpeningHoursSpecification",
          ["dayOfWeek"] = new JsonArray([.. hours.Select(d => JsonValue.Create($"https://schema.org/{d.Day}"))]),
          ["opens"] = hours.Key.Opens.ToString("HH:mm"),
          ["closes"] = hours.Key.Closes.ToString("HH:mm")
        })]);
    }

    string?[] profiles = [settings.GoogleProfileUrl, settings.FacebookUrl, settings.InstagramUrl];
    var sameAs = profiles.Where(url => !string.IsNullOrWhiteSpace(url)).Select(url => JsonValue.Create(url)).ToArray();
    if (sameAs.Length > 0) clinic["sameAs"] = new JsonArray(sameAs);
    return clinic;
  }

  private JsonArray Areas() => new([.. site.Areas.Select(name => new JsonObject
  {
    ["@type"] = "Place",
    ["name"] = name,
    ["containedInPlace"] = City()
  })]);

  private JsonObject City() => new()
  {
    ["@type"] = "City",
    ["name"] = site.T(Clinic.CityAr, Clinic.CityEn)
  };

  private static JsonObject Reference(string id) => new() { ["@id"] = id };

  private static string Iso(DateTime utc) => DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ");
}
