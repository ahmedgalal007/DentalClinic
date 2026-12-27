namespace DentalClinic.Web.Site;

public static class PhoneNumber
{
  /// <summary>
  /// The number with its country code and digits only, as wa.me and tel: need it. A number that starts with one 0 is Egyptian.
  /// Null when it can't be a phone number.
  /// </summary>
  public static string? Normalize(string? text)
  {
    if (string.IsNullOrWhiteSpace(text)) return null;

    var isInternational = text.TrimStart().StartsWith('+');
    var digits = "";
    foreach (var c in text)
    {
      // Arabic keyboards type ٠١٢, which are digits too.
      if (char.IsDigit(c)) digits += (int)char.GetNumericValue(c);
      else if (!" +-().\u200e\u200f\u202a\u202c".Contains(c)) return null;
    }

    if (!isInternational)
    {
      if (digits.StartsWith("00")) digits = digits[2..];
      else if (digits.StartsWith('0')) digits = "20" + digits[1..];
      else if (!digits.StartsWith("20")) return null;
    }

    return digits.Length is >= 9 and <= 15 ? digits : null;
  }
}
