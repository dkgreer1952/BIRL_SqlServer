using System.ComponentModel.DataAnnotations;
using BIRL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Areas.Identity.Pages.Admin;

[Authorize(Roles = Constants.AdministratorsRole)]
public class AddUserModel : PageModel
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
    [BindProperty(SupportsGet = true)]
    [Display(Name = "Phone number")]
    public string Phone { get; set; }

    [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Required]
    [BindProperty(SupportsGet = true)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkInAdministrators { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkInManagers { get; set; }

    private readonly UserManager<IdentityUser> _userManager;
    private readonly BIRLContext _context;
    public AddUserModel(UserManager<IdentityUser> userManager, BIRLContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new IdentityUser { UserName = UserName, Email = Email };

        if (user != null)
        {
            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                var emailcode = await _userManager.GenerateChangeEmailTokenAsync(user, Email);
                result = await _userManager.ChangeEmailAsync(user, Email, emailcode);
            }

            if (result.Succeeded)
            {
                var phonecode = await _userManager.GenerateChangePhoneNumberTokenAsync(user, Phone);
                result = await _userManager.ChangePhoneNumberAsync(user, Phone, phonecode);
            }

            if (result.Succeeded)
            {
                if (chkInAdministrators)
                {
                    result = await _userManager.AddToRoleAsync(user, Constants.AdministratorsRole);
                }

                if (chkInManagers)
                {
                    result = await _userManager.AddToRoleAsync(user, Constants.ManagersRole);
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

            //Attempt to add user reference data from template records.  Ignore errors from collisions
            //with any pre-existing data.

            foreach (var sort in _context.Sort.Where(c => c.OwnerId.Equals("TEMPLATE")))
            {
                _context.Sort.Add(new Sort
                {
                    SortCol = sort.SortCol,
                    AscOrder = sort.AscOrder,
                    DescOrder = sort.DescOrder,
                    ColOrder = sort.ColOrder,
                    OwnerId = user.NormalizedUserName
                });
            }

            _context.FilterGroups.Add(new FilterGroups
            {
                GroupId = 1,
                SortOrder = 1,
                GroupName = "Default",
                OwnerId = user.NormalizedUserName
            });

            _context.Birlconfigs.Add(new Birlconfig
            {
                Configcategory = "FILTER",
                ConfigKey = "BOOKS",
                OwnerId = user.NormalizedUserName,
                Sortdir = "NA"
            });

            try
            {
                _context.SaveChanges();
            }
            catch (Exception)
            {
                ModelState.Clear();
            }

            //Add a set of genres to kick start the user

            foreach (var genre in _context.Genres.Where(g => g.OwnerId.Equals("TEMPLATE")))
            {
                _context.Genres.Add(new Genre
                {
                    GenreId = genre.GenreId,
                    GenreName = genre.GenreName,
                    OwnerId = user.NormalizedUserName
                });
            }

            try
            {
                _context.SaveChanges();
            }
            catch (Exception)
            {
                ModelState.Clear();
            }

            //Add a set of booklists

            foreach (var list in _context.Lists.Where(l => l.OwnerId.Equals("TEMPLATE")))
            {
                _context.Lists.Add(new List
                {
                    ListId = list.ListId,
                    ListName = list.ListName,
                    Description = list.Description,
                    ListUrl = list.ListUrl,
                    OwnerId = user.NormalizedUserName
                });
            }

            try
            {
                _context.SaveChanges();
            }
            catch (Exception)
            {
                ModelState.Clear();
            }
        }
        else
        {
            ModelState.AddModelError(string.Empty, $"Could not create user: {UserName}");
            return Page();
        }

        return LocalRedirect("~/Identity/Admin");
    }
}
