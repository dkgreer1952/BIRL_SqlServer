global using System.Linq;

namespace BIRL.Models;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var context = new BIRLContext(serviceProvider.GetRequiredService<DbContextOptions<BIRLContext>>());
        
        //Add code to preload data to the database here, and uncomment the reference in Program.cs

        await context.SaveChangesAsync();
    }
}
