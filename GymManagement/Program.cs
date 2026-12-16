using GymManagement.Context;
using GymManagement.DataSeeding;
using GymManagement.Extintions;
using GymManagement.Profiles;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Classes;
using GymManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace GymManagement;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();


        //register service in DI container
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            //options.UseSqlServer(builder.Configuration.GetSection("GetConnectionString")["DefaultConnection"]);
            //options.UseSqlServer(builder.Configuration["GetConnectionString:DefaultConnection"]);
        });

        // 
        builder.Services.AddScoped<IPlanRepository, planRepository>();
        builder.Services.AddScoped<IMembershipRepository, MemberShipRepository>();
        builder.Services.AddScoped<IMemberRepository, MemberRepository>();
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddScoped<IPlanService, PlanService>();
        builder.Services.AddScoped<IMemberService, MemberService>();
        builder.Services.AddScoped<IMembershipService, MembershipService>();
        builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
        builder.Services.AddScoped<IAttachmentService, AttachmentService>();

        //default life time => Transient
        //builder.Services.AddAutoMapper(mapper=>mapper.AddProfile(new MappingProfile()));
        //builder.Services.AddAutoMapper(cfg=> { }, typeof(Program).Assembly); 
        //builder.Services.AddAutoMapper(cfg=> { }, [typeof(MappingProfile).Assembly],serviceLifetime: ServiceLifetime.Scoped);
        //builder.Services.AddAutoMapper(mapper=>mapper.AddProfiles([new MappingProfile()]));
        builder.Services.AddAutoMapper(mapper =>
        {
            mapper.AddProfile(new MappingProfile());

        });

        //builder.Services.AddSingleton<IPlanRepository, planRepository>();

        //builder.Services.AddTransient<IPlanRepository, planRepository>();
        /*
        1]  AddSingleton
        --> Ask Clr to create one instance per application
        --> All requests share the same instance

        2] AddScoped
        --> Ask Clr to create one instance per HTTP request
        --> services within the same request share the same instance

        3] AddTransient
        --> Ask CLR to create a new instance every time the service is requested
        */

        /*
         - Singleton service can not depend on scoped service [Life time mismatch]
         - Scoped service can depend on singleton service

         - Singleton -> Singleton
         - Singleton -> Not allowed -> Scoped
         - Scoped -> Scoped
         - Scoped -> allowed -> Singleton
         */

        var app = builder.Build();

        #region Data Seeding
        /*
       What happens in normal request ?
       1] a request arrives
       2] ASP .NET CORE Calls CreateScope()
       3] Your controller & GymDbContext come from scope
       4] the response is sent
       5] the scope is disposed
       */

        ////create dependency injection scope manually [outside an http request]
        //using var scope = app.Services.CreateScope();
        //// resolve the GymDbContext from DI container
        //var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        //// resolve the logger from DI container
        //var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        ////check for any pending migrations and apply them
        //var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
        //if (pending.Count > 0)
        //{
        //    logger.LogInformation($"Applying {pending.Count} pending migrations");
        //    await dbContext.Database.MigrateAsync();
        //    logger.LogInformation($"Applied {pending.Count} pending migrations");
        //}
        //else
        //{
        //    logger.LogInformation($"No pending migrations found");
        //}
        ////build the path to the seed files folder
        ////var seedFilesPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
        //var seedFilesPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
        ////seed the data
        //await GymDataSeeding.SeedAsync(dbContext, seedFilesPath, logger);

        #endregion

        //Extinctions Method to webApplication type
        await app.MigrateAndSeedAsync();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
