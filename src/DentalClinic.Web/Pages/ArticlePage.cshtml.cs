using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages;

public class ArticlePageModel(ClinicDb db, SiteContext site) : PageModel
{
  public Article Article { get; private set; } = null!;

  public async Task<IActionResult> OnGetAsync(string slug)
  {
    slug = slug.ToLowerInvariant();
    var article = await db.Articles.AsNoTracking().SingleOrDefaultAsync(a => a.Slug == slug);
    if (article is null || (site.IsEnglish && !article.HasEnglish)) return NotFound();
    if (article.PublishedAt is null && User.Identity?.IsAuthenticated != true) return NotFound();

    Article = article;
    return Page();
  }
}
