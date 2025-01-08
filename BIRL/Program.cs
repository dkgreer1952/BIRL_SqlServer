global using BIRL.Authorization;
global using BIRL.Logger;
global using BIRL_Lib;

namespace BIRL;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        await using (var scope = host.Services.CreateAsyncScope())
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

                //If SeedData.cs contains data, uncomment the line below
                //SeedData.Initialize(services).Wait();
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "Database error: {Message}", ex.Message);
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
