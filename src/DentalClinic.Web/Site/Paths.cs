namespace DentalClinic.Web.Site;

/// <summary>The addresses of the public pages, without their language.</summary>
public static class Paths
{
  public const string Home = "/";
  public const string Doctor = "/dr-mohamed-galal";
  public const string Cases = "/cases";
  public const string Videos = "/videos";
  public const string Articles = "/articles";
  public const string Contact = "/contact";
  public const string Booking = "/booking";
  public const string Privacy = "/privacy";
  public const string SharePicture = "/img/share.png";

  public static string Video(int id) => $"{Videos}/{id}";
  public static string Photo(Guid id) => $"/photos/{id:N}/large.webp";
  public static string SmallPhoto(Guid id) => $"/photos/{id:N}/small.webp";
}
