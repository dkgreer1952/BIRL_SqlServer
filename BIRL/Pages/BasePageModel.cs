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
    public const string BooksAuthorsLink = "BooksAuthorsLink";
    public const string BooksListsLink = "BooksListsLink";
    public const string BooksGenresLink = "BooksGenresLink";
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
    protected readonly IAuthorizationService _authorizationService;
    private readonly string _cookieDataOwner;

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Data Owner:")]
    public string DataOwner { get; set; }
    public string ConfigOwner { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool IsDirty { get; set; }

    public static readonly string[] rowStyle = ["row0", "row1"];
    public static readonly string bc = "DataChanged"; //Broadcast Channel name

    public BasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base()
    {
        _context = context;
        _configuration = configuration;
        _settings = _configuration.GetSection("AppSettings").Get<AppSettings>();
        _authorizationService = authorizationService;

        _cookieDataOwner = "BIRL_DataOwner";
    }

    public async override Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        string theMethod = context?.HandlerMethod?.MethodInfo?.Name;

        if (theMethod is not null)
        {
            if (theMethod.StartsWith("OnGet") || theMethod.StartsWith("OnPost"))
            {
                InitPage();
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
    private void InitPage()
    {
        //DataOwner initialization

        if (User.Identity.Name is null) //User logged out. Expire the cookie
        {
            Response.Cookies.Delete(_cookieDataOwner);
            return;
        }

        var cDataOwner = Request.Cookies[_cookieDataOwner];

        var cookieDataOwnerOptions = new CookieOptions
        {
            Expires = DateTime.Now.AddMinutes(_settings.DataOwnerExpiration)
        };

        if (string.IsNullOrEmpty(cDataOwner))
        {
            cDataOwner = User.Identity.Name.ToUpper();
            Response.Cookies.Append(_cookieDataOwner, cDataOwner, cookieDataOwnerOptions);
        }

        DataOwner ??= cDataOwner;

        if (cDataOwner != DataOwner)
        {
            //Update the cookie
            Response.Cookies.Append(_cookieDataOwner, DataOwner, cookieDataOwnerOptions);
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

        //Banner initialization

        var cBanner = Request.Cookies[OptionsConfig.BannerKey];

        if (string.IsNullOrEmpty(cBanner))
        {
            var cookieBannerOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.BannerExpiration)
            };

            var options = HttpContext.RequestServices.GetRequiredService<IOptionsValues>();
            var banner = options.Banner;

            if (banner != null)
            {
                Response.Cookies.Append(OptionsConfig.BannerKey, banner, cookieBannerOptions);
            }
            else
            {
                Response.Cookies.Append(OptionsConfig.BannerKey, OptionsConfig.NoBanner, cookieBannerOptions);
            }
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
