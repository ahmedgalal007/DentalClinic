using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages;

/// <summary>Every address that no other page has comes here, so an unknown one is answered with 404.</summary>
public class TreatmentModel(ClinicDb db, SiteContext site, VideoList videos) : PageModel
{
  public Treatment Treatment { get; private set; } = null!;
  public Treatment? Parent { get; private set; }
  public List<Treatment> Children { get; private set; } = [];
  public List<CaseVideo> Videos { get; private set; } = [];
  public List<Case> Cases { get; private set; } = [];

  public async Task<IActionResult> OnGetAsync()
  {
    var slug = site.Path.TrimStart('/');
    var treatments = await site.GetTreatmentsAsync();
    if (treatments.Find(t => t.Slug == slug) is not { } treatment) return NotFound();

    Treatment = treatment;
    Parent = treatments.Find(t => slug.StartsWith(t.Slug + "/"));
    Children = treatments.FindAll(t => t.Slug.StartsWith(slug + "/"));
    Cases = await db.Cases.AsNoTracking()
      .Where(c => c.IsPublished && (c.TreatmentSlug == slug || c.TreatmentSlug.StartsWith(slug + "/")))
      .OrderByDescending(c => c.CreatedAt).Take(6).ToListAsync();
    Videos = [.. (await videos.GetAsync()).Where(v => v.TreatmentSlug == slug || v.TreatmentSlug.StartsWith(slug + "/")).Take(4)];
    return Page();
  }
}
