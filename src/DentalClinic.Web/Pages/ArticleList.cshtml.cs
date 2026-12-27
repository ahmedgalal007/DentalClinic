using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages;

public class ArticleListModel(ClinicDb db, SiteContext site) : PageModel
{
  public List<Article> Articles { get; private set; } = [];
  public bool HasEnglish { get; private set; }

  public async Task OnGetAsync()
  {
    Articles = await db.Articles.AsNoTracking()
      .Where(a => a.PublishedAt != null).OrderByDescending(a => a.PublishedAt).ToListAsync();
    HasEnglish = Articles.Any(a => a.HasEnglish);
    if (site.IsEnglish) Articles.RemoveAll(a => !a.HasEnglish);
  }
}
