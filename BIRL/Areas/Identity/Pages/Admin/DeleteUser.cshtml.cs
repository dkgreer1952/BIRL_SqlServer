using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.Common;

namespace BIRL.Areas.Identity.Pages.Admin;

[Authorize(Roles = Constants.AdministratorsRole)]
public class DeleteUserModel : PageModel
{
    [Required]
    [Display(Name = "UserName")]
    public string UserName { get; set; }

    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Phone]
    [Display(Name = "Phone number")]
    public string Phone { get; set; }

    [BindProperty(SupportsGet = true)]
    public string UserId { get; set; }

    private readonly UserManager<IdentityUser> _userManager;
    private readonly BIRLContext _context;
    public DeleteUserModel(UserManager<IdentityUser> userManager, BIRLContext context)
    {
        _userManager = userManager;
        _context = context;
    }
    public IActionResult OnGet(string UserId)
    {
        var DeleteUser = _userManager.FindByIdAsync(UserId).Result;

        if (DeleteUser != null)
        {
            //You can't delete yourself
            if (DeleteUser.UserName == User.Identity.Name)
            {
                return Forbid();
            }

            UserName = DeleteUser.UserName;
            Email = DeleteUser.Email;
            Phone = DeleteUser.PhoneNumber;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var DeleteUser = _userManager.FindByIdAsync(UserId).Result;

        if (DeleteUser != null)
        {
            var Owner = DeleteUser.NormalizedUserName;

            var result = await _userManager.DeleteAsync(DeleteUser);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return Page();
            }
            else
            {

                try
                {
                    //Now delete the user's BIRL configuration records...
                    _context.Filters.RemoveRange(_context.Filters.Where(o => o.OwnerId.Equals(Owner)));
                    _context.Birlconfigs.RemoveRange(_context.Birlconfigs.Where(o => o.OwnerId.Equals(Owner)));
                    _context.FilterGroups.RemoveRange(_context.FilterGroups.Where(o => o.OwnerId.Equals(Owner)));
                    _context.Sort.RemoveRange(_context.Sort.Where(o => o.OwnerId.Equals(Owner)));

                    //...and the user's data
                    _context.Books.RemoveRange(_context.Books.Where(o => o.OwnerId.Equals(Owner)));
                    _context.Authors.RemoveRange(_context.Authors.Where(o => o.OwnerId.Equals(Owner)));
                    _context.Genres.RemoveRange(_context.Genres.Where(o => o.OwnerId.Equals(Owner)));
                    _context.Lists.RemoveRange(_context.Lists.Where(o => o.OwnerId.Equals(Owner)));

                    _context.SaveChanges();
                }
                catch (DbException)
                {
                    ModelState.AddModelError(string.Empty, "Could not remove user configuration from database.");
                    return Page();
                }

            }
        }

        return LocalRedirect("~/Identity/Admin");
    }

}
