namespace BIRL.Areas.Identity.Pages.Admin;

[Authorize(Roles = Constants.AdministratorsRole)]
public class EditUserModel(UserManager<IdentityUser> userManager) : PageModel
{
    private readonly UserManager<IdentityUser> _userManager = userManager;

    [BindProperty(SupportsGet = true)]
    public User user { get; set; }

    [BindProperty(SupportsGet = true)]
    public string UserId { get; set; }

    public IActionResult OnGet(string UserId)
    {
        var EditUser = _userManager.FindByIdAsync(UserId).Result;

        if (User != null)
        {
            user.UserName = EditUser.UserName;
            user.Email = EditUser.Email;
            user.Phone = EditUser.PhoneNumber;
        }

        var UserRoles = _userManager.GetRolesAsync(EditUser).Result;

        user.chkInAdministrators = UserRoles.Contains(Constants.AdministratorsRole);
        user.chkInManagers = UserRoles.Contains(Constants.ManagersRole);
        user.chkIsLocked = _userManager.IsLockedOutAsync(EditUser).Result;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var EditUser = _userManager.FindByIdAsync(UserId).Result;

        if (EditUser != null)
        {
            var UserRoles = _userManager.GetRolesAsync(EditUser).Result;

            var result = await _userManager.SetUserNameAsync(EditUser, user.UserName);

            if (result.Succeeded)
            {
                var emailcode = await _userManager.GenerateChangeEmailTokenAsync(EditUser, user.Email);
                result = await _userManager.ChangeEmailAsync(EditUser, user.Email, emailcode);
            }

            if (result.Succeeded)
            {
                var phonecode = await _userManager.GenerateChangePhoneNumberTokenAsync(EditUser, user.Phone);
                result = await _userManager.ChangePhoneNumberAsync(EditUser, user.Phone, phonecode);
            }


            if (result.Succeeded)
            {

                if (!string.IsNullOrEmpty(user.Password))
                {
                    var ResetCode = await _userManager.GeneratePasswordResetTokenAsync(EditUser);

                    result = await _userManager.ResetPasswordAsync(EditUser, ResetCode, user.Password);
                }
            }

            if (result.Succeeded)
            {
                if (UserRoles.Contains(Constants.AdministratorsRole) && !user.chkInAdministrators)
                {
                    result = await _userManager.RemoveFromRoleAsync(EditUser, Constants.AdministratorsRole);
                }
                else if (!UserRoles.Contains(Constants.AdministratorsRole) && user.chkInAdministrators)
                {
                    result = await _userManager.AddToRoleAsync(EditUser, Constants.AdministratorsRole);
                }

                if (UserRoles.Contains(Constants.ManagersRole) && !user.chkInManagers)
                {
                    result = await _userManager.RemoveFromRoleAsync(EditUser, Constants.ManagersRole);
                }
                else if (!UserRoles.Contains(Constants.ManagersRole) && user.chkInManagers)
                {
                    result = await _userManager.AddToRoleAsync(EditUser, Constants.ManagersRole);
                }
            }

            if (result.Succeeded)
            {
                if (user.chkIsLocked)
                {
                    //User is being deliberately locked out (account disabled).
                    result = await _userManager.SetLockoutEndDateAsync(EditUser, DateTime.Now.AddYears(10));
                }
                else
                {
                    //Unlock the account by setting the end date in the past.
                    result = await _userManager.SetLockoutEndDateAsync(EditUser, DateTime.Now.AddMinutes(-1));
                }
            }

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return Page();
            }
        }
        else
        {
            ModelState.AddModelError(string.Empty, $"No user found: {UserId}");
            return Page();
        }

        return LocalRedirect("~/Identity/Admin");
    }
}
