using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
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

public class BasePageModel : PageModel
{
    protected readonly BIRLContext _context;
    protected readonly IConfiguration _configuration;
    protected readonly AppSettings _settings;
    protected IAuthorizationService AuthorizationService { get; }

    private readonly string _cookie;

    [BindProperty(SupportsGet = true)]
    public string msgBanner { get; set; }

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
    }

    public async override Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        string theMethod = context?.HandlerMethod?.MethodInfo?.Name;

        if (theMethod != null)
        {
            if (theMethod.StartsWith("OnGet"))
            {
                SetDataOwner();
                LoadBannerMessage();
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
        else if (cDataOwner != null && DataOwner != cDataOwner && DataOwner != null)
        {
            Response.Cookies.Append(_cookie, DataOwner, cookieOptions);
        }
        else if (DataOwner == null) //User logged out.  Expire the cookie.
        {
            Response.Cookies.Append(_cookie, "LoggedOut", new CookieOptions { Expires = DateTime.Now.AddMinutes(-1) });
        }

        if (!string.IsNullOrEmpty(DataOwner))
        {
            ConfigOwner = DataOwner.Equals("All") ? User.Identity.Name.ToUpper() : DataOwner;
        }
    }
    protected void LoadBannerMessage()
    {
        //Set the banner message, if present

        IQueryable<string> qryBanner = from b in _context.Birlconfigs
                                       where b.Configcategory.Equals("OPTION") &&
                                       b.ConfigKey.Equals("BANNER")
                                       select b.ConfigValue;

        try
        {
            msgBanner = qryBanner.FirstOrDefault();
        }
        catch (DbException ex)
        {
            ErrorMsg = ex.Message;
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
        string style = string.Empty;

        switch (type)
        {
            case SortType.Alpha:
                if (order == asc) style = "up-alpha";
                else if (order == desc) style = "down-alpha";
                break;
            case SortType.Numeric:
                if (order == asc) style = "up-numeric";
                else if (order == desc) style = "down-numeric";
                break;
            case SortType.Generic:
            default:
                if (order == asc) style = "up";
                else if (order == desc) style = "down";
                break;
        }
        return style;
    }

}
