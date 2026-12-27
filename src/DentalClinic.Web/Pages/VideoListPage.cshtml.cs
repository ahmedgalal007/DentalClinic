using DentalClinic.Web.Data;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DentalClinic.Web.Pages;

public class VideoListPageModel(VideoList videos) : PageModel
{
  public List<CaseVideo> Videos { get; private set; } = [];

  public async Task OnGetAsync() => Videos = await videos.GetAsync();
}
