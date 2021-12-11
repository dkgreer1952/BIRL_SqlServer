using System;
using BIRL.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BIRL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                try
                {
                    //For development only, you can use user-secrets to store a password if desired
                    // requires using Microsoft.Extensions.Configuration;
                    //var config = host.Services.GetRequiredService<IConfiguration>();

                    // Set password with the Secret Manager tool.
                    // dotnet user-secrets set adminUserPW <pw>

                    //var adminUserPw = config["adminUserPW"];

                    var adminUserPw = "BIRLAdminchangeme2!";

                    BIRLRoles.Initialize(services, adminUserPw).Wait();

                    Models.SeedData.Initialize(services).Wait();
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, $"Database error: {ex.Message}");
                }
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
