namespace DentalClinic.Web.Site;

/// <summary>What stays the same about the clinic. The rest is in <see cref="Data.ClinicSettings"/>.</summary>
public static class Clinic
{
  public const string NameAr = "عيادة الدكتور محمد جلال";
  public const string NameEn = "Dental Clinic Dr. Mohamed Galal";
  public const string DoctorAr = "د. محمد جلال";
  public const string DoctorEn = "Dr. Mohamed Galal";
  public static readonly string[] DoctorTitlesAr = ["استشاري تركيبات الأسنان", "استشاري طب الفم وعلاج اللثة", "أخصائي زراعة الأسنان"];
  public static readonly string[] DoctorTitlesEn =
    ["Consultant in prosthodontics", "Consultant in oral medicine and periodontics", "Specialist in dental implants"];
  public const string DistrictAr = "العصافرة بحري";
  public const string DistrictEn = "Asafra Bahri";

  /// <summary>Where the clinic wants its patients to come from, the most important first. The first one is the clinic's own.</summary>
  public static readonly string[] AreasAr = [DistrictAr, "العصافرة قبلي", "المندرة", "المنتزه", "سيدي بشر", "ميامي"];
  public static readonly string[] AreasEn = [DistrictEn, "Asafra Qibli", "Mandara", "Montaza", "Sidi Bishr", "Miami"];
  public const string CityAr = "الإسكندرية";
  public const string CityEn = "Alexandria";
  public const string RegionAr = "محافظة الإسكندرية";
  public const string RegionEn = "Alexandria Governorate";

  private static readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

  /// <summary>The time on the clinic's wall.</summary>
  public static DateTime LocalNow(this TimeProvider clock) => ToLocal(clock.GetUtcNow().UtcDateTime);

  public static DateTime ToLocal(DateTime utc) =>
    TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), _zone);
}
