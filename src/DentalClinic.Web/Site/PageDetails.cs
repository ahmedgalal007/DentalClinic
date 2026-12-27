using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace DentalClinic.Web.Site;

/// <summary>What a page tells the layout, and through it the search engines.</summary>
public class PageDetails
{
  public string Title { get; set; } = "";
  public string? Description { get; set; }

  /// <summary>What this page adds to the clinic's own structured data.</summary>
  public List<JsonObject> Data { get; } = [];
  public bool IsHidden { get; set; }
  public bool HasOtherLanguage { get; set; } = true;
  public string? Picture { get; set; }

  /// <summary>What a WhatsApp message from this page starts with.</summary>
  public string? WhatsAppText { get; set; }

  public static PageDetails Of(ViewDataDictionary view)
  {
    if (view["Page"] is PageDetails details) return details;

    details = new();
    view["Page"] = details;
    return details;
  }
}
