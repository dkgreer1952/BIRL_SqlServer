global using BIRL.Models;
global using Microsoft.EntityFrameworkCore;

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
    public BIRL_Authentication Authentication { get; set; }
    public BIRL_Google Google { get; set; }
    public int AuthorsFetchSize { get; set; }
    public int ListsToReport { get; set; }
    public int SessionCacheTimeoutMins { get; set; }
}

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<BIRLContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("BIRLContext")));

        services.AddMvc().AddSessionStateTempDataProvider();
        services.AddSession(options =>
            options.IdleTimeout = TimeSpan.FromMinutes(Configuration.GetSection("AppSettings").Get<AppSettings>().SessionCacheTimeoutMins)
        );

#if DEBUG
        services.AddDatabaseDeveloperPageExceptionFilter();
#endif

        services.AddRazorPages();

        services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(720);
        }
       );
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
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
