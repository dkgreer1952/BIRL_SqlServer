global using BIRL.Pages.Configuration;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages;

public static class DataItems
{
    public const string DataOwner = "DataOwner";
    public const string Book = "Book";
    public const string Author = "Author";
    public const string Booklist = "Booklist";
    public const string Genre = "Genre";
    public const string Configuration = "Configuration";
    public const string FilterGroup = "FilterGroup";
    public const string BookAuthorLink = "BookAuthorLink";
    public const string BooklistLink = "BooklistLink";
    public const string BookGenreLink = "BookGenreLink";
}
public static class DataActions
{
    public const string Added = "Added";
    public const string Updated = "Updated";
    public const string Deleted = "Deleted";
    public const string Canceled = "Canceled";
}

public class BasePageModel : PageModel
{
    protected readonly BIRLContext _context;
    protected readonly IConfiguration _configuration;
    protected readonly AppSettings _settings;
    protected readonly IOptionsValues _options;
    protected readonly IAuthorizationService _authorizationService;

    private readonly string _cookie;
    protected readonly string _cookieBanner;

    public string msgBanner
    {
        get
        {
            var cBanner = Request.Cookies[_cookieBanner];

            if (cBanner is not null)
                return cBanner;

            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.BannerExpiration)
            };

            _options.Initialize(_context, "ALL");

            var banner = _options.Banner;

            banner ??= string.Empty;

            Response.Cookies.Append(_cookieBanner, banner, cookieOptions);
            return banner;
        }
    }


    [BindProperty(SupportsGet = true)]
    [Display(Name = "Data Owner:")]
    public string DataOwner { get; set; }
    public string ConfigOwner { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool IsDirty { get; set; }

    public static readonly string[] rowStyle = ["row0", "row1"];
    public static readonly string bc = "DataChanged"; //Broadcast Channel name

    public BasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) : base()
    {
        _context = context;
        _configuration = configuration;
        _settings = _configuration.GetSection("AppSettings").Get<AppSettings>();
        _authorizationService = authorizationService;
        _options = options;

        _cookie = "BIRL_DataOwner";
        _cookieBanner = "Banner";

    }

    public async override Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        string theMethod = context?.HandlerMethod?.MethodInfo?.Name;

        if (theMethod is not null)
        {
            if (theMethod.StartsWith("OnGet"))
            {
                SetDataOwner();
            }
            else if (theMethod.StartsWith("OnPost"))
            {
                SetDataOwner();
            }
        }

        await base.OnPageHandlerExecutionAsync(context, next);
    }


    public string ErrorMsg;
    public string ErrorDetailsMsg;
    protected void ReportError(string Message, string Details = "")
    {
        ErrorMsg = Message;
        ErrorDetailsMsg = Details;


        //Since ReportError is often called in the context of a DbException involving BIRLContext,
        //we cannot use BIRLContext for logging the error here.  We will thus use a context
        //dedicated to logging.

        var ctxOptions = new DbContextOptionsBuilder<LogContext>()
            .UseSqlServer(_configuration.GetConnectionString("BIRLContext"))
            .Options;

        var ctx = new LogContext(ctxOptions);

        try
        {
            ctx.ErrLog.Add(new ErrLog
            {
                Message = Message,
                ErrDetails = Details
            });

            ctx.SaveChanges();
        }
        catch //Just swallow it if something went wrong.  All bets are off.
        {
        }

    }

    private void SetDataOwner()
    {
        if (User.Identity.Name is null) //User logged out. Expire the cookie
        {
            Response.Cookies.Delete(_cookie);
            return;
        }

        var cDataOwner = Request.Cookies[_cookie];

        cDataOwner ??= User.Identity.Name.ToUpper();

        DataOwner ??= cDataOwner;

        if (cDataOwner != DataOwner)
        {
            //Update the cookie
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.DataOwnerExpiration)
            };
            Response.Cookies.Append(_cookie, DataOwner, cookieOptions);
        }

        if (User.IsInRole(Constants.AdministratorsRole))
        {
            //If you're an admin, the ConfigOwner can be the currently selected DataOwner...
            ConfigOwner = DataOwner.Equals("All") ? User.Identity.Name.ToUpper() : DataOwner;
        }
        else
        {
            //otherwise, the ConfigOwner is always the logged-in user
            ConfigOwner = User.Identity.Name.ToUpper();
        }

        _options.Initialize(_context, ConfigOwner);
    }
    protected void SetDirty()
    {
        IsDirty = true;
    }

    public enum SortType
    {
        Generic,
        Alpha,
        Numeric
    }

    public string SortIndicator(SortType type, string order, string asc, string desc)
    {
        return type switch
        {
            SortType.Alpha => order == asc ? "up-alpha" : order == desc ? "down-alpha" : string.Empty,
            SortType.Numeric => order == asc ? "up-numeric" : order == desc ? "down-numeric" : string.Empty,
            _ => order == asc ? "up" : order == desc ? "down" : string.Empty
        };
    }

}
