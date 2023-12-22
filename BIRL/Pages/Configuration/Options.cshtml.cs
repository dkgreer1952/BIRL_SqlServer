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

    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options
        IQueryable<Options> qryOptions = from o in _context.Options
                                         where o.ConfigCategory.Equals("OPTION")
                                         && o.OwnerId.Equals(FormOwner)
                                         select o;

        var ShowDescriptions = await qryOptions.Where(o => o.ConfigKey == "DESCPOPUP").FirstOrDefaultAsync();

        chkDescriptions = ShowDescriptions is not null && ShowDescriptions.ConfigValue == "X";

        var ShowQueries = await qryOptions.Where(o => o.ConfigKey == "QUERYPOPUP").FirstOrDefaultAsync();

        chkQueries = ShowQueries is not null && ShowQueries.ConfigValue == "X";

        var ShowBookCover = await qryOptions.Where(o => o.ConfigKey == "BOOKCOVER").FirstOrDefaultAsync();

        chkBookCover = ShowBookCover is not null && ShowBookCover.ConfigValue == "X";

        var qryMaxAuthors = from o in _context.Options
                            where o.ConfigCategory.Equals("OPTION")
                            && o.ConfigKey.Equals("MaxAuthors")
                            && o.OwnerId == FormOwner
                            select o.ConfigValue;

        if (int.TryParse(await qryMaxAuthors.FirstOrDefaultAsync(), out int MaxAuthors))
        {
            MaxAuthorsFetch = MaxAuthors;
        }

        var qryMaxBooks = from o in _context.Options
                          where o.ConfigCategory.Equals("OPTION")
                          && o.ConfigKey.Equals("MaxBooks")
                          && o.OwnerId.Equals(FormOwner)
                          select o.ConfigValue;

        if (int.TryParse(await qryMaxBooks.FirstOrDefaultAsync(), out int MaxBooks))
        {
            MaxBooksFetch = MaxBooks;
        }

        var qryBanner = from o in _context.Options
                        where o.ConfigCategory.Equals("OPTION")
                        && o.ConfigKey.Equals("BANNER")
                        && o.OwnerId.Equals("ALL")
                        select o.ConfigValue;

        Banner = await qryBanner.FirstOrDefaultAsync();

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Save the options

            IQueryable<Options> qryOptions = from o in _context.Options
                                             where o.ConfigCategory.Equals("OPTION")
                                             && o.OwnerId.Equals(FormOwner)
                                             select o;

            if (qryOptions.Where(o => o.ConfigKey == "DESCPOPUP").FirstOrDefault() is Options ShowDescriptions)
            {
                ShowDescriptions.ConfigValue = chkDescriptions ? "X" : null;
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "DESCPOPUP",
                    ConfigValue = chkDescriptions ? "X" : null,
                    OwnerId = FormOwner
                });
            }

            if (qryOptions.Where(o => o.ConfigKey == "QUERYPOPUP").FirstOrDefault() is Options ShowQueries)
            {
                ShowQueries.ConfigValue = chkQueries ? "X" : null;
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "QUERYPOPUP",
                    ConfigValue = chkQueries ? "X" : null,
                    OwnerId = FormOwner
                });
            }

            if (qryOptions.Where(o => o.ConfigKey == "BOOKCOVER").FirstOrDefault() is Options ShowBookCover)
            {
                ShowBookCover.ConfigValue = chkBookCover ? "X" : null;
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "BOOKCOVER",
                    ConfigValue = chkBookCover ? "X" : null,
                    OwnerId = FormOwner
                });
            }

            if (qryOptions.Where(o => o.ConfigKey == "MaxAuthors").FirstOrDefault() is Options MaxAuthors)
            {
                MaxAuthors.ConfigValue = MaxAuthorsFetch.ToString();
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "MaxAuthors",
                    ConfigValue = MaxAuthorsFetch.ToString(),
                    OwnerId = FormOwner
                });
            }

            if (qryOptions.Where(o => o.ConfigKey == "MaxBooks").FirstOrDefault() is Options MaxBooks)
            {
                MaxBooks.ConfigValue = MaxBooksFetch.ToString();
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "MaxBooks",
                    ConfigValue = MaxBooksFetch.ToString(),
                    OwnerId = FormOwner
                }
                );
            }

            await _context.SaveChangesAsync();

            msgBanner = Banner; //msgBanner.Set does its own Save

        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = DataActions.Updated });
    }
}
