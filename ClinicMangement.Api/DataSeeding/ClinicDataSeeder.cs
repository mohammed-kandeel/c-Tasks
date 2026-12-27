using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace ClinicManagement.Api.DataSeeding;

public static class ClinicDataSeeder
{
    public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger, CancellationToken ct=default)
    {
        if (!await dbContext.Clinics.AnyAsync(ct))
        {
            var clinics = LoadFromJsonFile<Clinic>(filesPath, "clinics.json");
            dbContext.AddRange(clinics);
            logger.LogInformation($"Seeded {clinics.Count} clinics");
        }

        if (dbContext.ChangeTracker.HasChanges())
            await dbContext.SaveChangesAsync(ct);
    }



    private static List<T> LoadFromJsonFile<T>(string folder, string fileName)
    {
        var path = Path.Combine(folder, fileName);
        if (!Path.Exists(path))
            throw new FileNotFoundException($"Seed File not founed : {path}");

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());

        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
    }
}
