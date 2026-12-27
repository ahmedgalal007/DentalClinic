using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DentalClinic.Web.Pages;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
  public int Status { get; private set; }

  // The page is run again for the request that failed, which can be a posted form.
  public void OnGet(int? status) => Status = status ?? 500;
  public void OnPost(int? status) => Status = status ?? 500;
}
