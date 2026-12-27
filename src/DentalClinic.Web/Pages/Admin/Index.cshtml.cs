using DentalClinic.Web.Data;
using DentalClinic.Web.Site;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Web.Pages.Admin;

public class IndexModel(ClinicDb db, SiteContext site) : PageModel
{
  public int NewBookings { get; private set; }
  public bool IsPublic => site.IsPublic;
  public List<(string What, string Why, string Where)> Missing { get; } = [];

  public async Task OnGetAsync()
  {
    NewBookings = await db.Bookings.CountAsync(b => b.Status == BookingStatus.New);

    var settings = await site.GetSettingsAsync();
    const string clinic = "/admin/clinic";
    void Check(bool isMissing, string what, string why, string where)
    {
      if (isMissing) Missing.Add((what, why, where));
    }

    Check(settings.WhatsApp is null, "رقم واتساب", "لا يظهر زر واتساب حتى تضيفه.", clinic);
    Check(settings.Phone is null, "رقم الهاتف", "أزرار الاتصال تفتح صفحة العنوان حتى تضيفه.", clinic);
    Check(settings.AddressAr is null || settings.AddressEn is null, "العنوان بالعربية والإنجليزية", "يحتاج جوجل إلى العنوان الكامل ليظهر العيادة لمن يبحث قريبًا منها.", clinic);
    Check(settings.Latitude is null, "الموقع على الخريطة", "لا تظهر خريطة جوجل ولا الاتجاهات بدونه.", clinic);
    Check(settings.WorkingDays.Count == 0, "المواعيد", "لا يمكن حجز موعد محدد بدونها.", clinic);
    Check(settings.DoctorPhotoId is null, "صورة الدكتور", "تظهر في الصفحة الرئيسية وصفحة الدكتور.", clinic);
    Check(settings.EntrancePhotoId is null, "صورة مدخل العيادة", "تساعد المريض على الوصول.", clinic);
    Check(settings.DegreesAr is null || settings.DegreesEn is null, "مؤهلات الدكتور", "يثق المرضى وجوجل أكثر بصفحة تذكر المؤهلات.", clinic);
    Check(settings.SyndicateNumber is null, "رقم القيد بالنقابة", "يؤكد للمريض أن الطبيب مرخص.", clinic);

    var waiting = (await site.GetTreatmentsAsync()).Count(t => t.ReviewedOn is null);
    Check(waiting > 0, $"مراجعة الدكتور لصفحات العلاج ({waiting})", "لا تظهر الصفحة في نتائج البحث قبل موافقة الدكتور على نصها.", "/admin/treatments");
    Check(!await db.Videos.AnyAsync(v => v.IsPublished), "فيديوهات الحالات", "يظهر الفيديو الرئيسي كبيرًا في أعلى الصفحة الرئيسية، وتحته باقي الفيديوهات.", "/admin/videos");
    Check(!await db.Cases.AnyAsync(c => c.IsPublished), "حالات قبل وبعد", "لا يظهر هذا الجزء في الصفحة الرئيسية قبل نشر أول حالة.", "/admin/cases");
  }
}
