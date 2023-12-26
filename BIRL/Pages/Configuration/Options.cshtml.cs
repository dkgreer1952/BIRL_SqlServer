using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Configuration;

[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }
    public string FormOwner { get; set; }
    public bool chkDescriptions { get; set; }
    public bool chkQueries { get; set; }
    public bool chkBookCover { get; set; }

    [Display(Name = "Max Authors Fetch")]
    public int? MaxAuthorsFetch { get; set; }

    [Display(Name = "Max Books Fetch")]
    public int? MaxBooksFetch { get; set; }
    public string Banner { get; set; }

    public IActionResult OnGet()
    {
        //If you're not an Administrator, you can only edit your own options
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options
        using var optionsValues = new OptionsValues(_context, FormOwner);

        chkDescriptions = optionsValues.DescPopup;

        chkQueries = optionsValues.QueryPopup;

        chkBookCover = optionsValues.BookCover;

        MaxAuthorsFetch = optionsValues.MaxAuthors;

        MaxBooksFetch = optionsValues.MaxBooks;

        Banner = optionsValues.Banner;

        return Page();

    }

    public IActionResult OnPostSave()
    {
        Response.Cookies.Delete(_cookieBanner);

        try
        {
            //Save the options

            using var optionsValues = new OptionsValues(_context, FormOwner)
            {
                DescPopup = chkDescriptions,
                QueryPopup = chkQueries,
                BookCover = chkBookCover,
                MaxAuthors = MaxAuthorsFetch,
                MaxBooks = MaxBooksFetch,
                Banner = Banner
            };

        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = DataActions.Updated });
    }
}
