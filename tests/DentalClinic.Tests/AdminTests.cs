using System.Net;
using DentalClinic.Web.Pages.Admin;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Tests;

public class AdminTests(ClinicSite site) : IClassFixture<ClinicSite>
{
  private static readonly string[] _pages =
  [
    "/admin", "/admin/bookings", "/admin/clinic", "/admin/home", "/admin/treatments", "/admin/treatment/1", "/admin/cases", "/admin/videos",
    "/admin/video",
    "/admin/articles", "/admin/article", "/admin/password"
  ];

  [Fact]
  public async Task Only_staff_can_open_the_admin()
  {
    var (visitor, staff) = (site.Browser(), await site.StaffAsync());
    foreach (var page in _pages)
    {
      var answer = await visitor.GetAsync(page, TestContext.Current.CancellationToken);
      Assert.Contains("/admin/signin", answer.Headers.Location?.OriginalString);
      Assert.Equal(HttpStatusCode.OK, (await staff.GetAsync(page, TestContext.Current.CancellationToken)).StatusCode);
    }
  }

  [Fact]
  public async Task Changing_a_text_without_approval_takes_it_out_of_search()
  {
    var staff = await site.StaffAsync();
    var id = await site.InDatabaseAsync(db => db.Treatments.Where(t => t.Slug == "dentures").Select(t => t.Id).SingleAsync());
    var page = $"/admin/treatment/{id}";
    Task<DateOnly?> ReviewedAsync() => site.InDatabaseAsync(db => db.Treatments.Where(t => t.Id == id).Select(t => t.ReviewedOn).SingleAsync());
    var treatment = await site.InDatabaseAsync(db => db.Treatments.AsNoTracking().SingleAsync(t => t.Id == id));
    Dictionary<string, string> Fields(string name)
    {
      treatment.Ar.Name = name;
      return new[] { ("Ar", TreatmentModel.TextForm.From(treatment.Ar)), ("En", TreatmentModel.TextForm.From(treatment.En)) }
        .SelectMany(form => typeof(TreatmentModel.TextForm).GetProperties()
          .Select(p => KeyValuePair.Create($"{form.Item1}.{p.Name}", (string?)p.GetValue(form.Item2) ?? "")))
        .ToDictionary();
    }

    await ClinicSite.PostAsync(staff, page, Fields("الأطقم"), page + "?handler=Approve");
    Assert.Equal(new DateOnly(2027, 1, 4), await ReviewedAsync());
    await ClinicSite.PostAsync(staff, page, Fields("الأطقم"));
    Assert.NotNull(await ReviewedAsync());
    await ClinicSite.PostAsync(staff, page, Fields("أطقم"));
    Assert.Null(await ReviewedAsync());
  }

  [Fact]
  public async Task Article_is_cleaned_before_it_is_saved()
  {
    var staff = await site.StaffAsync();
    await ClinicSite.PostAsync(staff, "/admin/article", new()
    {
      ["Form.TitleAr"] = "مقال",
      ["Form.SummaryAr"] = "ملخص",
      ["Form.Slug"] = "clean-me",
      ["Form.BodyAr"] = "<h2 onclick=\"x()\">عنوان</h2><script>x()</script><p>نص <a href=\"javascript:x()\">رابط</a></p>"
    }, "/admin/article?handler=Publish");

    var html = await site.Browser().GetStringAsync("/articles/clean-me", TestContext.Current.CancellationToken);

    Assert.Contains("<h2>عنوان</h2>", html);
    Assert.DoesNotContain("x()", html);
  }
}
