using GymManagement.Context;
using GymManagement.DataSeeding;
using GymManagement.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace GymManagement.Extintions;

public static class ProgramExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        /*
        What happens in normal request ?
        1] a request arrives
        2] ASP .NET CORE Calls CreateScope()
        3] Your controller & GymDbContext come from scope
        4] the response is sent
        5] the scope is disposed
        */

        //creare dependency injection scope manually [outside an http request]
        using var scope = app.Services.CreateScope();
        // resolve the GymDbContext from DI container
        var dbContetxt = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        // resolve the logger from DI container
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        //check for any pending migrations and apply them
        var pending = (await dbContetxt.Database.GetPendingMigrationsAsync()).ToList();
        if (pending.Count > 0)
        {
            logger.LogInformation($"Applying {pending.Count} pending migrations");
            await dbContetxt.Database.MigrateAsync();
            logger.LogInformation($"Applied {pending.Count} pending migrations");
        }
        else
        {
            logger.LogInformation($"No pending migrations found");
        }
        //build the path to the seed files folder
        //var seedFilesPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
        var seedFilesPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
        //seed the data
        await GymDataSeeding.SeedAsync(dbContetxt, seedFilesPath, logger);

        //seeding Identity
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await IdentityDataSeeding.SeedIdentityAsync(userManager, roleManager, logger);
    }
}
