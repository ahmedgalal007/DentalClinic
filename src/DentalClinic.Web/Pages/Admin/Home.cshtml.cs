using DentalClinic.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class HomeModel(ClinicDb db) : PageModel
{
  [BindProperty] public string? NeedsAr { get; set; }
  [BindProperty] public string? NeedsEn { get; set; }
  [BindProperty] public string? FaqsAr { get; set; }
  [BindProperty] public string? FaqsEn { get; set; }

  public async Task OnGetAsync()
  {
    var settings = await db.Settings.AsNoTracking().SingleAsync();
    NeedsAr = Lines.Write(settings.HomeAr.Needs);
    NeedsEn = Lines.Write(settings.HomeEn.Needs);
    FaqsAr = Lines.Write(settings.HomeAr.Faqs);
    FaqsEn = Lines.Write(settings.HomeEn.Faqs);
  }

  public async Task<IActionResult> OnPostAsync()
  {
    if (Lines.ReadPairs(NeedsAr) is not { } needsAr || Lines.ReadPairs(NeedsEn) is not { } needsEn
      || Lines.ReadPairs(FaqsAr) is not { } faqsAr || Lines.ReadPairs(FaqsEn) is not { } faqsEn)
    {
      ModelState.AddModelError("", "يحتاج كل سطر إلى عنوان ثم | ثم نص.");
      return Page();
    }

    var settings = await db.Settings.SingleAsync();
    settings.HomeAr = new() { Needs = needsAr, Faqs = faqsAr };
    settings.HomeEn = new() { Needs = needsEn, Faqs = faqsEn };
    await db.SaveChangesAsync();
    TempData["Saved"] = "حُفظت النصوص.";
    return RedirectToPage();
  }
}
