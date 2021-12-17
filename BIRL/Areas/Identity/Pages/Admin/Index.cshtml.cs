using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Areas.Identity.Pages.Admin
{
    [Authorize (Roles = Constants.AdministratorsRole)]
    public class IndexModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public IList<IdentityUser> Users;
        public IndexModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }
        public IActionResult OnGet()
        {
            Users = _userManager.Users.ToList();

            return Page();
        }
    }
}
