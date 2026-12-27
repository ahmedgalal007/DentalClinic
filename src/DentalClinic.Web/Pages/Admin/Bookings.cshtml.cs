using DentalClinic.Web.Appointments;
using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class BookingsModel(ClinicDb db, AppointmentCalendar calendar, SiteContext site, TimeProvider clock) : PageModel
{
  private const int EarlierShown = 100;
  private List<Treatment> _treatments = [];

  public List<(string Heading, List<Booking> Bookings)> Groups { get; private set; } = [];

  public async Task OnGetAsync()
  {
    _treatments = await site.GetTreatmentsAsync();
    var today = clock.LocalNow().Date;
    var bookings = db.Bookings.AsNoTracking();
    Groups =
    [
      ("جديدة", await bookings.Where(b => b.Status == BookingStatus.New).OrderBy(b => b.CreatedAt).ToListAsync()),
      ("مؤكدة", await bookings.Where(b => b.Status == BookingStatus.Confirmed && b.StartsAt >= today).OrderBy(b => b.StartsAt).ToListAsync()),
      ("سابقة وملغاة", await bookings
        .Where(b => b.Status == BookingStatus.Cancelled || (b.Status == BookingStatus.Confirmed && b.StartsAt < today))
        .OrderByDescending(b => b.CreatedAt).Take(EarlierShown).ToListAsync())
    ];
  }

  public string? TreatmentName(Booking booking) => _treatments.Find(t => t.Slug == booking.TreatmentSlug)?.Ar.Name;

  public async Task<IActionResult> OnPostConfirmAsync(int id, DateTime? startsAt)
  {
    if (await db.Bookings.FindAsync(id) is not { } booking) return RedirectToPage();

    if (startsAt is null) ModelState.AddModelError("", "اكتب الموعد أولًا.");
    else
    {
      booking.StartsAt = startsAt;
      booking.Status = BookingStatus.Confirmed;
      if (await calendar.SaveAsync()) return RedirectToPage();

      ModelState.AddModelError("", "يوجد حجز آخر في هذا الموعد.");
    }

    await OnGetAsync();
    return Page();
  }

  public async Task<IActionResult> OnPostCancelAsync(int id)
  {
    if (await db.Bookings.FindAsync(id) is { } booking)
    {
      booking.Status = BookingStatus.Cancelled;
      await db.SaveChangesAsync();
    }

    return RedirectToPage();
  }

  public async Task<IActionResult> OnPostDeleteAsync(int id)
  {
    await db.Bookings.Where(b => b.Id == id).ExecuteDeleteAsync();
    TempData["Saved"] = "حُذفت بيانات الحجز.";
    return RedirectToPage();
  }
}
