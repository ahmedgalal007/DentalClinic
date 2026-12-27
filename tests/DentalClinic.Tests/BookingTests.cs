using System.Net;
using DentalClinic.Web.Appointments;
using DentalClinic.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Tests;

public class BookingTests
{
  private static readonly DateTime _now = new(2027, 1, 4, 10, 0, 0);

  private static ClinicSettings Settings(TimeOnly opens, TimeOnly closes, int minutes = 30) => new()
  {
    OnlineBooking = true,
    RealAppointments = true,
    SlotMinutes = minutes,
    WorkingDays = [new(DayOfWeek.Monday, opens, closes)]
  };

  private static void UseRealAppointments(ClinicSettings settings)
  {
    var from = Settings(new(9, 0), new(14, 0));
    (settings.OnlineBooking, settings.RealAppointments, settings.WorkingDays) = (true, true, from.WorkingDays);
  }

  private static Dictionary<string, string> Visitor(string? time = null) => new()
  {
    ["Form.Name"] = "منى",
    ["Form.Phone"] = "01012345678",
    ["Form.Time"] = time ?? "",
    ["Form.TreatmentSlug"] = "dental-implants"
  };

  [Fact]
  public void Free_times_leave_out_the_next_two_hours_and_taken_times()
  {
    var days = AppointmentCalendar.FindOpenDays(Settings(new(9, 0), new(14, 0)), _now, new HashSet<DateTime> { _now.AddHours(3) });

    Assert.Equal([new(12, 0), new(12, 30), new(13, 30)], days[0].FreeTimes);
    Assert.Equal(3, days.Count);
    Assert.Equal(10, days[1].FreeTimes.Count);
  }

  [Fact]
  public void Evening_hours_can_end_at_midnight_or_later()
  {
    var midnight = AppointmentCalendar.FindOpenDays(Settings(new(22, 0), new(0, 0), 60), _now, new HashSet<DateTime>());
    var later = AppointmentCalendar.FindOpenDays(Settings(new(22, 0), new(1, 0), 60), _now, new HashSet<DateTime>());

    Assert.Equal([new(22, 0), new(23, 0)], midnight[0].FreeTimes);
    Assert.Equal([new(22, 0), new(23, 0)], later[0].FreeTimes);
  }

  [Fact]
  public void Days_off_are_left_out()
  {
    var settings = Settings(new(9, 0), new(14, 0));
    settings.DaysOff = [new(2027, 1, 11)];

    var days = AppointmentCalendar.FindOpenDays(settings, _now, new HashSet<DateTime>());

    Assert.Equal([new(2027, 1, 4), new(2027, 1, 18)], days.Select(d => d.Date));
  }

  [Fact]
  public async Task Booking_page_is_closed_when_the_admin_turned_it_off()
  {
    await using var site = new ClinicSite();
    var browser = site.Browser();

    var answer = await browser.GetAsync("/en/booking", TestContext.Current.CancellationToken);

    Assert.Equal("/en/contact", answer.Headers.Location?.OriginalString);
    Assert.DoesNotContain("/booking", await browser.GetStringAsync("/", TestContext.Current.CancellationToken));
  }

  [Fact]
  public async Task Without_real_appointments_the_visitor_sends_a_request()
  {
    await using var site = new ClinicSite();
    await site.ChangeSettingsAsync(settings => settings.OnlineBooking = true);
    var browser = site.Browser();

    var answer = await ClinicSite.PostAsync(browser, "/booking", Visitor());

    Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
    Assert.Contains("وصلنا طلبك", await browser.GetStringAsync("/booking", TestContext.Current.CancellationToken));
    var booking = await site.InDatabaseAsync(db => db.Bookings.SingleAsync());
    Assert.Null(booking.StartsAt);
    Assert.Equal("+201012345678", booking.Phone);
  }

  [Fact]
  public async Task Only_one_visitor_gets_a_time()
  {
    await using var site = new ClinicSite();
    await site.ChangeSettingsAsync(UseRealAppointments);
    const string page = "/en/booking?date=2027-01-11";

    var first = await ClinicSite.PostAsync(site.Browser(), page, Visitor("09:30"));
    var second = await ClinicSite.PostAsync(site.Browser(), page, Visitor("09:30"));

    Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
    Assert.Contains("just taken", await second.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    var booking = await site.InDatabaseAsync(db => db.Bookings.SingleAsync());
    Assert.Equal(new DateTime(2027, 1, 11, 9, 30, 0), booking.StartsAt);
  }

  [Theory]
  [InlineData("09:15")]
  [InlineData("14:00")]
  [InlineData("")]
  public async Task Time_that_was_not_offered_is_refused(string time)
  {
    await using var site = new ClinicSite();
    await site.ChangeSettingsAsync(UseRealAppointments);

    var answer = await ClinicSite.PostAsync(site.Browser(), "/booking?date=2027-01-11", Visitor(time));

    Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
    Assert.False(await site.InDatabaseAsync(db => db.Bookings.AnyAsync()));
  }

  [Fact]
  public async Task Spam_is_not_saved_and_many_forms_are_refused()
  {
    await using var site = new ClinicSite();
    await site.ChangeSettingsAsync(settings => settings.OnlineBooking = true);
    var fields = Visitor();
    fields["Form.Website"] = "https://spam.example";

    for (var i = 0; i < 10; i++) Assert.Equal(HttpStatusCode.Redirect, (await ClinicSite.PostAsync(site.Browser(), "/booking", fields)).StatusCode);

    Assert.Equal(HttpStatusCode.TooManyRequests, (await ClinicSite.PostAsync(site.Browser(), "/booking", fields)).StatusCode);
    Assert.False(await site.InDatabaseAsync(db => db.Bookings.AnyAsync()));
  }

  [Fact]
  public async Task Cancelled_time_is_free_again()
  {
    await using var site = new ClinicSite();
    await site.ChangeSettingsAsync(UseRealAppointments);
    const string page = "/booking?date=2027-01-11";
    await ClinicSite.PostAsync(site.Browser(), page, Visitor("09:30"));
    var id = await site.InDatabaseAsync(db => db.Bookings.Select(b => b.Id).SingleAsync());

    await ClinicSite.PostAsync(await site.StaffAsync(), "/admin/bookings", new() { ["id"] = $"{id}" }, "/admin/bookings?handler=Cancel");
    var answer = await ClinicSite.PostAsync(site.Browser(), page, Visitor("09:30"));

    Assert.Equal(HttpStatusCode.Redirect, answer.StatusCode);
    Assert.Equal(2, await site.InDatabaseAsync(db => db.Bookings.CountAsync()));
  }
}
