using DentalClinic.Web.Data;
using DentalClinic.Web.Photos;
using DentalClinic.Web.Site;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DentalClinic.Web.Pages.Admin;

public class VideoModel(ClinicDb db, PhotoStore photos, YouTubeCovers covers, SiteContext site, TimeProvider clock) : PageModel
{
  public class VideoForm
  {
    public string? Address { get; set; }
    public bool IsUpright { get; set; }
    public string? TreatmentSlug { get; set; }
    public string? TitleAr { get; set; }
    public string? SummaryAr { get; set; }
    public string? TitleEn { get; set; }
    public string? SummaryEn { get; set; }
    public IFormFile? Cover { get; set; }
    public bool HasConsent { get; set; }
  }

  [BindProperty] public VideoForm Form { get; set; } = new();

  /// <summary>Null for a new video.</summary>
  public CaseVideo? Current { get; private set; }

  public async Task<IActionResult> OnGetAsync(int? id)
  {
    if (!await LoadAsync(id)) return NotFound();

    if (Current is not null)
    {
      Form = new()
      {
        Address = $"https://youtu.be/{Current.YouTubeId}",
        IsUpright = Current.IsUpright,
        TreatmentSlug = Current.TreatmentSlug,
        TitleAr = Current.TitleAr,
        SummaryAr = Current.SummaryAr,
        TitleEn = Current.TitleEn,
        SummaryEn = Current.SummaryEn,
        HasConsent = Current.IsPublished
      };
    }

    return Page();
  }

  public async Task<IActionResult> OnPostAsync(int? id)
  {
    if (!await LoadAsync(id)) return NotFound();

    var videoId = YouTubeAddress.ReadId(Form.Address);
    if (videoId is null) Problem("لا يحتوي الرابط على فيديو من يوتيوب.");
    if ((await site.GetTreatmentsAsync()).TrueForAll(t => t.Slug != Form.TreatmentSlug)) Problem("اختر العلاج.");
    if (string.IsNullOrWhiteSpace(Form.TitleAr) || string.IsNullOrWhiteSpace(Form.SummaryAr)) Problem("اكتب العنوان والوصف.");
    if (string.IsNullOrWhiteSpace(Form.TitleEn) != string.IsNullOrWhiteSpace(Form.SummaryEn))
    {
      Problem("اكتب العنوان والوصف بالإنجليزية معًا، أو اتركهما فارغين.");
    }

    if (!ModelState.IsValid) return Page();

    Guid? cover = null;
    if (Form.Cover is not null)
    {
      cover = await photos.AddAsync(Form.Cover);
      if (cover is null) Problem("لا يمكن قراءة صورة الغلاف. ارفع صورة JPG أو PNG أو WebP أصغر من 15 ميجابايت.");
    }
    else if (Current?.YouTubeId != videoId)
    {
      if (await covers.GetAsync(videoId!) is { } picture) cover = photos.Add(picture);
      if (cover is null) Problem("لم نتمكن من أخذ صورة الفيديو من يوتيوب. تأكد من الرابط ومن أن الفيديو ليس خاصًا، أو ارفع صورة غلاف.");
    }

    if (!ModelState.IsValid) return Page();

    var video = Current ?? db.Videos.Add(new() { CreatedAt = clock.GetUtcNow().UtcDateTime }).Entity;
    video.YouTubeId = videoId!;
    video.IsUpright = Form.IsUpright || YouTubeAddress.IsShort(Form.Address);
    video.TreatmentSlug = Form.TreatmentSlug!;
    video.TitleAr = Form.TitleAr!.Trim();
    video.SummaryAr = Form.SummaryAr!.Trim();
    video.TitleEn = Form.TitleEn?.Trim();
    video.SummaryEn = Form.SummaryEn?.Trim();
    video.IsPublished = Form.HasConsent;
    if (cover is not null)
    {
      if (Current is not null) await photos.RemoveAsync(video.CoverPhotoId);
      video.CoverPhotoId = cover.Value;
    }

    await db.SaveChangesAsync();
    TempData["Saved"] = video.IsPublished ? "نُشر الفيديو." : "حُفظ الفيديو ولا يظهر في الموقع.";
    return LocalRedirect("/admin/videos");
  }

  public async Task<IActionResult> OnPostDeleteAsync(int? id)
  {
    if (await LoadAsync(id) && Current is not null)
    {
      db.Videos.Remove(Current);
      await photos.RemoveAsync(Current.CoverPhotoId);
      await db.SaveChangesAsync();
      TempData["Saved"] = "حُذف الفيديو من الموقع. ما زال موجودًا على يوتيوب.";
    }

    return LocalRedirect("/admin/videos");
  }

  private async Task<bool> LoadAsync(int? id)
  {
    if (id is not null) Current = await db.Videos.FindAsync(id);
    return id is null || Current is not null;
  }

  private void Problem(string text) => ModelState.AddModelError("", text);
}
