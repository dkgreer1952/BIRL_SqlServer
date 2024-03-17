using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Configuration;
public class OptionsValues(BIRLContext context, string OwnerId = "ALL")
{
    public int? MaxAuthors
    {
        get
        {
            var qryMaxAuthors = from o in context.Options
                                where o.ConfigCategory.Equals("OPTION")
                                && o.ConfigKey.Equals("MaxAuthors")
                                && o.OwnerId == OwnerId
                                select o.ConfigValue;

            if (int.TryParse(qryMaxAuthors.AsNoTracking().FirstOrDefault(), out int MaxAuthors))
            {
                return MaxAuthors;
            }
            else return null;

        }
        set
        {
            IQueryable<Options> qryOptions = from o in context.Options
                                             where o.ConfigCategory.Equals("OPTION")
                                             && o.OwnerId.Equals(OwnerId)
                                             select o;

            if (qryOptions.Where(o => o.ConfigKey == "MaxAuthors").FirstOrDefault() is Options MaxAuthors)
            {
                MaxAuthors.ConfigValue = value.ToString();
                MaxAuthors.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "MaxAuthors",
                    ConfigValue = value.ToString(),
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public int? MaxBooks
    {
        get
        {
            var qryMaxBooks = from o in context.Options
                              where o.ConfigCategory.Equals("OPTION")
                              && o.ConfigKey.Equals("MaxBooks")
                              && o.OwnerId == OwnerId
                              select o.ConfigValue;

            if (int.TryParse(qryMaxBooks.AsNoTracking().FirstOrDefault(), out int MaxBooks))
            {
                return MaxBooks;
            }
            else return null;

        }
        set
        {
            IQueryable<Options> qryOptions = from o in context.Options
                                             where o.ConfigCategory.Equals("OPTION")
                                             && o.OwnerId.Equals(OwnerId)
                                             select o;

            if (qryOptions.Where(o => o.ConfigKey == "MaxBooks").FirstOrDefault() is Options MaxBooks)
            {
                MaxBooks.ConfigValue = value.ToString();
                MaxBooks.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "MaxBooks",
                    ConfigValue = value.ToString(),
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public bool QueryPopup
    {
        get
        {
            var qryPopup = from o in context.Options
                           where o.ConfigCategory.Equals("OPTION")
                           && o.ConfigKey.Equals("QUERYPOPUP")
                           && o.OwnerId == OwnerId
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";
        }
        set
        {
            IQueryable<Options> qryPopup = from o in context.Options
                                           where o.ConfigCategory.Equals("OPTION")
                                           && o.ConfigKey.Equals("QUERYPOPUP")
                                           && o.OwnerId.Equals(OwnerId)
                                           select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
                popup.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "QUERYPOPUP",
                    ConfigValue = value ? "X" : null,
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();
        }
    }
    public bool DescPopup
    {
        get
        {
            var qryPopup = from o in context.Options
                           where o.ConfigCategory.Equals("OPTION")
                           && o.ConfigKey.Equals("DESCPOPUP")
                           && o.OwnerId == OwnerId
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";

        }

        set
        {
            IQueryable<Options> qryPopup = from o in context.Options
                                           where o.ConfigCategory.Equals("OPTION")
                                           && o.ConfigKey.Equals("DESCPOPUP")
                                           && o.OwnerId.Equals(OwnerId)
                                           select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
                popup.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "DESCPOPUP",
                    ConfigValue = value ? "X" : null,
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public bool BookCover
    {
        get
        {
            var qryBookCover = from o in context.Options
                               where o.ConfigCategory.Equals("OPTION")
                               && o.ConfigKey.Equals("BOOKCOVER")
                               && o.OwnerId == OwnerId
                               select o.ConfigValue;

            return qryBookCover.AsNoTracking().FirstOrDefault() == "X";
        }

        set
        {
            IQueryable<Options> qryBookCover = from o in context.Options
                                               where o.ConfigCategory.Equals("OPTION")
                                               && o.ConfigKey.Equals("BOOKCOVER")
                                               && o.OwnerId.Equals(OwnerId)
                                               select o;

            var bookcover = qryBookCover.FirstOrDefault();

            if (bookcover is not null)
            {
                bookcover.ConfigValue = value ? "X" : null;
                bookcover.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "BOOKCOVER",
                    ConfigValue = value ? "X" : null,
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public string Books
    {
        get
        {
            var qryBooks = from o in context.Options
                           where o.ConfigCategory.Equals("FILTER")
                           && o.ConfigKey.Equals("BOOKS")
                           && o.OwnerId == OwnerId
                           select o.ConfigValue;

            return qryBooks.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Options> qryBooks = from o in context.Options
                                           where o.ConfigCategory.Equals("FILTER")
                                           && o.ConfigKey.Equals("BOOKS")
                                           && o.OwnerId.Equals(OwnerId)
                                           select o;

            var books = qryBooks.FirstOrDefault();

            if (books is not null)
            {
                books.ConfigValue = value;
                books.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "FILTER",
                    ConfigKey = "BOOKS",
                    ConfigValue = value,
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public string Banner
    {
        get
        {
            var qryBanner = from o in context.Options
                            where o.ConfigCategory.Equals("OPTION")
                            && o.ConfigKey.Equals("BANNER")
                            && o.OwnerId == "ALL"
                            select o.ConfigValue;

            return qryBanner.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Options> qryBanner = from o in context.Options
                                            where o.ConfigCategory.Equals("OPTION")
                                            && o.ConfigKey.Equals("BANNER")
                                            && o.OwnerId.Equals("ALL")
                                            select o;

            var banner = qryBanner.FirstOrDefault();

            if (banner is not null)
            {
                banner.ConfigValue = value;
                banner.ModDate = DateTime.Now;
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "BANNER",
                    ConfigValue = value,
                    OwnerId = "ALL"
                });
            }

            context.SaveChanges();

        }
    }
    public bool ShowColumnCounts
    {
        get
        {
            var qryOptions = from o in context.Options
                             where o.ConfigCategory.Equals("OPTION")
                             && o.ConfigKey.Equals("ShowColumnCounts")
                             && o.OwnerId == OwnerId
                             select o.ConfigValue;

            if (bool.TryParse(qryOptions.AsNoTracking().FirstOrDefault(), out bool ShowCounts))
            {
                return ShowCounts;
            }
            else return false;
        }

        set
        {
            IQueryable<Options> qryOptions = from o in context.Options
                                            where o.ConfigCategory.Equals("OPTION")
                                            && o.OwnerId.Equals(OwnerId)
                                            select o;

            if (qryOptions.Where(o => o.ConfigKey == "ShowColumnCounts").FirstOrDefault() is Options ShowCounts)
            {
                ShowCounts.ConfigValue = value.ToString();
            }
            else
            {
                context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "ShowColumnCounts",
                    ConfigValue = value.ToString(),
                    OwnerId = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
}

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

    [Display(Name = "Display Column Counts")]
    public bool ShowColumnCounts { get; set; }

    public IActionResult OnGet()
    {
        //If you're not an Administrator, you can only edit your own options
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options
        var optionsValues = new OptionsValues(_context, FormOwner);

        chkDescriptions = optionsValues.DescPopup;

        chkQueries = optionsValues.QueryPopup;

        chkBookCover = optionsValues.BookCover;

        MaxAuthorsFetch = optionsValues.MaxAuthors;

        MaxBooksFetch = optionsValues.MaxBooks;

        Banner = optionsValues.Banner;

        ShowColumnCounts = optionsValues.ShowColumnCounts;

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
                DescPopup = chkDescriptions,
                QueryPopup = chkQueries,
                BookCover = chkBookCover,
                MaxAuthors = MaxAuthorsFetch,
                MaxBooks = MaxBooksFetch,
                Banner = Banner,
                ShowColumnCounts = ShowColumnCounts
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
