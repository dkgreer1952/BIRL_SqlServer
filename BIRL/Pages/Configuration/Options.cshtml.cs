global using FilterType = (string GroupName, string FilterName, string Query);
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Configuration;

public static class OptionsConfig
{
    public const string BannerKey = "Banner";
}

public class OptionBookFilter
{
    public int GroupId { get; set; }
    public int FilterId { get; set; }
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

public sealed class OptionsValues(BIRLContext context) : IOptionsValues
{
    private readonly BIRLContext _context = context;
    private string _owner;
    private const string OptionCategory = "OPTION";
    private const string FilterCategory = "FILTER1";
    private const string ExceptionMessage = "OptionsValues not initialized with owner";
    private const string MaxAuthorsKey = "MaxAuthors";
    private const string MaxBooksKey = "MaxBooks";
    private const string QueryPopupKey = "QUERYPOPUP";
    private const string DescPopupKey = "DESCPOPUP";
    private const string BookCoverKey = "BookCover";
    private const string BooksKey = "BOOKS";
    private const string MaxModAgeKey = "MaxModAge";
    private const string OldListAgeKey = "OldListAge";
    private const string ShowFilterGroupKey = "ShowFilterGroup";
    private const string BannerKey = "BANNER";
    private const string ShowColumnCountsKey = "ShowColumnCounts";

    public void Initialize(string Owner)
    {
        _owner = Owner;
    }

    public int? MaxAuthors
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxAuthors = from o in _context.Options
                                where o.ConfigCategory.Equals(OptionCategory)
                                && o.ConfigKey.Equals(MaxAuthorsKey)
                                && o.OwnerId == _owner
                                select o.ConfigValue;

            if (int.TryParse(qryMaxAuthors.AsNoTracking().FirstOrDefault(), out int MaxAuthors))
            {
                return MaxAuthors;
            }
            else return null;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryOptions = from o in _context.Options
                                             where o.ConfigCategory.Equals(OptionCategory)
                                             && o.ConfigKey.Equals(MaxAuthorsKey)
                                             && o.OwnerId.Equals(_owner)
                                             select o;

            if (qryOptions.FirstOrDefault() is Options MaxAuthors)
            {
                MaxAuthors.ConfigValue = value.ToString();
                if (_context.Entry(MaxAuthors).State == EntityState.Modified)
                {
                    MaxAuthors.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = MaxAuthorsKey,
                    ConfigValue = value.ToString(),
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public int? MaxBooks
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxBooks = from o in _context.Options
                              where o.ConfigCategory.Equals(OptionCategory)
                              && o.ConfigKey.Equals(MaxBooksKey)
                              && o.OwnerId == _owner
                              select o.ConfigValue;

            if (int.TryParse(qryMaxBooks.AsNoTracking().FirstOrDefault(), out int MaxBooks))
            {
                return MaxBooks;
            }
            else return null;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryOptions = from o in _context.Options
                                             where o.ConfigCategory.Equals(OptionCategory)
                                             && o.ConfigKey.Equals(MaxBooksKey)
                                             && o.OwnerId.Equals(_owner)
                                             select o;

            if (qryOptions.FirstOrDefault() is Options MaxBooks)
            {
                MaxBooks.ConfigValue = value.ToString();
                if (_context.Entry(MaxBooks).State == EntityState.Modified)
                {
                    MaxBooks.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = MaxBooksKey,
                    ConfigValue = value.ToString(),
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public bool QueryPopup
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryPopup = from o in _context.Options
                           where o.ConfigCategory.Equals(OptionCategory)
                           && o.ConfigKey.Equals(QueryPopupKey)
                           && o.OwnerId == _owner
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";
        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryPopup = from o in _context.Options
                                           where o.ConfigCategory.Equals(OptionCategory)
                                           && o.ConfigKey.Equals(QueryPopupKey)
                                           && o.OwnerId.Equals(_owner)
                                           select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
                if (_context.Entry(popup).State == EntityState.Modified)
                {
                    popup.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = QueryPopupKey,
                    ConfigValue = value ? "X" : null,
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();
        }
    }
    public bool DescPopup
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryPopup = from o in _context.Options
                           where o.ConfigCategory.Equals(OptionCategory)
                           && o.ConfigKey.Equals(DescPopupKey)
                           && o.OwnerId == _owner
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";

        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryPopup = from o in _context.Options
                                           where o.ConfigCategory.Equals(OptionCategory)
                                           && o.ConfigKey.Equals(DescPopupKey)
                                           && o.OwnerId.Equals(_owner)
                                           select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
                if (_context.Entry(popup).State == EntityState.Modified)
                {
                    popup.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = DescPopupKey,
                    ConfigValue = value ? "X" : null,
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public bool BookCover
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryBookCover = from o in _context.Options
                               where o.ConfigCategory.Equals(OptionCategory)
                               && o.ConfigKey.Equals(BookCoverKey)
                               && o.OwnerId == _owner
                               select o.ConfigValue;

            return qryBookCover.AsNoTracking().FirstOrDefault() == "X";
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryBookCover = from o in _context.Options
                                               where o.ConfigCategory.Equals(OptionCategory)
                                               && o.ConfigKey.Equals(BookCoverKey)
                                               && o.OwnerId.Equals(_owner)
                                               select o;

            var bookcover = qryBookCover.FirstOrDefault();

            if (bookcover is not null)
            {
                bookcover.ConfigValue = value ? "X" : null;
                if (_context.Entry(bookcover).State == EntityState.Modified)
                {
                    bookcover.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = BookCoverKey,
                    ConfigValue = value ? "X" : null,
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public OptionBookFilter BookFilter
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryBookFilter = from o in _context.Options
                                where o.ConfigCategory.Equals(FilterCategory)
                                && o.ConfigKey.Equals(BooksKey)
                                && o.OwnerId == _owner
                                select o.ConfigValue;

            string json = qryBookFilter.AsNoTracking().FirstOrDefault();

            if (!string.IsNullOrEmpty(json))
            {
                return (JsonSerializer.Deserialize<OptionBookFilter>(json) is OptionBookFilter bookFilter) ? bookFilter : null;
            }
            else return null;
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryBookFilter = from o in _context.Options
                                                where o.ConfigCategory.Equals(FilterCategory)
                                                && o.ConfigKey.Equals(BooksKey)
                                                && o.OwnerId.Equals(_owner)
                                                select o;

            var bookFilter = qryBookFilter.FirstOrDefault();

            if (bookFilter is not null)
            {
                bookFilter.ConfigValue = value != null ? JsonSerializer.Serialize(value) : null;
                if (_context.Entry(bookFilter).State == EntityState.Modified)
                {
                    bookFilter.ModDate = DateTime.Now;
                }
            }
            else if (value != null)
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = FilterCategory,
                    ConfigKey = BooksKey,
                    ConfigValue = JsonSerializer.Serialize(value),
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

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
                if (_context.FilterGroups.AsNoTracking().Where(g => g.GroupId == BookFilter.GroupId && g.OwnerId == _owner).FirstOrDefault() is FilterGroups group)
                {
                    groupName = group.GroupName;
                }

                if (_context.Filters.AsNoTracking().Where(f => f.FilterId == BookFilter.FilterId && f.GroupId == BookFilter.GroupId && f.OwnerId == _owner).FirstOrDefault() is Filters filter)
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
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxModAge = from o in _context.Options
                               where o.ConfigCategory.Equals(OptionCategory)
                               && o.ConfigKey.Equals(MaxModAgeKey)
                               && o.OwnerId == _owner
                               select o.ConfigValue;

            if (int.TryParse(qryMaxModAge.AsNoTracking().FirstOrDefault(), out int MaxModAge))
            {
                return MaxModAge;
            }
            else return null;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryOptions = from o in _context.Options
                                             where o.ConfigCategory.Equals(OptionCategory)
                                             && o.ConfigKey.Equals(MaxModAgeKey)
                                             && o.OwnerId.Equals(_owner)
                                             select o;

            if (qryOptions.FirstOrDefault() is Options MaxModAge)
            {
                MaxModAge.ConfigValue = value.ToString();
                if (_context.Entry(MaxModAge).State == EntityState.Modified)
                {
                    MaxModAge.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = MaxModAgeKey,
                    ConfigValue = value.ToString(),
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public int OldListAge
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxModAge = from o in _context.Options
                               where o.ConfigCategory.Equals(OptionCategory)
                               && o.ConfigKey.Equals(OldListAgeKey)
                               && o.OwnerId == _owner
                               select o.ConfigValue;

            if (int.TryParse(qryMaxModAge.AsNoTracking().FirstOrDefault(), out int OldListAge))
            {
                return OldListAge;
            }
            else return 30;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryOptions = from o in _context.Options
                                             where o.ConfigCategory.Equals(OptionCategory)
                                             && o.ConfigKey.Equals(OldListAgeKey)
                                             && o.OwnerId.Equals(_owner)
                                             select o;

            if (qryOptions.FirstOrDefault() is Options OldListAge)
            {
                OldListAge.ConfigValue = value.ToString();
                if (_context.Entry(OldListAge).State == EntityState.Modified)
                {
                    OldListAge.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = OldListAgeKey,
                    ConfigValue = value.ToString(),
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }

    }
    public bool ShowFilterGroup
    {

        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryFilterGroup = from o in _context.Options
                                 where o.ConfigCategory.Equals(OptionCategory)
                                 && o.ConfigKey.Equals(ShowFilterGroupKey)
                                 && o.OwnerId == _owner
                                 select o.ConfigValue;

            return qryFilterGroup.AsNoTracking().FirstOrDefault() == "X";
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryFilterGroup = from o in _context.Options
                                                 where o.ConfigCategory.Equals(OptionCategory)
                                                 && o.ConfigKey.Equals(ShowFilterGroupKey)
                                                 && o.OwnerId.Equals(_owner)
                                                 select o;

            var showFilterGroup = qryFilterGroup.FirstOrDefault();

            if (showFilterGroup is not null)
            {
                showFilterGroup.ConfigValue = value ? "X" : null;
                if (_context.Entry(showFilterGroup).State == EntityState.Modified)
                {
                    //bookcover.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = ShowFilterGroupKey,
                    ConfigValue = value ? "X" : null,
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }

    public string Banner
    {
        get
        {
            var qryBanner = from o in _context.Options
                            where o.ConfigCategory.Equals(OptionCategory)
                            && o.ConfigKey.Equals(BannerKey)
                            && o.OwnerId == "ALL"
                            select o.ConfigValue;

            return qryBanner.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Options> qryBanner = from o in _context.Options
                                            where o.ConfigCategory.Equals(OptionCategory)
                                            && o.ConfigKey.Equals(BannerKey)
                                            && o.OwnerId.Equals("ALL")
                                            select o;

            var banner = qryBanner.FirstOrDefault();

            if (banner is not null)
            {
                banner.ConfigValue = value;
                if (_context.Entry(banner).State == EntityState.Modified)
                {
                    banner.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = BannerKey,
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
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryOptions = from o in _context.Options
                             where o.ConfigCategory.Equals(OptionCategory)
                             && o.ConfigKey.Equals(ShowColumnCountsKey)
                             && o.OwnerId == _owner
                             select o.ConfigValue;

            if (bool.TryParse(qryOptions.AsNoTracking().FirstOrDefault(), out bool ShowCounts))
            {
                return ShowCounts;
            }
            else return false;
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Options> qryOptions = from o in _context.Options
                                             where o.ConfigCategory.Equals(OptionCategory)
                                             && o.OwnerId.Equals(_owner)
                                             select o;

            if (qryOptions.Where(o => o.ConfigKey == ShowColumnCountsKey).FirstOrDefault() is Options ShowCounts)
            {
                ShowCounts.ConfigValue = value.ToString();
                if (_context.Entry(ShowCounts).State == EntityState.Modified)
                {
                    ShowCounts.ModDate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = OptionCategory,
                    ConfigKey = ShowColumnCountsKey,
                    ConfigValue = value.ToString(),
                    OwnerId = _owner
                });
            }

            _context.SaveChanges();

        }
    }
}

[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext _context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<OptionsModel> logger, IOptionsValues options)
        : base(_context, configuration, authorizationService, logger)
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

            if (!string.IsNullOrEmpty(Banner))
            {
                Response.Cookies.Append(OptionsConfig.BannerKey, Banner, new CookieOptions
                {
                    Expires = DateTime.Now.AddMinutes(_settings.BannerExpiration)
                });
            }
            else
            {
                Response.Cookies.Delete(OptionsConfig.BannerKey);
            }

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
