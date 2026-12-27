using System.Text.RegularExpressions;

namespace DentalClinic.Web.Videos;

public static partial class YouTubeAddress
{
  /// <summary>The video's id, from its page, a Shorts page, a shared link or the id itself. Null when there is none.</summary>
  public static string? ReadId(string? text)
  {
    var match = Id().Match(text?.Trim() ?? "");
    return match.Success ? match.Groups[1].Value : null;
  }

  /// <summary>Shorts are always upright.</summary>
  public static bool IsShort(string? text) => text?.Contains("youtube.com/shorts/", StringComparison.OrdinalIgnoreCase) == true;

  /// <summary>The player that sets no cookies before the video starts.</summary>
  public static string Player(string id) => $"https://www.youtube-nocookie.com/embed/{id}?rel=0&playsinline=1";

  [GeneratedRegex(@"^(?:https?://(?:(?:www\.|m\.)?youtube\.com/(?:watch\?(?:[^#]*&)?v=|shorts/|embed/|live/)|youtu\.be/))?([\w-]{11})(?:[?&#/].*)?$",
    RegexOptions.IgnoreCase | RegexOptions.ECMAScript)]
  private static partial Regex Id();
}
