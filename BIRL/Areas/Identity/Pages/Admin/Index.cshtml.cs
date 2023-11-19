using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Areas.Identity.Pages.Admin;

[Authorize(Roles = Constants.AdministratorsRole)]
public class IndexModel(UserManager<IdentityUser> userManager) : PageModel
{
    private readonly UserManager<IdentityUser> _userManager = userManager;

    public IList<IdentityUser> Users;

    public IActionResult OnGet()
    {
        Users = _userManager.Users.ToList();

        return Page();
    }
}
