namespace BIRL.Pages.Configuration;

[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }
    public string FormOwner { get; set; }
    public bool chkDescriptions { get; set; }
    public bool chkQueries { get; set; }
    public bool chkBookCover { get; set; }
    public int? MaxAuthorsFetch { get; set; }
    public int? MaxBooksFetch { get; set; }
    public string Banner { get; set; }

    public IActionResult OnGet()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options
        var optionsValues = new OptionsValues(_context, FormOwner);

        chkDescriptions = optionsValues.DescPopup is not null && optionsValues.DescPopup.Equals("X");

        chkQueries = optionsValues.QueryPopup is not null && optionsValues.QueryPopup.Equals("X");

        chkBookCover = optionsValues.BookCover is not null && optionsValues.BookCover.Equals("X");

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

            var optionsValues = new OptionsValues(_context, FormOwner)
            {
                DescPopup = chkDescriptions ? "X" : null,
                QueryPopup = chkQueries ? "X" : null,
                BookCover = chkBookCover ? "X" : null,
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
