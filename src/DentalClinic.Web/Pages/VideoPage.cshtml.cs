using DentalClinic.Web.Data;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DentalClinic.Web.Pages;

public class VideoPageModel(VideoList videos) : PageModel
{
  public CaseVideo Video { get; private set; } = null!;
  public List<CaseVideo> Others { get; private set; } = [];

  public async Task<IActionResult> OnGetAsync(int id)
  {
    var all = await videos.GetAsync();
    if (all.Find(v => v.Id == id) is not { } video) return NotFound();

    Video = video;
    // Those of the same treatment come first.
    Others = [.. all.Where(v => v != video).OrderByDescending(v => v.TreatmentSlug == video.TreatmentSlug).Take(4)];
    return Page();
  }
}
