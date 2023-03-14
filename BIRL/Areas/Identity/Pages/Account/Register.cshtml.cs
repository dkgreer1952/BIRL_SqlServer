using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using BIRL.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace BIRL.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    protected readonly BIRLContext _context;

    public RegisterModel(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        BIRLContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; }

    public string ReturnUrl { get; set; }

    public IList<AuthenticationScheme> ExternalLogins { get; set; }

    public class InputModel
    {
        [Required]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public async Task OnGetAsync(string returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        if (ModelState.IsValid)
        {
            var user = new IdentityUser { UserName = Input.UserName, Email = Input.Email };
            var result = await _userManager.CreateAsync(user, Input.Password);
            if (result.Succeeded)
            {
                _logger.LogInformation("User created a new account with password.");

                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = user.Id, code, returnUrl },
                    protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                {
                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });
                }
                else
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);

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

                    return LocalRedirect(returnUrl);
                }
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        // If we got this far, something failed, redisplay form
        return Page();
    }
}
