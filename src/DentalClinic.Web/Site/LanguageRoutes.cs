using System.Globalization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace DentalClinic.Web.Site;

public static class LanguageRoutes
{
  // Dates and texts are Egyptian, but numbers in forms and addresses keep the point as their decimal sign.
  private static readonly CultureInfo _arabic = WithPlainNumbers("ar-EG");
  private static readonly CultureInfo _english = WithPlainNumbers("en-GB");

  /// <summary>Gives every public page a second address under /en, and each page only one address per language.</summary>
  public static void AddEnglishAddresses(this PageConventionCollection conventions) =>
    conventions.AddFolderRouteModelConvention("/", page =>
    {
      if (page.ViewEnginePath.StartsWith("/Admin/") || page.ViewEnginePath == "/Error") return;

      // "/Index" next to "/".
      foreach (var extra in page.Selectors.Where(s => s.AttributeRouteModel?.SuppressLinkGeneration == true).ToList())
      {
        page.Selectors.Remove(extra);
      }

      foreach (var selector in page.Selectors.ToList())
      {
        page.Selectors.Add(new SelectorModel
        {
          AttributeRouteModel = new AttributeRouteModel
          {
            Template = AttributeRouteModel.CombineTemplates("en", selector.AttributeRouteModel!.Template),
            SuppressLinkGeneration = true
          }
        });
      }
    });

  public static void UseLanguageOfAddress(this IApplicationBuilder app) => app.Use((context, next) =>
  {
    var culture = SiteContext.Split(context.Request.Path).IsEnglish ? _english : _arabic;
    CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
    return next();
  });

  private static CultureInfo WithPlainNumbers(string name)
  {
    var culture = (CultureInfo)CultureInfo.GetCultureInfo(name).Clone();
    culture.NumberFormat = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
    return culture;
  }
}
