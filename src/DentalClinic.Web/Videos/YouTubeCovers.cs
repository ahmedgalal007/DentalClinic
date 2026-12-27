namespace DentalClinic.Web.Videos;

/// <summary>Gets a video's own picture. The site keeps a copy, so visitors' browsers don't contact YouTube before they play a video.</summary>
public class YouTubeCovers(HttpClient http, ILogger<YouTubeCovers> logger)
{
  /// <summary>Null when YouTube has none or doesn't answer.</summary>
  public async Task<byte[]?> GetAsync(string videoId)
  {
    // Older and smaller videos don't have the largest size.
    foreach (var size in new[] { "maxresdefault", "sddefault", "hqdefault" })
    {
      try
      {
        using var answer = await http.GetAsync($"https://i.ytimg.com/vi/{videoId}/{size}.jpg");
        if (answer.IsSuccessStatusCode) return await answer.Content.ReadAsByteArrayAsync();
      }
      catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
      {
        logger.LogWarning(ex, "The picture of YouTube video {VideoId} could not be read.", videoId);
        return null;
      }
    }

    return null;
  }
}
