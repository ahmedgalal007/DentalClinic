using DentalClinic.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class ArticlesModel(ClinicDb db) : PageModel
{
  public List<Article> Articles { get; private set; } = [];

  public async Task OnGetAsync() => Articles = await db.Articles.AsNoTracking().OrderByDescending(a => a.UpdatedAt).ToListAsync();
}
