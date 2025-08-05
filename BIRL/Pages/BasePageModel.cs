global using BIRL.Pages.Configuration;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages;

//Manually synchronize BIRLMessage class in globals.ts
public class BCMessage
{
    public string Item { get; set; }
    public string Action { get; set; }
    public int? Id { get; set; }
    public string Owner { get; set; }
    public string Message { get; set; }
    public BCMessage(string item, string action, int? id = null, string owner = null, string message = null)
    {
        Item = item;
        Action = action;
        Id = id;
        Owner = owner;
        Message = message;
    }
}
//Manually synchronize dataItems class in globals.ts
public static class DataItems
{
    public const string broadcastChannel = "DataChanged"; //Broadcast Channel name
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
    public const string bookAttribute = "data-updatebooks";
}
//Manually synchronize dataActions class in globals.ts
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
    protected readonly ILogger _logger;
    private readonly string _cookieDataOwner;
    protected IOptionsValues _options;
    protected const string ConfirmPage = "/ConfirmDatabaseOperation";

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Data Owner:")]
    public string DataOwner { get; set; }
    public string ConfigOwner { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool IsDirty { get; set; }

    public static readonly string[] rowStyle = ["row0", "row1"];

    public BasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger logger) : base()
    {
        _context = context;
        _configuration = configuration;
        _settings = _configuration.GetSection("AppSettings").Get<AppSettings>();
        _authorizationService = authorizationService;
        _logger = logger;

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
    protected void ShowError(string Message, string Details = "")
    {
        ErrorMsg = Message;
        ErrorDetailsMsg = Details;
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

        if (_options != null)
        {
            _options.Initialize(ConfigOwner);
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
