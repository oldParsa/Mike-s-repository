using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
namespace COMP2139_ICE12.Areas.Identity.Pages.Account.Manage;
[Authorize]
public class IndexModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : PageModel
{
    public string? Username { get; set; }
    public string? StatusMessage { get; set; }
    [BindProperty, Phone] public string? PhoneNumber { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user == null) return NotFound();
        Username = user.UserName; PhoneNumber = user.PhoneNumber;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user == null) return NotFound();
        Username = user.UserName;
        if (!ModelState.IsValid) return Page();
        var result = await users.SetPhoneNumberAsync(user, PhoneNumber);
        if (!result.Succeeded) { foreach (var e in result.Errors) ModelState.AddModelError("", e.Description); return Page(); }
        await signIn.RefreshSignInAsync(user);
        StatusMessage = "Profile updated.";
        return Page();
    }
}
