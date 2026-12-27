using System.Globalization;
using DentalClinic.Web.Data;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Site;

/// <summary>The language, addresses and clinic details of the page that is being shown.</summary>
public class SiteContext
{
  private readonly ClinicDb _db;
  private ClinicSettings? _settings;
  private List<Treatment>? _treatments;

  public SiteContext(ClinicDb db, IHttpContextAccessor accessor, IConfiguration configuration)
  {
    _db = db;
    var http = accessor.HttpContext!;
    // The error page runs again under its own address, and must keep the visitor's language.
    var original = http.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
    (IsEnglish, Path) = Split(original ?? http.Request.Path);

    var url = configuration["Site:Url"];
    BaseUrl = string.IsNullOrWhiteSpace(url) ? $"{http.Request.Scheme}://{http.Request.Host}" : url.TrimEnd('/');
    IsPublic = IsPublicAddress(http.Request, configuration);
  }

  public bool IsEnglish { get; }

  /// <summary>The page's address without its language, such as "/contact".</summary>
  public string Path { get; }

  /// <summary>The site's public address, without a slash at the end.</summary>
  public string BaseUrl { get; }

  /// <summary>Whether search engines may list what is at this address.</summary>
  public bool IsPublic { get; }

  /// <summary>
  /// Only the address in Site:Url is public. A test copy, or the hosting's own address of the site, would compete with it in search results.
  /// </summary>
  public static bool IsPublicAddress(HttpRequest request, IConfiguration configuration) =>
    Uri.TryCreate(configuration["Site:Url"], UriKind.Absolute, out var url)
    && string.Equals(url.Host, request.Host.Host, StringComparison.OrdinalIgnoreCase);

  public string Language => IsEnglish ? "en" : "ar";
  public string ClinicName => T(Clinic.NameAr, Clinic.NameEn);
  public string DoctorName => T(Clinic.DoctorAr, Clinic.DoctorEn);
  public string[] Areas => IsEnglish ? Clinic.AreasEn : Clinic.AreasAr;
  public string[] DoctorTitles => IsEnglish ? Clinic.DoctorTitlesEn : Clinic.DoctorTitlesAr;

  /// <summary>Arabic is at the root of the site, and English under /en.</summary>
  public static (bool IsEnglish, string Path) Split(string? path)
  {
    path = "/" + (path ?? "").Trim('/').ToLowerInvariant();
    if (path == "/en") return (true, "/");
    return path.StartsWith("/en/") ? (true, path[3..]) : (false, path);
  }

  public static string PathIn(bool english, string path) => !english ? path : path == "/" ? "/en" : "/en" + path;

  public string T(string arabic, string english) => IsEnglish ? english : arabic;

  public string To(string path) => PathIn(IsEnglish, path);

  public string Absolute(string path) => BaseUrl + To(path);

  public TreatmentText Text(Treatment treatment) => IsEnglish ? treatment.En : treatment.Ar;

  public async Task<ClinicSettings> GetSettingsAsync() => _settings ??= await _db.Settings.AsNoTracking().SingleAsync();

  public async Task<List<Treatment>> GetTreatmentsAsync() =>
    _treatments ??= await _db.Treatments.AsNoTracking().OrderBy(t => t.Order).ToListAsync();

  /// <param name="about">What the message starts with. The visitor can change it before sending.</param>
  public string? WhatsAppUrl(ClinicSettings settings, string? about = null)
  {
    if (PhoneNumber.Normalize(settings.WhatsApp) is not { } number) return null;

    about ??= T("السلام عليكم، أريد الاستفسار عن علاج في العيادة.", "Hello, I would like to ask about a treatment at the clinic.");
    return $"https://wa.me/{number}?text={Uri.EscapeDataString(about)}";
  }

  public static string? CallUrl(ClinicSettings settings) => CallUrl(settings.Phone);

  public static string? CallUrl(string? phone) => PhoneNumber.Normalize(phone) is { } number ? $"tel:+{number}" : null;

  public string? DirectionsUrl(ClinicSettings settings) => settings is { Latitude: { } latitude, Longitude: { } longitude }
    ? $"https://www.google.com/maps/dir/?api=1&destination={MapLocation.Format(latitude, longitude)}"
    : null;

  public string? MapUrl(ClinicSettings settings) => settings is { Latitude: { } latitude, Longitude: { } longitude }
    ? $"https://www.google.com/maps?q={MapLocation.Format(latitude, longitude)}&z=16&hl={Language}&output=embed"
    : null;

  public string DayName(DayOfWeek day) => CultureInfo.CurrentUICulture.DateTimeFormat.GetDayName(day);

  public string Time(TimeOnly time) => time.ToString("h:mm tt", CultureInfo.CurrentUICulture);

  public string Date(DateOnly date) => date.ToString("dddd d MMMM", CultureInfo.CurrentUICulture);
}
