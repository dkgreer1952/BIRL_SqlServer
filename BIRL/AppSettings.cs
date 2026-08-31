namespace BIRL;

// Site security references to investigate
// https://stackoverflow.com/questions/48113243/asp-net-core-authorize-ad-groups-through-web-config
// https://devscopeninjas.azurewebsites.net/2019/03/15/asp-net-core-2-2-authorization/
// https://forums.asp.net/t/2152453.aspx?Using+AD+groups+to+authorise+access+to+pages+using+IIS+Windows+Authentication+ASP+NET+Core+2+1
// https://ricardodsanchez.com/2013/05/24/how-to-use-active-directory-groups-to-restrict-access-to-controller-actions-in-asp-net-mvc-and-make-your-application-even-more-secure/

public class BIRL_Authentication
{
    public int LoginExpireMins { get; set; }
    public int LockoutTimeSpanMins { get; set; }
    public int MaxFailedAttempts { get; set; }
    public bool RequireDigit { get; set; }
    public bool RequireLowercase { get; set; }
    public bool RequireNonAlphanumeric { get; set; }
    public bool RequireUppercase { get; set; }
    public int RequiredLength { get; set; }
}

public class BIRL_Google
{
    public string ApplicationName { get; set; }

    //https://console.cloud.google.com/apis/credentials?project=birl-220011
    public string APIKey { get; set; }
    public int MaxRetries { get; set; }
    public int RetryDelayMS { get; set; }
}
public class AppSettings
{
    public string Environment { get; set; }
    public string Version { get; set; }
    public string DataOwnerCookie { get; set; }
    public int DataOwnerExpiration { get; set; }
    public int BannerExpiration { get; set; }
    public string ShortDatePattern { get; set; }
    public string LongDatePattern { get; set; }
    public BIRL_Authentication Authentication { get; set; }
    public BIRL_Google Google { get; set; }
    public int SessionCacheTimeoutMins { get; set; }
}

public class BIRLItem
{
    public int Id { get; set; }
    public string OwnerId { get; set; }
}

