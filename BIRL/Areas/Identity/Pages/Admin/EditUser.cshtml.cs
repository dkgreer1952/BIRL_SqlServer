using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using BIRL.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Areas.Identity.Pages.Admin
{
    [Authorize(Roles = Constants.AdministratorsRole)]
    public class UserModel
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

        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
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
    public class EditUserModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        public EditUserModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public UserModel Input { get; set; }

        [BindProperty(SupportsGet = true)]
        public string UserId { get; set; }

        public IActionResult OnGet(string UserId)
        {
            var EditUser = _userManager.FindByIdAsync(UserId).Result;

            if (User != null)
            {
                Input.UserName = EditUser.UserName;
                Input.Email = EditUser.Email;
                Input.Phone = EditUser.PhoneNumber;
            }

            var UserRoles = _userManager.GetRolesAsync(EditUser).Result;

            Input.chkInAdministrators = UserRoles.Contains(Constants.AdministratorsRole);
            Input.chkInManagers = UserRoles.Contains(Constants.ManagersRole);
            Input.chkIsLocked = _userManager.IsLockedOutAsync(EditUser).Result;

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

                var result = await _userManager.SetUserNameAsync(EditUser, Input.UserName);

                if (result.Succeeded)
                {
                    var emailcode = await _userManager.GenerateChangeEmailTokenAsync(EditUser, Input.Email);
                    result = await _userManager.ChangeEmailAsync(EditUser, Input.Email, emailcode);
                }

                if (result.Succeeded)
                {
                    var phonecode = await _userManager.GenerateChangePhoneNumberTokenAsync(EditUser, Input.Phone);
                    result = await _userManager.ChangePhoneNumberAsync(EditUser, Input.Phone, phonecode);
                }


                if (result.Succeeded)
                {

                    if (!string.IsNullOrEmpty(Input.Password))
                    {
                        var ResetCode = await _userManager.GeneratePasswordResetTokenAsync(EditUser);

                        result = await _userManager.ResetPasswordAsync(EditUser, ResetCode, Input.Password);
                    }
                }

                if(result.Succeeded)
                {
                    if (UserRoles.Contains(Constants.AdministratorsRole) && !Input.chkInAdministrators)
                    {
                        result = await _userManager.RemoveFromRoleAsync(EditUser, Constants.AdministratorsRole);
                    }
                    else if (!UserRoles.Contains(Constants.AdministratorsRole) && Input.chkInAdministrators)
                    {
                        result = await _userManager.AddToRoleAsync(EditUser, Constants.AdministratorsRole);
                    }

                    if (UserRoles.Contains(Constants.ManagersRole) && !Input.chkInManagers)
                    {
                        result = await _userManager.RemoveFromRoleAsync(EditUser, Constants.ManagersRole);
                    }
                    else if (!UserRoles.Contains(Constants.ManagersRole) && Input.chkInManagers)
                    {
                        result = await _userManager.AddToRoleAsync(EditUser, Constants.ManagersRole);
                    }
                }

                if(result.Succeeded)
                {
                    if (Input.chkIsLocked)
                    {
                        //User is being deliberately locked out (account disabled).
                        result = await _userManager.SetLockoutEndDateAsync(EditUser, DateTime.MaxValue);
                    }
                    else
                    {
                        //Unlock the account by setting the end date in the past.
                        result = await _userManager.SetLockoutEndDateAsync(EditUser, DateTime.Now + TimeSpan.FromMinutes(-1));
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

            return RedirectToPage("./Index");
        }

        public RedirectToPageResult OnPostCancel()
        {
            return RedirectToPage("./Index");
        }
    }
}
