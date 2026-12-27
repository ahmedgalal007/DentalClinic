using DentalClinic.Web.Data;
using DentalClinic.Web.Pages.Admin;
using DentalClinic.Web.Photos;
using DentalClinic.Web.Site;
using SkiaSharp;

namespace DentalClinic.Tests;

public class TextTests
{
  [Theory]
  [InlineData("010 1234 5678", "201012345678")]
  [InlineData("٠١٠١٢٣٤٥٦٧٨", "201012345678")]
  [InlineData("+20 (10) 1234-5678", "201012345678")]
  [InlineData("0020 10 12345678", "201012345678")]
  [InlineData("+971 50 123 4567", "971501234567")]
  [InlineData("12345", null)]
  [InlineData("call me", null)]
  [InlineData("", null)]
  public void Phone_numbers_get_their_country_code(string text, string? expected) => Assert.Equal(expected, PhoneNumber.Normalize(text));

  [Theory]
  [InlineData("29.97, 30.94", 29.97, 30.94)]
  [InlineData("https://www.google.com/maps/place/Clinic/@29.9,30.9,17z/data=!3m1!4b1!4m6!3m5!1s0x0:0x0!8m2!3d29.97!4d30.94", 29.97, 30.94)]
  [InlineData("https://www.google.com/maps/@29.97,30.94,17z", 29.97, 30.94)]
  [InlineData("https://www.google.com/maps?q=29.97%2C30.94", 29.97, 30.94)]
  public void Map_addresses_give_the_place(string text, double latitude, double longitude) =>
    Assert.Equal((latitude, longitude), MapLocation.Parse(text));

  [Theory]
  [InlineData("https://maps.app.goo.gl/abc")]
  [InlineData("99.5, 30.94")]
  public void Map_addresses_without_a_place_are_refused(string text) => Assert.Null(MapLocation.Parse(text));

  [Fact]
  public void First_texts_survive_the_admin_and_are_complete_in_both_languages()
  {
    foreach (var treatment in FirstTexts.Treatments)
    {
      foreach (var text in new[] { treatment.Ar, treatment.En })
      {
        var read = TreatmentModel.TextForm.From(text).Read();
        Assert.Equivalent(text, read, strict: true);
        Assert.InRange(text.SearchDescription.Length, 70, 170);
      }

      Assert.Equal(treatment.Ar.Faqs.Count, treatment.En.Faqs.Count);
      Assert.Equal(treatment.Ar.Steps.Count, treatment.En.Steps.Count);
    }
  }

  [Fact]
  public void Photos_are_made_smaller_and_other_files_are_refused()
  {
    using var picture = new SKBitmap(3000, 1500);
    using var file = picture.Encode(SKEncodedImageFormat.Jpeg, 80);

    var photo = PhotoStore.Make(file.ToArray());

    using var large = SKBitmap.Decode(photo!.Large);
    Assert.Equal((1600, 800), (large.Width, large.Height));
    Assert.Null(PhotoStore.Make("<svg/>"u8.ToArray()));
  }
}
