using System.Text.RegularExpressions;
using DentalClinic.Web.Data;
using DentalClinic.Web.Photos;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public partial class ArticleModel(ClinicDb db, PhotoStore photos, HtmlCleaner cleaner, TimeProvider clock) : PageModel
{
  public class ArticleForm
  {
    public string? Slug { get; set; }
    public string? TitleAr { get; set; }
    public string? SummaryAr { get; set; }
    public string? BodyAr { get; set; }
    public string? TitleEn { get; set; }
    public string? SummaryEn { get; set; }
    public string? BodyEn { get; set; }
    public IFormFile? Photo { get; set; }
  }

  [BindProperty] public ArticleForm Form { get; set; } = new();

  /// <summary>Null for a new article.</summary>
  public Article? Current { get; private set; }

  public async Task<IActionResult> OnGetAsync(int? id)
  {
    if (!await LoadAsync(id)) return NotFound();

    if (Current is not null)
    {
      Form = new()
      {
        Slug = Current.Slug,
        TitleAr = Current.TitleAr,
        SummaryAr = Current.SummaryAr,
        BodyAr = Current.BodyAr,
        TitleEn = Current.TitleEn,
        SummaryEn = Current.SummaryEn,
        BodyEn = Current.BodyEn
      };
    }

    return Page();
  }

  public Task<IActionResult> OnPostAsync(int? id) => SaveAsync(id, isPublished: null);
  public Task<IActionResult> OnPostPublishAsync(int? id) => SaveAsync(id, isPublished: true);
  public Task<IActionResult> OnPostHideAsync(int? id) => SaveAsync(id, isPublished: false);

  public async Task<IActionResult> OnPostDeleteAsync(int? id)
  {
    if (await LoadAsync(id) && Current is not null)
    {
      db.Articles.Remove(Current);
      await photos.RemoveAsync(Current.PhotoId);
      await db.SaveChangesAsync();
      TempData["Saved"] = "حُذف المقال.";
    }

    return LocalRedirect("/admin/articles");
  }

  /// <param name="isPublished">Null leaves it as it is.</param>
  private async Task<IActionResult> SaveAsync(int? id, bool? isPublished)
  {
    if (!await LoadAsync(id)) return NotFound();

    // Links to a published article must keep working.
    var slug = Current?.PublishedAt is null ? Form.Slug?.Trim().ToLowerInvariant() ?? "" : Current.Slug;
    var (body, bodyEn) = (cleaner.Clean(Form.BodyAr), cleaner.Clean(Form.BodyEn));
    if (string.IsNullOrWhiteSpace(Form.TitleAr)) Problem("اكتب العنوان.");
    if (!Slug().IsMatch(slug)) Problem("اكتب الرابط بحروف إنجليزية صغيرة وأرقام، وبينها شرطة.");
    else if (await db.Articles.AnyAsync(a => a.Slug == slug && a.Id != id)) Problem("يوجد مقال آخر بهذا الرابط.");
    if ((isPublished ?? Current?.PublishedAt is not null) && (body == "" || string.IsNullOrWhiteSpace(Form.SummaryAr)))
    {
      Problem("اكتب الملخص والنص قبل النشر.");
    }

    if (new[] { Form.TitleEn, Form.SummaryEn, bodyEn }.Count(string.IsNullOrWhiteSpace) is 1 or 2)
    {
      Problem("أكمل النسخة الإنجليزية: العنوان والملخص والنص، أو اتركها كلها فارغة.");
    }

    var photo = Form.Photo is null ? null : await photos.AddAsync(Form.Photo);
    if (Form.Photo is not null && photo is null) Problem("لا يمكن قراءة الصورة. ارفع صورة JPG أو PNG أو WebP أصغر من 15 ميجابايت.");
    if (!ModelState.IsValid) return Page();

    var article = Current ?? db.Articles.Add(new()).Entity;
    article.Slug = slug;
    article.TitleAr = Form.TitleAr!.Trim();
    article.SummaryAr = Form.SummaryAr?.Trim() ?? "";
    article.BodyAr = body;
    article.TitleEn = Form.TitleEn?.Trim();
    article.SummaryEn = Form.SummaryEn?.Trim();
    article.BodyEn = bodyEn == "" ? null : bodyEn;
    article.UpdatedAt = clock.GetUtcNow().UtcDateTime;
    if (isPublished is { } published) article.PublishedAt = published ? article.PublishedAt ?? article.UpdatedAt : null;
    if (photo is not null)
    {
      await photos.RemoveAsync(article.PhotoId);
      article.PhotoId = photo;
    }

    await db.SaveChangesAsync();
    TempData["Saved"] = article.PublishedAt is null ? "حُفظ المقال كمسودة." : "حُفظ المقال وهو منشور.";
    return RedirectToPage(new { id = article.Id });
  }

  private async Task<bool> LoadAsync(int? id)
  {
    if (id is not null) Current = await db.Articles.FindAsync(id);
    return id is null || Current is not null;
  }

  private void Problem(string text) => ModelState.AddModelError("", text);

  [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
  private static partial Regex Slug();
}
