namespace DentalClinic.Web.Site;

/// <summary>What stays the same about the clinic. The rest is in <see cref="Data.ClinicSettings"/>.</summary>
public static class Clinic
{
  public const string NameAr = "عيادة الدكتور محمد جلال";
  public const string NameEn = "Dental Clinic Dr. Mohamed Galal";
  public const string DoctorAr = "د. محمد جلال";
  public const string DoctorEn = "Dr. Mohamed Galal";
  public const string DoctorTitleAr = "استشاري زراعة وعلاج الأسنان";
  public const string DoctorTitleEn = "Consultant in dental implants and treatment";
  public const string DistrictAr = "الحي السابع";
  public const string DistrictEn = "7th District";
  public const string CityAr = "مدينة 6 أكتوبر";
  public const string CityEn = "6th of October City";
  public const string RegionAr = "الجيزة";
  public const string RegionEn = "Giza";

  private static readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

  /// <summary>The time on the clinic's wall.</summary>
  public static DateTime LocalNow(this TimeProvider clock) => ToLocal(clock.GetUtcNow().UtcDateTime);

  public static DateTime ToLocal(DateTime utc) =>
    TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), _zone);
}
