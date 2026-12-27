using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Videos;

public class VideoList(ClinicDb db, SiteContext site)
{
  /// <summary>The published videos in the page's language, newest first.</summary>
  public async Task<List<CaseVideo>> GetAsync()
  {
    var videos = await db.Videos.AsNoTracking().Where(v => v.IsPublished).OrderByDescending(v => v.CreatedAt).ToListAsync();
    if (site.IsEnglish) videos.RemoveAll(v => !v.HasEnglish);
    return videos;
  }
}
