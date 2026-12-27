using DentalClinic.Web.Data;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages;

public class IndexModel(ClinicDb db, VideoList videos) : PageModel
{
  public List<Case> Cases { get; private set; } = [];

  /// <summary>The large one at the top. Without a choice in the admin, it is the newest.</summary>
  public CaseVideo? MainVideo { get; private set; }
  public List<CaseVideo> Videos { get; private set; } = [];

  public async Task OnGetAsync()
  {
    Cases = await db.Cases.AsNoTracking()
      .Where(c => c.IsPublished).OrderByDescending(c => c.CreatedAt).Take(3).ToListAsync();
    Videos = await videos.GetAsync();
    MainVideo = Videos.Find(v => v.IsMain) ?? Videos.FirstOrDefault();
    Videos = [.. Videos.Where(v => v != MainVideo).Take(8)];
  }
}
