using DentalClinic.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages;

public class CaseListModel(ClinicDb db) : PageModel
{
  public List<Case> Cases { get; private set; } = [];

  public async Task OnGetAsync() => Cases = await db.Cases.AsNoTracking()
    .Where(c => c.IsPublished).OrderByDescending(c => c.CreatedAt).ToListAsync();
}
