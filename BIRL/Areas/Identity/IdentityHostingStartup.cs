using System;
using BIRL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

[assembly: HostingStartup(typeof(BIRL.Areas.Identity.IdentityHostingStartup))]
namespace BIRL.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) =>
            {
                var _settings = context.Configuration.GetSection("AppSettings").Get<AppSettings>();

                services.AddDbContext<BIRLContext>(options =>
                    options.UseSqlServer(
                        context.Configuration.GetConnectionString("BIRLContext")));

                services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<BIRLContext>();

                services.AddAuthorization(options =>
                {
                    options.FallbackPolicy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
                });

                // Authorization handlers.

                //Use AddScoped when the handler requires more than just the context to do its job, or uses EF

                services.AddSingleton<IAuthorizationHandler,
                      Authorization.AdministratorsAuthorizationHandler>();

                services.AddSingleton<IAuthorizationHandler,
                                      Authorization.ManagersAuthorizationHandler>();

                services.AddSingleton<IAuthorizationHandler,
                                      Authorization.AuthorOwnerAuthorizationHandler>();

                services.AddSingleton<IAuthorizationHandler,
                                      Authorization.BooklistOwnerAuthorizationHandler>();

                services.AddSingleton<IAuthorizationHandler,
                                      Authorization.BookOwnerAuthorizationHandler>();

                services.AddSingleton<IAuthorizationHandler,
                                      Authorization.GenreOwnerAuthorizationHandler>();

                services.Configure<IdentityOptions>(options =>
                {
                    // Password settings.
                    options.Password.RequireDigit = _settings.Authentication.RequireDigit;
                    options.Password.RequireLowercase = _settings.Authentication.RequireLowercase;
                    options.Password.RequireNonAlphanumeric = _settings.Authentication.RequireNonAlphanumeric;
                    options.Password.RequireUppercase = _settings.Authentication.RequireUppercase;
                    options.Password.RequiredLength = _settings.Authentication.RequiredLength;
                    options.Password.RequiredUniqueChars = 1;

                    // Lockout settings.
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(_settings.Authentication.LockoutTimeSpanMins);
                    options.Lockout.MaxFailedAccessAttempts = _settings.Authentication.MaxFailedAttempts;
                    options.Lockout.AllowedForNewUsers = true;

                    // User settings.
                    options.User.AllowedUserNameCharacters =
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                    options.User.RequireUniqueEmail = false;
                });

                services.ConfigureApplicationCookie(options =>
                {
                    // Cookie settings
                    options.Cookie.HttpOnly = true;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(_settings.Authentication.LoginExpireMins);

                    options.LoginPath = "/Identity/Account/Login";
                    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                    options.SlidingExpiration = true;
                });

            });
        }
    }
}