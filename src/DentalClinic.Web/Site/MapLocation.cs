using System.Globalization;
using System.Text.RegularExpressions;

namespace DentalClinic.Web.Site;

public static partial class MapLocation
{
  /// <summary>Reads "29.97, 30.94" or a full Google Maps address. A short maps.app.goo.gl link doesn't hold the place.</summary>
  public static (double Latitude, double Longitude)? Parse(string? text)
  {
    if (string.IsNullOrWhiteSpace(text)) return null;

    text = Uri.UnescapeDataString(text.Trim());
    // The pin comes first: the part after @ is only the middle of the screen.
    foreach (var pattern in new[] { Pin(), Query(), Center(), Pair() })
    {
      var match = pattern.Match(text);
      if (!match.Success) continue;

      var latitude = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
      var longitude = double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
      if (Math.Abs(latitude) <= 90 && Math.Abs(longitude) <= 180) return (latitude, longitude);
    }

    return null;
  }

  public static string Format(double latitude, double longitude) =>
    string.Create(CultureInfo.InvariantCulture, $"{latitude:0.######},{longitude:0.######}");

  [GeneratedRegex(@"!3d(-?\d+\.\d+)!4d(-?\d+\.\d+)")]
  private static partial Regex Pin();

  [GeneratedRegex(@"[?&](?:q|query|destination|ll)=(-?\d+\.\d+),\+?\s*(-?\d+\.\d+)")]
  private static partial Regex Query();

  [GeneratedRegex(@"@(-?\d+\.\d+),(-?\d+\.\d+)")]
  private static partial Regex Center();

  [GeneratedRegex(@"^\(?(-?\d+\.\d+)\s*[,،]\s*(-?\d+\.\d+)\)?$")]
  private static partial Regex Pair();
}
