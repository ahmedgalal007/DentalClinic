using System.Globalization;
using DentalClinic.Web.Appointments;
using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace DentalClinic.Web.Pages;

[EnableRateLimiting("forms")]
public class BookModel(AppointmentCalendar calendar, SiteContext site) : PageModel
{
  public record DoneBooking(string Name, DateTime? StartsAt);

  public class BookingForm
  {
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Time { get; set; }
    public string? TreatmentSlug { get; set; }
    public string? Note { get; set; }
    public string? Website { get; set; }
  }

  [BindProperty] public BookingForm Form { get; set; } = new();
  [BindProperty(SupportsGet = true)] public DateOnly? Date { get; set; }

  public ClinicSettings Settings { get; private set; } = null!;
  public List<OpenDay> Days { get; private set; } = [];

  /// <summary>The day whose times are shown. Null when no day has any left, or when visitors don't pick a time.</summary>
  public OpenDay? Day { get; private set; }
  public DoneBooking? Done { get; private set; }

  public async Task<IActionResult> OnGetAsync()
  {
    if (!await LoadAsync()) return Redirect(site.To(Paths.Contact));

    if (TempData["Name"] is string name)
    {
      Done = new(name, TempData["StartsAt"] is DateTime start ? start : null);
    }

    return Page();
  }

  public async Task<IActionResult> OnPostAsync()
  {
    if (!await LoadAsync()) return Redirect(site.To(Paths.Contact));

    var name = Form.Name?.Trim();
    if (string.IsNullOrEmpty(name) || name.Length > 100)
    {
      ModelState.AddModelError("Form.Name", site.T("اكتب اسمك.", "Enter your name."));
    }

    var phone = PhoneNumber.Normalize(Form.Phone);
    if (phone is null)
    {
      ModelState.AddModelError("Form.Phone", site.T("اكتب رقمًا صحيحًا، مثل 01012345678.", "Enter a valid number, such as 01012345678."));
    }

    if (Form.Note?.Length > 500) ModelState.AddModelError("Form.Note", site.T("الملاحظات طويلة.", "The notes are too long."));

    DateTime? start = null;
    if (Settings.TakesAppointments)
    {
      if (Day is not null && Day.Date == Date
        && TimeOnly.TryParseExact(Form.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
      {
        start = Day.Date.ToDateTime(time);
      }
      else ModelState.AddModelError("", site.T("اختر ساعة من المواعيد المتاحة.", "Choose one of the free times."));
    }

    if (!ModelState.IsValid) return Page();

    // A program that fills in every field gets the usual answer, so it doesn't learn why nothing was saved.
    if (string.IsNullOrEmpty(Form.Website))
    {
      var treatments = await site.GetTreatmentsAsync();
      var isBooked = await calendar.AddAsync(Settings, new Booking
      {
        Name = name!,
        Phone = "+" + phone,
        TreatmentSlug = treatments.Find(t => t.Slug == Form.TreatmentSlug)?.Slug,
        Note = string.IsNullOrWhiteSpace(Form.Note) ? null : Form.Note.Trim(),
        StartsAt = start
      });
      if (!isBooked)
      {
        await LoadAsync();
        ModelState.AddModelError("", site.T("حجز شخص آخر هذا الموعد للتو. اختر موعدًا آخر.", "Somebody has just taken this time. Choose another one."));
        return Page();
      }
    }

    TempData["Name"] = name;
    if (start is not null) TempData["StartsAt"] = start;
    return Redirect(site.To(Paths.Booking));
  }

  /// <summary>False when online booking is off.</summary>
  private async Task<bool> LoadAsync()
  {
    Settings = await site.GetSettingsAsync();
    if (!Settings.OnlineBooking) return false;

    if (Settings.TakesAppointments)
    {
      Days = await calendar.GetOpenDaysAsync(Settings);
      Day = Days.Find(d => d.Date == Date && d.FreeTimes.Count > 0) ?? Days.Find(d => d.FreeTimes.Count > 0);
    }

    return true;
  }
}
