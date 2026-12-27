using DentalClinic.Web.Data;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace DentalClinic.Web.Photos;

/// <summary>
/// Draws an uploaded photo again as WebP in two sizes. Nothing else of the file is kept, such as the place where it was taken.
/// </summary>
public class PhotoStore(ClinicDb db)
{
  public const int MaxBytes = 15_000_000;
  private const int LargeSide = 1600;
  private const int SmallSide = 720;
  private const int Quality = 82;

  // A small file can hold a picture that needs gigabytes of memory.
  private const long MaxPixels = 50_000_000;

  /// <summary>Adds the photo to the database context without saving it. Null when the file isn't a JPEG, PNG or WebP photo.</summary>
  public async Task<Guid?> AddAsync(IFormFile file)
  {
    if (file.Length is 0 or > MaxBytes) return null;

    using var buffer = new MemoryStream();
    await file.CopyToAsync(buffer);
    return Add(buffer.ToArray());
  }

  /// <inheritdoc cref="AddAsync"/>
  public Guid? Add(byte[] file)
  {
    if (Make(file) is not { } photo) return null;

    db.Photos.Add(photo);
    return photo.Id;
  }

  public async Task RemoveAsync(Guid? id)
  {
    if (id is not null && await db.Photos.FindAsync(id) is { } photo) db.Photos.Remove(photo);
  }

  public static Photo? Make(byte[] file)
  {
    using var data = SKData.CreateCopy(file);
    using var codec = SKCodec.Create(data);
    if (codec?.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png or SKEncodedImageFormat.Webp))
    {
      return null;
    }

    using var picture = Read(codec);
    return picture is null ? null : new Photo
    {
      Id = Guid.NewGuid(),
      Large = Encode(picture, LargeSide),
      Small = Encode(picture, SmallSide)
    };
  }

  private static SKBitmap? Read(SKCodec codec)
  {
    // JPEG and WebP can be read at a smaller size, which saves memory. Twice the needed size keeps it sharp.
    var full = codec.Info.Size;
    var scale = 2f * LargeSide / Math.Max(full.Width, full.Height);
    var size = scale < 1 ? codec.GetScaledDimensions(scale) : full;
    if ((long)size.Width * size.Height > MaxPixels) return null;

    var info = new SKImageInfo(size.Width, size.Height, SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());
    using var stored = new SKBitmap(info);
    if (codec.GetPixels(info, stored.GetPixels()) != SKCodecResult.Success) return null;

    return TurnUpright(stored, codec.EncodedOrigin);
  }

  /// <summary>Phones store photos sideways, with a note about which side is up.</summary>
  private static SKBitmap TurnUpright(SKBitmap stored, SKEncodedOrigin origin)
  {
    float w = stored.Width, h = stored.Height;
    var matrix = origin switch
    {
      SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),
      SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),
      SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),
      SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
      SKEncodedOrigin.RightTop => new SKMatrix(0, -1, h, 1, 0, 0, 0, 0, 1),
      SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, h, -1, 0, w, 0, 0, 1),
      SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, w, 0, 0, 1),
      _ => SKMatrix.Identity
    };
    var isSideways = origin >= SKEncodedOrigin.LeftTop;

    var upright = new SKBitmap(stored.Info.WithSize(
      isSideways ? stored.Height : stored.Width, isSideways ? stored.Width : stored.Height));
    using var canvas = new SKCanvas(upright);
    canvas.Clear(SKColors.Transparent);
    canvas.SetMatrix(matrix);
    canvas.DrawBitmap(stored, 0, 0, SKSamplingOptions.Default);
    return upright;
  }

  /// <summary>Fits the picture into a square of that size. It never makes it larger.</summary>
  private static byte[] Encode(SKBitmap picture, int side)
  {
    var scale = Math.Min(1f, (float)side / Math.Max(picture.Width, picture.Height));
    var info = picture.Info.WithSize(
      Math.Max(1, (int)MathF.Round(picture.Width * scale)), Math.Max(1, (int)MathF.Round(picture.Height * scale)));
    using var resized = picture.Resize(info, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear))
      ?? throw new InvalidOperationException("The photo could not be resized.");
    using var encoded = resized.Encode(SKEncodedImageFormat.Webp, Quality)
      ?? throw new InvalidOperationException("The photo could not be saved as WebP.");
    return encoded.ToArray();
  }
}

public static class PhotoAddresses
{
  public static void MapPhotos(this IEndpointRouteBuilder app) =>
    app.MapGet("/photos/{id:guid}/{size:regex(^(large|small)$)}.webp", async (Guid id, string size, ClinicDb db, HttpContext http) =>
    {
      var bytes = await db.Photos.Where(p => p.Id == id).Select(p => size == "large" ? p.Large : p.Small).SingleOrDefaultAsync();
      if (bytes is null) return Results.NotFound();

      // A new photo gets a new address, so browsers can keep this one. A visitor who isn't staff could only
      // see an unpublished case by guessing its address.
      http.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
      return Results.Bytes(bytes, "image/webp");
    });
}
