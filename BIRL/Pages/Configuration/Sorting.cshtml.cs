namespace BIRL.Pages.Configuration;
public class ColumnSort
{
    public string ColumnName { get; set; }
    public string AscSort { get; set; }
    public string DescSort { get; set; }
}

[BindProperties]
public class SortingModel : BasePageModel
{
    private readonly string[] Cols =
    {
        "DEFAULT",
        "BOOKID",
        "AUTHOR",
        "GENRE",
        "TITLE",
        "PUBLISHED",
        "LISTS",
        "HARDCOVER",
        "PAPERBACK",
        "KINDLE",
        "NOOK",
        "ACQUIRED",
        "READ"
    };

    public SortingModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }
    public List<ColumnSort> SortList { get; set; }
    public string FormOwner { get; set; }
    public bool chkDescriptions { get; set; }
    public string Banner { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        var qrySort = from s in _context.Birlconfigs
                      where s.OwnerId.Equals(FormOwner)
                      && s.Configcategory.Equals("SORT")
                      orderby s.ConfigKey
                      select s;

        SortList = new List<ColumnSort>();

        foreach (var col in Cols)
        {
            var qryAsc = qrySort.Where(s => s.Sortdir.Equals("ASC") && s.ConfigKey.Equals(col));
            var qryDesc = qrySort.Where(s => s.Sortdir.Equals("DESC") && s.ConfigKey.Equals(col));

            SortList.Add(new ColumnSort
            {
                ColumnName = col,
                AscSort = (await qryAsc.FirstAsync()).ConfigValue,
                DescSort = (await qryDesc.FirstAsync()).ConfigValue
            });
        }

        //Options
        var qryDescriptions = from o in _context.Birlconfigs
                              where o.Configcategory.Equals("OPTION")
                              && o.OwnerId.Equals(FormOwner)
                              && o.ConfigKey.Equals("TOOLTIPS")
                              select o.ConfigValue;

        chkDescriptions = false;

        string Options = await qryDescriptions.FirstOrDefaultAsync();

        if (!string.IsNullOrEmpty(Options))
        {
            chkDescriptions = Options.Equals("X");
        }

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
            //Update the column sort values

            var qrySort = from s in _context.Birlconfigs
                          where s.OwnerId.Equals(FormOwner)
                          && s.Configcategory.Equals("SORT")
                          orderby s.ConfigKey
                          select s;


            foreach (var col in Cols)
            {
                var query = SortList.Find(a => a.ColumnName.Equals(col));

                var qryCol = qrySort.Where(c => c.ConfigKey.Equals(col) && c.Sortdir.Equals("ASC"));
                qryCol.First().ConfigValue = query.AscSort;

                qryCol = qrySort.Where(c => c.ConfigKey.Equals(col) && c.Sortdir.Equals("DESC"));
                qryCol.First().ConfigValue = query.DescSort;
            }

            //Save the options

            var qryToolTips = from o in _context.Birlconfigs
                              where o.Configcategory.Equals("OPTION")
                              && o.ConfigKey.Equals("TOOLTIPS")
                              && o.OwnerId.Equals(FormOwner)
                              select o;

            var ToolTips = qryToolTips.FirstOrDefault();

            if (ToolTips != null)
            {
                ToolTips.ConfigValue = chkDescriptions ? "X" : null;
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
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" });
    }

}
