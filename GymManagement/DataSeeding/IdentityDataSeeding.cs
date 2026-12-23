using GymManagement.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagement.DataSeeding;

public static class IdentityDataSeeding
{
    public static async Task SeedIdentityAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger logger)
    {
        if (!roleManager.Roles.Any())
        {
            await roleManager.CreateAsync(new IdentityRole("SuberAdmin"));
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        if (!userManager.Users.Any())
        {
            var suberAdmin = new ApplicationUser
            {
                FirstName = "Mohamed",
                LastName = "Kandeel",
                UserName = "MohamedKandeel",
                Email = "kandeelmohammed802@gmail.com",
                PhoneNumber = "01016676719"
            };

            var admin = new ApplicationUser
            {
                FirstName = "ali",
                LastName = "mohamed",
                UserName = "aliMohamed",
                Email = "ali@gmail.com",
                PhoneNumber = "01016676710"
            };
            var admin2 = new ApplicationUser
            {
                FirstName = "amira",
                LastName = "mohamed",
                UserName = "amiraMohamed",
                Email = "amira@gmail.com",
                PhoneNumber = "01016670710"
            };
            var result = await userManager.CreateAsync(suberAdmin, "P@ssw0rd");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(suberAdmin, "SuberAdmin");

            var result1 = await userManager.CreateAsync(admin, "P@ssw0rd");
            if (result1.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");

            var result2 = await userManager.CreateAsync(admin2, "P@ssw0rd");
            if (result2.Succeeded)
                await userManager.AddToRoleAsync(admin2, "Admin");

            logger.LogInformation($"Users seeded successfuly");
        }
    }
}
