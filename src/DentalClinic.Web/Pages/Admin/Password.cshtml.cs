using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DentalClinic.Web.Pages.Admin;

public class PasswordModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : PageModel
{
  [BindProperty] public string? Current { get; set; }
  [BindProperty] public string? New { get; set; }

  public async Task<IActionResult> OnPostAsync()
  {
    var user = (await users.GetUserAsync(User))!;
    var result = await users.ChangePasswordAsync(user, Current ?? "", New ?? "");
    if (!result.Succeeded)
    {
      ModelState.AddModelError("", result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
        ? "كلمة المرور الحالية غير صحيحة."
        : "كلمة المرور الجديدة قصيرة. اكتب عشرة أحرف على الأقل.");
      return Page();
    }

    await signIn.RefreshSignInAsync(user);
    TempData["Saved"] = "تغيّرت كلمة المرور.";
    return RedirectToPage();
  }
}
