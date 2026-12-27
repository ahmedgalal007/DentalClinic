using DentalClinic.Web.Data;
using DentalClinic.Web.Photos;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class CasesModel(ClinicDb db, PhotoStore photos, SiteContext site, TimeProvider clock) : PageModel
{
  public class CaseForm
  {
    public string? TreatmentSlug { get; set; }
    public IFormFile? Before { get; set; }
    public IFormFile? After { get; set; }
    public string? NoteAr { get; set; }
    public string? NoteEn { get; set; }
    public bool HasConsent { get; set; }
  }

  [BindProperty] public CaseForm Form { get; set; } = new();
  public List<Case> Cases { get; private set; } = [];

  public async Task OnGetAsync() => Cases = await db.Cases.AsNoTracking().OrderByDescending(c => c.CreatedAt).ToListAsync();

  public async Task<IActionResult> OnPostAsync()
  {
    var treatment = (await site.GetTreatmentsAsync()).Find(t => t.Slug == Form.TreatmentSlug);
    if (treatment is null) ModelState.AddModelError("", "اختر العلاج.");
    var before = Form.Before is null ? null : await photos.AddAsync(Form.Before);
    var after = Form.After is null ? null : await photos.AddAsync(Form.After);
    if (before is null || after is null)
    {
      ModelState.AddModelError("", "ارفع صورتين بصيغة JPG أو PNG أو WebP، كل منهما أصغر من 15 ميجابايت.");
    }

    if (!ModelState.IsValid)
    {
      await OnGetAsync();
      return Page();
    }

    db.Cases.Add(new()
    {
      TreatmentSlug = treatment!.Slug,
      BeforePhotoId = before!.Value,
      AfterPhotoId = after!.Value,
      NoteAr = Form.NoteAr?.Trim(),
      NoteEn = Form.NoteEn?.Trim(),
      IsPublished = Form.HasConsent,
      CreatedAt = clock.GetUtcNow().UtcDateTime
    });
    await db.SaveChangesAsync();
    TempData["Saved"] = Form.HasConsent ? "نُشرت الحالة." : "حُفظت الحالة ولم تُنشر.";
    return RedirectToPage();
  }

  public async Task<IActionResult> OnPostPublishAsync(int id, bool hasConsent)
  {
    if (hasConsent) await SetPublishedAsync(id, true);
    return RedirectToPage();
  }

  public async Task<IActionResult> OnPostHideAsync(int id)
  {
    await SetPublishedAsync(id, false);
    return RedirectToPage();
  }

  public async Task<IActionResult> OnPostDeleteAsync(int id)
  {
    if (await db.Cases.FindAsync(id) is { } item)
    {
      db.Cases.Remove(item);
      await photos.RemoveAsync(item.BeforePhotoId);
      await photos.RemoveAsync(item.AfterPhotoId);
      await db.SaveChangesAsync();
      TempData["Saved"] = "حُذفت الحالة وصورتاها.";
    }

    return RedirectToPage();
  }

  private Task SetPublishedAsync(int id, bool isPublished) =>
    db.Cases.Where(c => c.Id == id).ExecuteUpdateAsync(c => c.SetProperty(x => x.IsPublished, isPublished));
}
