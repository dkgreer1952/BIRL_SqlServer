using System.ComponentModel.DataAnnotations;

namespace BIRL.Areas.Identity.Pages.Admin;

public class User
{

    [BindProperty(SupportsGet = true)]
    [Required]
    [Display(Name = "UserName")]
    public string UserName { get; set; }

    [BindProperty(SupportsGet = true)]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; }

    /*
    \s*?                             #Eat leading whitespace
    \(*? ([0 - 9]{3})\)*?            #Area code, parentheses optional
    ([-. ])*?([0 - 9]{3})([-. ])*?   #Prefix, -, ., or space optional
    ([0 - 9]{4})                     #suffix
    |(\d*)                           #or all numeric
    \s *?                            #Eat trailing whitespace
    (? !.)                           #Fail if too long";
    */

    [Phone]
    [RegularExpression(@"^\s*?\(*?([0-9]{3})\)*?([-. ])*?([0-9]{3})([-. ])*?([0-9]{4})|(\d*)\s*?(?!.)", ErrorMessage = "Phone should be XXX-XXX-XXXX or XXX.XXX.XXXX or (XXX) XXX-XXXX, or all numeric")]
    [Display(Name = "Phone number")]
    public string Phone { get; set; }

    [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Required]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }

    public bool chkInAdministrators { get; set; }
    public bool chkInManagers { get; set; }

    [Display(Name = "Account Locked")]
    public bool chkIsLocked { get; set; }

}

[Authorize(Roles = Constants.AdministratorsRole)]
public class AddUserModel(UserManager<IdentityUser> userManager, BIRLContext context) : PageModel
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly BIRLContext _context = context;

    [BindProperty(SupportsGet = true)]
    public User user { get; set; }
    public string ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var newUser = new IdentityUser { UserName = user.UserName, Email = user.Email };

        if (user != null)
        {
            var result = await _userManager.CreateAsync(newUser, user.Password);

            if (result.Succeeded)
            {
                var emailcode = await _userManager.GenerateChangeEmailTokenAsync(newUser, user.Email);
                result = await _userManager.ChangeEmailAsync(newUser, user.Email, emailcode);
            }

            if (result.Succeeded)
            {
                var phonecode = await _userManager.GenerateChangePhoneNumberTokenAsync(newUser, user.Phone);
                result = await _userManager.ChangePhoneNumberAsync(newUser, user.Phone, phonecode);
            }

            if (result.Succeeded)
            {
                if (user.chkInAdministrators)
                {
                    result = await _userManager.AddToRoleAsync(newUser, Constants.AdministratorsRole);
                }

                if (user.chkInManagers)
                {
                    result = await _userManager.AddToRoleAsync(newUser, Constants.ManagersRole);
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

            //Here if user successsfully created. 

            //Attempt to add user reference data.  Ignore errors from collisions
            //with any pre-existing data.

            try
            {
                SeedUserData.Initialize(_context, newUser.NormalizedUserName).Wait();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Could not seed user data: {ex.Message}\nDetails: {ex.InnerException?.Message}";
                return Page();
            }

        }
        else
        {
            ModelState.AddModelError(string.Empty, $"Could not create user: {user.UserName}");
            return Page();
        }

        return LocalRedirect("~/Identity/Admin");
    }
}
