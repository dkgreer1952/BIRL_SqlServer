global using BIRL.Models;
global using Microsoft.EntityFrameworkCore;
using BIRL_Lib;

namespace BIRL;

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
    public string APIKey { get; set; }
}

public class AppSettings
{
    public string Environment { get; set; }
    public string Version { get; set; }
    public int DataOwnerExpiration { get; set; }
    public int BannerExpiration { get; set; }
    public BIRL_Authentication Authentication { get; set; }
    public BIRL_Google Google { get; set; }
    public int SessionCacheTimeoutMins { get; set; }
}
public class OptionsValues(BIRLContext context, string OwnerId = "ALL") : IDisposable
{
    private bool disposed = false;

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
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        // Check to see if Dispose has already been called.
        if (!disposed)
        {
            // If disposing equals true, dispose all managed
            // and unmanaged resources.
            if (disposing)
            {
                // Dispose managed resources.
            }

            // Note disposing has been done.
            disposed = true;
        }
    }

}
public class Startup(IConfiguration configuration)
{
    public IConfiguration Configuration { get; } = configuration;

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<BIRLContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("BIRLContext")));

        var appSettings = Configuration.GetSection("AppSettings").Get<AppSettings>();

        services.AddSingleton<IBookService>(o =>
            new BookService(appSettings.Google.ApplicationName, appSettings.Google.APIKey));

        services.AddMvc().AddSessionStateTempDataProvider();
        services.AddSession(options =>
            options.IdleTimeout = TimeSpan.FromMinutes(appSettings.SessionCacheTimeoutMins)
        );

#if DEBUG
        services.AddDatabaseDeveloperPageExceptionFilter();
#else
        // The default HSTS value is 30 days. See https://aka.ms/aspnetcore-hsts.
        services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(730);
        }
       );

#endif

        services.AddRazorPages();

    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/errors/ServerException");

            app.UseHsts();
        }

        //app.UseHttpsRedirection(); //TODO: Uncomment if site is secured
        app.UseStaticFiles();
        app.UseSession();
        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
        });
    }
}
