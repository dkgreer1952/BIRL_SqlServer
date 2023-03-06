
using BIRL.Models;

namespace BIRL.Pages.Configuration;

[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

    public string FormOwner { get; set; }
    public bool chkDescriptions { get; set; }
    public bool chkQueries { get; set; }
    public string Banner { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options
        IQueryable<Birlconfig> qryOptions = from o in _context.Birlconfigs
                              where o.Configcategory.Equals("OPTION")
                              && o.OwnerId.Equals(FormOwner)
                              select o;

        var ShowDescriptions = await qryOptions.Where(o => o.ConfigKey == "DESCPOPUP").FirstOrDefaultAsync();

        chkDescriptions = ShowDescriptions != null && ShowDescriptions.ConfigValue == "X";

        var ShowQueries = await qryOptions.Where(o => o.ConfigKey == "QUERYPOPUP").FirstOrDefaultAsync();

        chkQueries = ShowQueries != null && ShowQueries.ConfigValue == "X";

        var qryBanner = from o in _context.Birlconfigs
                        where o.Configcategory.Equals("OPTION")
                        && o.OwnerId.Equals("ALL")
                        && o.ConfigKey.Equals("BANNER")
                        select o.ConfigValue;

        Banner = await qryBanner.FirstOrDefaultAsync();

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Save the options

            IQueryable<Birlconfig> qryOptions = from o in _context.Birlconfigs
                              where o.Configcategory.Equals("OPTION")
                              && o.OwnerId.Equals(FormOwner)
                              select o;

            var ShowDescriptions = qryOptions.Where(o => o.ConfigKey == "DESCPOPUP").FirstOrDefault();

            if (ShowDescriptions != null)
            {
                ShowDescriptions.ConfigValue = chkDescriptions ? "X" : null;
            }
            else
            {
                _context.Birlconfigs.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "DESCPOPUP",
                    ConfigValue = chkDescriptions ? "X" : null,
                    OwnerId = FormOwner,
                    Sortdir = "NA"
                });
            }

            var ShowQueries = qryOptions.Where(o => o.ConfigKey == "QUERYPOPUP").FirstOrDefault();

            if (ShowQueries != null)
            {
                ShowQueries.ConfigValue = chkQueries ? "X" : null;
            }
            else
            {
                _context.Birlconfigs.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "QUERYPOPUP",
                    ConfigValue = chkQueries ? "X" : null,
                    OwnerId = FormOwner,
                    Sortdir = "NA"
                });
            }

            var qryBanner = from o in _context.Birlconfigs
                            where o.Configcategory.Equals("OPTION")
                            && o.ConfigKey.Equals("BANNER")
                            select o;

            var BannerRec = qryBanner.FirstOrDefault();

            if (BannerRec != null)
            {
                BannerRec.ConfigValue = Banner;
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" });
    }
}
