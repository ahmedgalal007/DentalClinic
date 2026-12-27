using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace DentalClinic.Web.Pages.Admin;

[EnableRateLimiting("forms")]
public class SignInModel(SignInManager<IdentityUser> signIn) : PageModel
{
  [BindProperty] public string? Email { get; set; }
  [BindProperty] public string? Password { get; set; }

  public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? LocalRedirect("/admin") : Page();

  public async Task<IActionResult> OnPostAsync(string? returnUrl)
  {
    var result = await signIn.PasswordSignInAsync(Email?.Trim() ?? "", Password ?? "", isPersistent: false, lockoutOnFailure: true);
    if (result.Succeeded) return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/admin");

    ModelState.AddModelError("", result.IsLockedOut
      ? "محاولات كثيرة. انتظر ربع ساعة ثم حاول مرة أخرى."
      : "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
    return Page();
  }

  public async Task<IActionResult> OnPostOutAsync()
  {
    await signIn.SignOutAsync();
    return LocalRedirect("/admin/signin");
  }
}
