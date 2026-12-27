using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Appointments;

/// <summary>A day that the clinic is open, with the times that nobody has taken. A full day has none.</summary>
public record OpenDay(DateOnly Date, IReadOnlyList<TimeOnly> FreeTimes);

public class AppointmentCalendar(ClinicDb db, TimeProvider clock)
{
  private const int DaysAhead = 21;
  private static readonly TimeSpan _notice = TimeSpan.FromHours(2);

  public async Task<List<OpenDay>> GetOpenDaysAsync(ClinicSettings settings)
  {
    var now = clock.LocalNow();
    var taken = (await db.Bookings
      .Where(b => b.StartsAt >= now && b.Status != BookingStatus.Cancelled)
      .Select(b => b.StartsAt!.Value).ToListAsync()).ToHashSet();
    return FindOpenDays(settings, now, taken);
  }

  public static List<OpenDay> FindOpenDays(ClinicSettings settings, DateTime now, IReadOnlySet<DateTime> taken)
  {
    var length = TimeSpan.FromMinutes(settings.SlotMinutes);
    List<OpenDay> days = [];
    for (var i = 0; i < DaysAhead; i++)
    {
      var date = DateOnly.FromDateTime(now).AddDays(i);
      if (settings.DaysOff.Contains(date) || settings.WorkingDays.Find(d => d.Day == date.DayOfWeek) is not { } hours) continue;

      List<TimeOnly> free = [];
      // Hours can end at midnight or later. A visit still starts on the day itself.
      var closes = date.AddDays(hours.Closes <= hours.Opens ? 1 : 0).ToDateTime(hours.Closes);
      for (var start = date.ToDateTime(hours.Opens); start + length <= closes && start.Day == date.Day; start += length)
      {
        // An older booking can overlap when the length of a visit was changed after it.
        if (start >= now + _notice && !taken.Any(t => t < start + length && t + length > start)) free.Add(TimeOnly.FromDateTime(start));
      }

      // Today's hours can be over already.
      if (free.Count > 0 || i > 0) days.Add(new(date, free));
    }

    return days;
  }

  /// <summary>False when somebody else has taken the time.</summary>
  public async Task<bool> AddAsync(ClinicSettings settings, Booking booking)
  {
    if (booking.StartsAt is { } start)
    {
      var day = (await GetOpenDaysAsync(settings)).Find(d => d.Date == DateOnly.FromDateTime(start));
      if (day?.FreeTimes.Contains(TimeOnly.FromDateTime(start)) != true) return false;
    }

    booking.CreatedAt = clock.GetUtcNow().UtcDateTime;
    db.Bookings.Add(booking);
    return await SaveAsync();
  }

  /// <summary>Saves changes of bookings. False when two of them would have the same time.</summary>
  public async Task<bool> SaveAsync()
  {
    try
    {
      await db.SaveChangesAsync();
      return true;
    }
    catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 })
    {
      return false;
    }
  }
}
