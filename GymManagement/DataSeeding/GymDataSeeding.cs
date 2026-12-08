using GymManagement.Context;
using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagement.DataSeeding;

public static class GymDataSeeding
{
    /*
     Seeding data :
     1] HasData
     2] Using DbContext
     3] UseSeeding - EF Core 9+
     4] JSON File Seeding
     
     C# => JSON [Serilaization]
     
     JSON => C# [DeSerilaization]
     */

    public static async Task SeedAsync(GymDbContext dbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
    {
        try
        {
            if (!await dbContext.Plans.AnyAsync(ct))
            {
                var plans = LoadDataFromJsonFile<Plan>("Plans.json", seedFilesPath);
                if (plans.Count > 0)
                {
                    // state --> Added
                    dbContext.Plans.AddRange(plans);
                    logger.LogInformation($"seeded {plans.Count} plans");
                }
            }
            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Gym Data seeding failed");
            throw;
        }
    }

    private static List<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
    {
        //Compine the path
        //var filePath = $"{folderPath}/{fileName}";
        //var filePath = folderPath + "\\" + fileName;
        //var filePath = folderPath + "\\" + fileName;
        //var filePath = Path.Join(folderPath,fileName);

        var filePath = Path.Combine(folderPath, fileName);

        //check if the json file exists
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File {filePath} not found");

        var data = File.ReadAllText(filePath);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = false
        };

        options.Converters.Add(new JsonStringEnumConverter());

        /*
         Enum MemberStatus {Active = 1, Inactive = 2}

         Status : "1" [Json] -- > {MemberStatus.Active}

         Status : "Active" [Json] -- > [Deserialization] {MemberStatus. Active}
                                  -- > [Serialization] [emberStatus.Active -- > "Active"]
         */

        // deserialize from json  into list<T>
        return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];

    }

}
