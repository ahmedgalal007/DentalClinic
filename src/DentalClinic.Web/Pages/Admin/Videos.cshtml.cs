using DentalClinic.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class VideosModel(ClinicDb db) : PageModel
{
  public List<CaseVideo> Videos { get; private set; } = [];

  public async Task OnGetAsync() => Videos = await db.Videos.AsNoTracking().OrderByDescending(v => v.CreatedAt).ToListAsync();

  public async Task<IActionResult> OnPostMainAsync(int id)
  {
    if (await db.Videos.AnyAsync(v => v.Id == id))
    {
      await db.Videos.ExecuteUpdateAsync(v => v.SetProperty(x => x.IsMain, x => x.Id == id));
      TempData["Saved"] = "تغيّر الفيديو الرئيسي.";
    }

    return RedirectToPage();
  }
}
