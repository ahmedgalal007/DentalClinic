using System.Globalization;
using DentalClinic.Web.Data;
using DentalClinic.Web.Photos;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class ClinicModel(ClinicDb db, PhotoStore photos) : PageModel
{
  /// <summary>The Egyptian week starts on Saturday.</summary>
  public static readonly DayOfWeek[] Week =
  [
    DayOfWeek.Saturday, DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday
  ];

  public class HoursOfDay
  {
    public string? Opens { get; set; }
    public string? Closes { get; set; }
  }

  public class ClinicForm
  {
    public string? Phone { get; set; }
    public string? SecondPhone { get; set; }
    public string? WhatsApp { get; set; }
    public string? AddressAr { get; set; }
    public string? AddressEn { get; set; }
    public string? LandmarkAr { get; set; }
    public string? LandmarkEn { get; set; }
    public string? Map { get; set; }
    public string? GoogleProfileUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public List<HoursOfDay> Hours { get; set; } = [];
    public List<string> DaysOff { get; set; } = [];
    public string? NewDayOff { get; set; }
    public bool OnlineBooking { get; set; }
    public bool RealAppointments { get; set; }
    public int SlotMinutes { get; set; } = 30;
    public string? DegreesAr { get; set; }
    public string? DegreesEn { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? SyndicateNumber { get; set; }
    public IFormFile? DoctorPhoto { get; set; }
    public IFormFile? EntrancePhoto { get; set; }
  }

  [BindProperty] public ClinicForm Form { get; set; } = new();
  public Guid? DoctorPhotoId { get; private set; }
  public Guid? EntrancePhotoId { get; private set; }

  public async Task OnGetAsync()
  {
    var settings = await db.Settings.AsNoTracking().SingleAsync();
    Form = new()
    {
      Phone = settings.Phone,
      SecondPhone = settings.SecondPhone,
      WhatsApp = settings.WhatsApp,
      AddressAr = settings.AddressAr,
      AddressEn = settings.AddressEn,
      LandmarkAr = settings.LandmarkAr,
      LandmarkEn = settings.LandmarkEn,
      Map = settings is { Latitude: { } latitude, Longitude: { } longitude }
        ? MapLocation.Format(latitude, longitude).Replace(",", ", ") : null,
      GoogleProfileUrl = settings.GoogleProfileUrl,
      FacebookUrl = settings.FacebookUrl,
      InstagramUrl = settings.InstagramUrl,
      Hours = [.. Week.Select(day => settings.WorkingDays.Find(d => d.Day == day) is { } hours
        ? new HoursOfDay { Opens = hours.Opens.ToString("HH:mm"), Closes = hours.Closes.ToString("HH:mm") }
        : new HoursOfDay())],
      DaysOff = [.. settings.DaysOff.Order().Select(d => d.ToString("yyyy-MM-dd"))],
      OnlineBooking = settings.OnlineBooking,
      RealAppointments = settings.RealAppointments,
      SlotMinutes = settings.SlotMinutes,
      DegreesAr = settings.DegreesAr,
      DegreesEn = settings.DegreesEn,
      YearsOfExperience = settings.YearsOfExperience,
      SyndicateNumber = settings.SyndicateNumber
    };
    DoctorPhotoId = settings.DoctorPhotoId;
    EntrancePhotoId = settings.EntrancePhotoId;
  }

  public async Task<IActionResult> OnPostAsync()
  {
    var settings = await db.Settings.SingleAsync();
    DoctorPhotoId = settings.DoctorPhotoId;
    EntrancePhotoId = settings.EntrancePhotoId;
    // The page shows seven days again when something is wrong.
    while (Form.Hours.Count < Week.Length) Form.Hours.Add(new());
    Form.DaysOff.RemoveAll(d => ReadDate(d) is null);

    if (Form.Phone is not null && PhoneNumber.Normalize(Form.Phone) is null) Problem("رقم الهاتف غير صحيح.");
    if (Form.SecondPhone is not null && PhoneNumber.Normalize(Form.SecondPhone) is null) Problem("رقم الهاتف الثاني غير صحيح.");
    if (Form.WhatsApp is not null && PhoneNumber.Normalize(Form.WhatsApp) is null) Problem("رقم واتساب غير صحيح.");
    if (Form.SlotMinutes is < 10 or > 240) Problem("مدة الزيارة بين 10 و240 دقيقة.");
    foreach (var url in new[] { Form.GoogleProfileUrl, Form.FacebookUrl, Form.InstagramUrl })
    {
      if (url is not null && !url.StartsWith("https://")) Problem($"يجب أن يبدأ الرابط بـ https:// : {url}");
    }

    var place = MapLocation.Parse(Form.Map);
    if (Form.Map is not null && place is null)
    {
      Problem("لا يحتوي رابط الخريطة على المكان. الروابط القصيرة لا تكفي: افتح الرابط على الكمبيوتر، ثم انسخ العنوان الطويل من شريط المتصفح.");
    }

    List<WorkingDay> workingDays = [];
    for (var i = 0; i < Week.Length; i++)
    {
      var (opens, closes) = (ReadTime(Form.Hours[i].Opens), ReadTime(Form.Hours[i].Closes));
      if (opens is { } from && closes is { } to && from != to) workingDays.Add(new(Week[i], from, to));
      else if (opens is not null || closes is not null)
      {
        Problem($"أكمل مواعيد يوم {CultureInfo.CurrentUICulture.DateTimeFormat.GetDayName(Week[i])}.");
      }
    }

    if (Form is { OnlineBooking: true, RealAppointments: true } && workingDays.Count == 0)
    {
      Problem("اكتب المواعيد أولًا حتى يختار المريض ساعة منها.");
    }

    var doctorPhoto = await AddPhotoAsync(Form.DoctorPhoto);
    var entrancePhoto = await AddPhotoAsync(Form.EntrancePhoto);
    if (!ModelState.IsValid) return Page();

    settings.Phone = Form.Phone?.Trim();
    settings.SecondPhone = Form.SecondPhone?.Trim();
    settings.WhatsApp = Form.WhatsApp?.Trim();
    settings.AddressAr = Form.AddressAr?.Trim();
    settings.AddressEn = Form.AddressEn?.Trim();
    settings.LandmarkAr = Form.LandmarkAr?.Trim();
    settings.LandmarkEn = Form.LandmarkEn?.Trim();
    settings.Latitude = place?.Latitude;
    settings.Longitude = place?.Longitude;
    settings.GoogleProfileUrl = Form.GoogleProfileUrl;
    settings.FacebookUrl = Form.FacebookUrl;
    settings.InstagramUrl = Form.InstagramUrl;
    settings.WorkingDays = workingDays;
    settings.DaysOff = [.. Form.DaysOff.Append(Form.NewDayOff).Select(ReadDate).OfType<DateOnly>().Distinct().Order()];
    settings.OnlineBooking = Form.OnlineBooking;
    settings.RealAppointments = Form.RealAppointments;
    settings.SlotMinutes = Form.SlotMinutes;
    settings.DegreesAr = Form.DegreesAr?.Trim();
    settings.DegreesEn = Form.DegreesEn?.Trim();
    settings.YearsOfExperience = Form.YearsOfExperience;
    settings.SyndicateNumber = Form.SyndicateNumber?.Trim();
    if (doctorPhoto is not null)
    {
      await photos.RemoveAsync(settings.DoctorPhotoId);
      settings.DoctorPhotoId = doctorPhoto;
    }

    if (entrancePhoto is not null)
    {
      await photos.RemoveAsync(settings.EntrancePhotoId);
      settings.EntrancePhotoId = entrancePhoto;
    }

    await db.SaveChangesAsync();
    TempData["Saved"] = "حُفظت بيانات العيادة.";
    return RedirectToPage();
  }

  private async Task<Guid?> AddPhotoAsync(IFormFile? file)
  {
    if (file is null) return null;

    var id = await photos.AddAsync(file);
    if (id is null) Problem($"لا يمكن قراءة الصورة {file.FileName}. ارفع صورة JPG أو PNG أو WebP أصغر من 15 ميجابايت.");
    return id;
  }

  private void Problem(string text) => ModelState.AddModelError("", text);

  private static TimeOnly? ReadTime(string? text) =>
    TimeOnly.TryParseExact(text, ["HH:mm", "HH:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ? time : null;

  private static DateOnly? ReadDate(string? text) =>
    DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
}
