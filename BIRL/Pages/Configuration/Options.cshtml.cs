global using FilterType = (string GroupName, string FilterName, string Query);
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Configuration;

public static class OptionsConfig
{
    public const string BannerKey = "Banner";
    public const string UserOptionsCategory = "OPTIONS";
    public const string UserOptionsKey = "USER";
}

public class OptionBookFilter
{
    public int GroupId { get; set; }
    public int FilterId { get; set; }
}
internal class Option
{
    public int? MaxAuthors { get; set; }
    public int? MaxBooks { get; set; }
    public bool QueryPopup { get; set; }
    public bool DescPopup { get; set; }
    public bool BookCover { get; set; }
    public OptionBookFilter BookFilter { get; set; }
    public FilterType CurrentFilter { get; set; }
    public int? MaxModAge { get; set; }
    public int OldListAge { get; set; }
    public bool ShowFilterGroup { get; set; }
    public bool ShowColumnCounts { get; set; }
}

public interface IOptionsValues
{
    void Initialize(string Owner);
    int? MaxAuthors { get; set; }
    int? MaxBooks { get; set; }
    bool QueryPopup { get; set; }
    bool DescPopup { get; set; }
    bool BookCover { get; set; }
    OptionBookFilter BookFilter { get; set; }
    FilterType CurrentFilter { get; }
    int? MaxModAge { get; set; }
    int OldListAge { get; set; }
    bool ShowFilterGroup { get; set; }
    string Banner { get; set; }
    bool ShowColumnCounts { get; set; }
}

//This class is registered as a singleton service in Program.cs.
//The instance of it is passed to the constructor of every page.
public sealed class OptionsJson([FromServices] IServiceScopeFactory serviceScopeFactory) : IOptionsValues
{
    //Because this service runs as a singleton, we cannot simply pass the BIRLContext in the constructor.
    //The middleware would throw a System.AggregateException, stating that:
    //Cannot consume scoped service 'BIRL.Models.BIRLContext' from singleton 'BIRL.Pages.Configuration.IOptionsValues'.)'
    //Thus, we must construct a locally-scoped instance of BIRLContext.
    //The _context instance will endure for the duration of the program.
    private readonly BIRLContext _context = serviceScopeFactory.CreateScope().ServiceProvider.GetService<BIRLContext>();
    private string _owner;
    private Option _options;
    private readonly JsonSerializerOptions sOptions = new(JsonSerializerDefaults.Web);

    void SaveOptions()
    {
        string jsonOptions = JsonSerializer.Serialize(_options, sOptions);

        IQueryable<Options> qryOptions = from o in _context.Options
                                         where o.ConfigCategory.Equals(OptionsConfig.UserOptionsCategory)
                                         && o.ConfigKey.Equals(OptionsConfig.UserOptionsKey) && o.OwnerId.Equals(_owner)
                                         select o;

        if (qryOptions.FirstOrDefault() is Options userOptions)
        {
            userOptions.ConfigValue = jsonOptions;
        }
        else
        {
            _context.Options.Add(new()
            {
                ConfigCategory = OptionsConfig.UserOptionsCategory,
                ConfigKey = OptionsConfig.UserOptionsKey,
                ConfigValue = jsonOptions,
                OwnerId = _owner
            });
        }

        _context.SaveChanges();

    }
    //Initialize is called inside BasePageModel for every Get and Post.
    public void Initialize(string Owner)
    {
        //If the owner has not changed, do nothing
        if (Owner != _owner)
        {
            //Otherwise, load the new user's options
            _owner = Owner;

            var qryOptions = from o in _context.Options
                             where o.ConfigCategory.Equals(OptionsConfig.UserOptionsCategory)
                             && o.ConfigKey.Equals(OptionsConfig.UserOptionsKey) && o.OwnerId.Equals(_owner)
                             select o.ConfigValue;

            string jsonOptions = qryOptions.FirstOrDefault();

            jsonOptions ??= "{}";

            _options = JsonSerializer.Deserialize<Option>(jsonOptions, sOptions);
        }
    }

    public int? MaxAuthors
    {
        get
        {
            return _options.MaxAuthors;
        }
        set
        {
            _options.MaxAuthors = value;

            SaveOptions();
        }
    }
    public int? MaxBooks
    {
        get
        {
            return _options.MaxBooks;
        }
        set
        {
            _options.MaxBooks = value;

            SaveOptions();
        }
    }
    public bool QueryPopup
    {
        get
        {
            return _options.QueryPopup;
        }
        set
        {
            _options.QueryPopup = value;

            SaveOptions();
        }
    }
    public bool DescPopup
    {
        get
        {
            return _options.DescPopup;
        }
        set
        {
            _options.DescPopup = value;

            SaveOptions();
        }
    }
    public bool BookCover
    {
        get
        {
            return _options.BookCover;
        }
        set
        {
            _options.BookCover = value;

            SaveOptions();
        }
    }
    public OptionBookFilter BookFilter
    {
        get
        {
            return _options.BookFilter;
        }
        set
        {
            _options.BookFilter = value;

            SaveOptions();
        }
    }
    public FilterType CurrentFilter
    {
        get
        {
            string groupName = string.Empty;
            string filterName = "None";
            string filterQuery = string.Empty;

            if (BookFilter != null)
            {
                if (_context.FilterGroups.AsNoTracking().FirstOrDefault(g => g.GroupId == BookFilter.GroupId && g.OwnerId == _owner) is FilterGroups group)
                {
                    groupName = group.GroupName;
                }

                if (_context.Filters.AsNoTracking().FirstOrDefault(f => f.FilterId == BookFilter.FilterId && f.GroupId == BookFilter.GroupId && f.OwnerId == _owner) is Filters filter)
                {
                    filterName = filter.Description;
                    filterQuery = filter.Query;
                }
            }

            return (groupName, filterName, filterQuery);
        }
    }
    public int? MaxModAge
    {
        get
        {
            return _options.MaxModAge;
        }
        set
        {
            _options.MaxModAge = value;

            SaveOptions();
        }
    }
    public int OldListAge
    {
        get
        {
            return _options.OldListAge;
        }
        set
        {
            _options.OldListAge = value;

            SaveOptions();
        }
    }
    public bool ShowFilterGroup
    {
        get
        {
            return _options.ShowFilterGroup;
        }
        set
        {
            _options.ShowFilterGroup = value;

            SaveOptions();
        }
    }
    public string Banner
    {
        get
        {
            var qryBanner = from o in _context.Options
                            where o.ConfigCategory.Equals("OPTION")
                            && o.ConfigKey.Equals("BANNER")
                            && o.OwnerId == "ALL"
                            select o.ConfigValue;

            return qryBanner.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Options> qryBanner = from o in _context.Options
                                           where o.ConfigCategory.Equals("OPTION")
                                           && o.ConfigKey.Equals("BANNER")
                                           && o.OwnerId.Equals("ALL")
                                           select o;

            if (qryBanner.FirstOrDefault() is Options banner)
            {
                banner.ConfigValue = value;
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "BANNER",
                    ConfigValue = value,
                    OwnerId = "ALL"
                });
            }

            _context.SaveChanges();
        }
    }
    public bool ShowColumnCounts
    {
        get
        {
            return _options.ShowColumnCounts;
        }
        set
        {
            _options.ShowColumnCounts = value;

            SaveOptions();
        }
    }

}

[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext _context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<OptionsModel> logger, IOptionsValues options)
        : base(_context, configuration, authorizationService, options, logger)
    {
        _options = options;
    }

    #region Properties

    public bool IsSaved { get; set; }

    [Display(Name = "Show popup descriptions on titles")]
    public bool chkDescriptions { get; set; }
    public bool chkDescriptionsOriginal { get; private set; }

    [Display(Name = "Show popup Queries on Filters")]
    public bool chkQueries { get; set; }
    public bool chkQueriesOriginal { get; private set; }

    [Display(Name = "Show book covers")]
    public bool chkBookCover { get; set; }
    public bool chkBookCoverOriginal { get; private set; }

    [Display(Name = "Max Authors Fetch")]
    public int? MaxAuthorsFetch { get; set; }
    public int? MaxAuthorsFetchOriginal { get; private set; }

    [Display(Name = "Max Books Fetch")]
    public int? MaxBooksFetch { get; set; }
    public int? MaxBooksFetchOriginal { get; private set; }

    [Display(Name = "Show Active Filter Group")]
    public bool chkShowFilterGroup { get; set; }
    public bool chkShowFilterGroupOriginal { get; private set; }
    public string Banner { get; set; }
    public string BannerOriginal { get; private set; }

    [Display(Name = "Show Column Counts")]
    public bool chkColumnCounts { get; set; }
    public bool chkColumnCountsOriginal { get; private set; }
    #endregion

    public IActionResult OnGet()
    {
        //Options

        chkDescriptionsOriginal = chkDescriptions = _options.DescPopup;

        chkQueriesOriginal = chkQueries = _options.QueryPopup;

        chkBookCoverOriginal = chkBookCover = _options.BookCover;

        MaxAuthorsFetchOriginal = MaxAuthorsFetch = _options.MaxAuthors;

        MaxBooksFetchOriginal = MaxBooksFetch = _options.MaxBooks;

        chkShowFilterGroupOriginal = chkShowFilterGroup = _options.ShowFilterGroup;

        BannerOriginal = Banner = _options.Banner;

        chkColumnCountsOriginal = chkColumnCounts = _options.ShowColumnCounts;

        return Page();

    }

    public IActionResult OnPostSave()
    {
        try
        {
            //Save the options

            _options.DescPopup = chkDescriptions;
            _options.QueryPopup = chkQueries;
            _options.BookCover = chkBookCover;
            _options.MaxAuthors = MaxAuthorsFetch;
            _options.MaxBooks = MaxBooksFetch;
            _options.ShowFilterGroup = chkShowFilterGroup;
            _options.Banner = Banner;
            _options.ShowColumnCounts = chkColumnCounts;

            Response.Cookies.Append(OptionsConfig.BannerKey, Banner ?? "None", new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.BannerExpiration)
            });

            IsSaved = true;
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                ShowError(exInner.Message, exInner.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            _logger.LogError(BIRLEventId.InvalidOperationException, ex, ex.Message);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }

        return Page();
    }
}
