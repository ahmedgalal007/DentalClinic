using System.Text.Json;
using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DentalClinic.Web.Pages.Admin;

public class TreatmentModel(ClinicDb db, TimeProvider clock) : PageModel
{
  public class TextForm
  {
    public string Name { get; set; } = "";
    public string Heading { get; set; } = "";
    public string Summary { get; set; } = "";
    public string SearchDescription { get; set; } = "";
    public string Steps { get; set; } = "";
    public string GoodFor { get; set; } = "";
    public string TellFirst { get; set; } = "";
    public string? Compare { get; set; }
    public string? Faqs { get; set; }

    public static TextForm From(TreatmentText text) => new()
    {
      Name = text.Name,
      Heading = text.Heading,
      Summary = text.Summary,
      SearchDescription = text.SearchDescription,
      Steps = Lines.Write(text.Steps),
      GoodFor = Lines.Write(text.GoodFor),
      TellFirst = Lines.Write(text.TellFirst),
      Compare = Lines.Write(text.Compare),
      Faqs = Lines.Write(text.Faqs)
    };

    /// <summary>Null when a line doesn't have all its parts.</summary>
    public TreatmentText? Read() =>
      Lines.ReadPairs(Steps) is { } steps && Lines.ReadRows(Compare) is { } compare && Lines.ReadPairs(Faqs) is { } faqs
        ? new()
        {
          Name = Name.Trim(),
          Heading = Heading.Trim(),
          Summary = Summary.Trim(),
          SearchDescription = SearchDescription.Trim(),
          Steps = steps,
          GoodFor = Lines.Read(GoodFor),
          TellFirst = Lines.Read(TellFirst),
          Compare = compare,
          Faqs = faqs
        }
        : null;
  }

  [BindProperty] public TextForm Ar { get; set; } = new();
  [BindProperty] public TextForm En { get; set; } = new();
  public string Name { get; private set; } = "";

  public async Task<IActionResult> OnGetAsync(int id)
  {
    if (await db.Treatments.FindAsync(id) is not { } treatment) return NotFound();

    Name = treatment.Ar.Name;
    Ar = TextForm.From(treatment.Ar);
    En = TextForm.From(treatment.En);
    return Page();
  }

  public Task<IActionResult> OnPostAsync(int id) => SaveAsync(id, isApproved: false);
  public Task<IActionResult> OnPostApproveAsync(int id) => SaveAsync(id, isApproved: true);

  private async Task<IActionResult> SaveAsync(int id, bool isApproved)
  {
    if (await db.Treatments.FindAsync(id) is not { } treatment) return NotFound();

    Name = treatment.Ar.Name;
    if (!ModelState.IsValid) return Page();
    if (Ar.Read() is not { } arabic || En.Read() is not { } english)
    {
      ModelState.AddModelError("", "تحتاج أسطر الخطوات والأسئلة إلى عنوان ثم | ثم نص، وأسطر المقارنة إلى أربعة أجزاء.");
      return Page();
    }

    var isChanged = Json(arabic) != Json(treatment.Ar) || Json(english) != Json(treatment.En);
    treatment.Ar = arabic;
    treatment.En = english;
    if (isApproved) treatment.ReviewedOn = DateOnly.FromDateTime(clock.LocalNow());
    else if (isChanged) treatment.ReviewedOn = null;
    await db.SaveChangesAsync();
    TempData["Saved"] = isApproved ? "حُفظ النص بموافقة الدكتور." : "حُفظ النص.";
    return RedirectToPage(new { id });
  }

  private static string Json(TreatmentText text) => JsonSerializer.Serialize(text);
}
