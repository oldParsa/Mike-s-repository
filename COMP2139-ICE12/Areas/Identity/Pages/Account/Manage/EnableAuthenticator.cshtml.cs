using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
namespace COMP2139_ICE12.Areas.Identity.Pages.Account.Manage;
[Authorize]
public class EnableAuthenticatorModel(UserManager<IdentityUser> users) : PageModel
{
    public string? SharedKey { get; set; }
    [BindProperty, Required] public string Code { get; set; } = "";
    private async Task LoadKey(IdentityUser user)
    {
        SharedKey = await users.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(SharedKey)) { await users.ResetAuthenticatorKeyAsync(user); SharedKey = await users.GetAuthenticatorKeyAsync(user); }
    }
    public async Task<IActionResult> OnGetAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user == null) return NotFound();
        await LoadKey(user); return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user == null) return NotFound();
        await LoadKey(user);
        if (!ModelState.IsValid) return Page();
        if (!await users.VerifyTwoFactorTokenAsync(user, users.Options.Tokens.AuthenticatorTokenProvider, Code.Replace(" ", "").Replace("-", "")))
        { ModelState.AddModelError(nameof(Code), "Invalid verification code."); return Page(); }
        var result = await users.SetTwoFactorEnabledAsync(user, true);
        if (!result.Succeeded) { foreach (var e in result.Errors) ModelState.AddModelError("", e.Description); return Page(); }
        if (await users.CountRecoveryCodesAsync(user) == 0) return RedirectToPage("./GenerateRecoveryCodes");
        return RedirectToPage("./TwoFactorAuthentication");
    }
}
