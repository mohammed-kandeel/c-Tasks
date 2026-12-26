using ClinicMangement.Api.Contexts;
using ClinicMangement.Api.Profiles;
using ClinicMangement.Api.Repository.Classes;
using ClinicMangement.Api.Repository.Interfaces;
using ClinicMangement.Api.Services.Classes;
using ClinicMangement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangement.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        // Add services to the container.

        /*
         1] Object creation from controller [Controller activation]
         2] Model binding
         3] Model validation 
         4] Formatting http response
         */
        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        //builder.Services.AddOpenApi();

        //for menimal apis
        //builder.Services.AddEndpointsApiExplorer();

        /*
         register swagger generator
         generatr OpenApi Json doc describing the APIs
         */
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<ClinicDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        builder.Services.AddAutoMapper(config =>
        {
            config.AddProfile(new MappingProfile());
        });
        
        
        #region Repository
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        #endregion

        #region Services
        builder.Services.AddScoped<IClinicServices, ClinicServices>();
        builder.Services.AddScoped<IDoctorServices, DoctorServices>();
        #endregion

        var app = builder.Build();

        await app.MigrateAndSeedAsync();
         
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            //create an endpoint that expose the api doc as json
            // http://localhost:5102/openapi/v1.json

            //app.MapOpenApi();
            //app.MapOpenApi("openapi/v2.json");

            //Middlware making the generated doc accessible over http
            // http://localhost:5102/swagger/v1/swagger.json
            app.UseSwagger();

            //Middleware explore and testt the apis from the GUI
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        //Map controller actions as endpoints
        //allow incoming request to reach the correct controller endpoint
        //based on route attribute [Route] , [Httpget], [Httppost]
        app.MapControllers();

        app.Run();
    }
}
