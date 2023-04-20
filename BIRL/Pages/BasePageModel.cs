using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis.Options;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;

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
}
public static class DataActions
{
    public const string Added = "Added";
    public const string Updated = "Updated";
    public const string Deleted = "Deleted";
}

public class BasePageModel : PageModel
{
    protected readonly BIRLContext _context;
    protected readonly IConfiguration _configuration;
    protected readonly AppSettings _settings;
    protected IAuthorizationService AuthorizationService { get; }

    private readonly string _cookie;
    private readonly string _cookieBanner;

    public string msgBanner
    {
        get
        {
            var cBanner = Request.Cookies[_cookieBanner];

            if (cBanner is not null)
                return cBanner;

            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.DataOwnerExpiration)
            };

            IQueryable<string> qryBanner = from b in _context.Options
                                           where b.ConfigCategory.Equals("OPTION") &&
                                           b.ConfigKey.Equals("BANNER")
                                           select b.ConfigValue;

            if (qryBanner.First() is string banner)
            {
                Response.Cookies.Append(_cookieBanner, banner, cookieOptions);
                return banner;
            }
            else
            {
                Response.Cookies.Append(_cookieBanner, "", new CookieOptions { Expires = DateTime.Now.AddMinutes(-1) });
                return null;
            }
        }
        set
        {
            if (value is not null)
            {
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddMinutes(_settings.DataOwnerExpiration)
                };

                Response.Cookies.Append(_cookieBanner, value, cookieOptions);
            }
            else
            {
                Response.Cookies.Append(_cookieBanner, "", new CookieOptions { Expires = DateTime.Now.AddMinutes(-1) });
            }

            var qryBanner = from b in _context.Options
                            where b.ConfigCategory.Equals("OPTION") &&
                            b.ConfigKey.Equals("BANNER")
                            select b;

            if (qryBanner.FirstOrDefault() is Options o)
            {
                o.ConfigValue = value;
            }
            else
            {
                _context.Options.Add(new Options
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


    [BindProperty(SupportsGet = true)]
    [Display(Name = "Data Owner:")]
    public string DataOwner { get; set; }
    public string ConfigOwner { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool IsDirty { get; set; }

    public static readonly string[] rowStyle = { "table-primary", "table-secondary" };
    public static readonly string bc = "DataChanged"; //Broadcast Channel name

    public BasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base()
    {
        _context = context;
        _configuration = configuration;
        _settings = _configuration.GetSection("AppSettings").Get<AppSettings>();
        AuthorizationService = authorizationService;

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
        var cookieOptions = new CookieOptions
        {
            Expires = DateTime.Now.AddMinutes(_settings.DataOwnerExpiration)
        };

        var cDataOwner = Request.Cookies[_cookie];

        if (string.IsNullOrEmpty(DataOwner) && !string.IsNullOrEmpty(User.Identity.Name))
        {
            DataOwner = string.IsNullOrEmpty(cDataOwner) ? User.Identity.Name.ToUpper() : cDataOwner;
            Response.Cookies.Append(_cookie, DataOwner, cookieOptions);

        }
        else if (cDataOwner is not null && DataOwner != cDataOwner && DataOwner is not null)
        {
            Response.Cookies.Append(_cookie, DataOwner, cookieOptions);
        }
        else if (DataOwner is null) //User logged out.  Expire the cookie.
        {
            Response.Cookies.Append(_cookie, "LoggedOut", new CookieOptions { Expires = DateTime.Now.AddMinutes(-1) });
        }

        if (!string.IsNullOrEmpty(DataOwner))
        {
            ConfigOwner = DataOwner.Equals("All") ? User.Identity.Name.ToUpper() : DataOwner;
        }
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
