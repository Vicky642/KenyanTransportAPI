using KenyanTransportAPI.Models;
using Microsoft.EntityFrameworkCore;
using RouteModel = KenyanTransportAPI.Models.Route;
using StageModel = KenyanTransportAPI.Models.Stage;
using FareModel = KenyanTransportAPI.Models.Fare;

namespace KenyanTransportAPI.Data;

public static class SeedData
{
    public static async Task SeedAsync(TransportDbContext context)
    {
        if (await context.Routes.AnyAsync())
            return; // Database has been seeded
            
        // Sample Nairobi matatu routes
        var routes = new List<RouteModel>
        {
            new RouteModel { RouteNumber = "46", Name = "Kawangware - CBD", Description = "Route from Kawangware to City Center", IsActive = true },
            new RouteModel { RouteNumber = "14", Name = "Githurai - CBD", Description = "Route from Githurai to City Center", IsActive = true },
            new RouteModel { RouteNumber = "33", Name = "Rongai - CBD", Description = "Route from Rongai to City Center", IsActive = true },
            new RouteModel { RouteNumber = "11", Name = "Eastleigh - CBD", Description = "Route from Eastleigh to City Center", IsActive = true },
            new RouteModel { RouteNumber = "24", Name = "Karen - CBD", Description = "Route from Karen to City Center", IsActive = true }
        };
        
        context.Routes.AddRange(routes);
        await context.SaveChangesAsync();
        
        // Sample stages for Route 46 (Kawangware - CBD)
        var route46 = await context.Routes.FirstAsync(r => r.RouteNumber == "46");
        var stages46 = new List<StageModel>
        {
            new StageModel { RouteId = route46.Id, Name = "Kawangware Market", Latitude = -1.2743, Longitude = 36.7373, Order = 1, IsTerminal = true },
            new StageModel { RouteId = route46.Id, Name = "Kangemi", Latitude = -1.2676, Longitude = 36.7441, Order = 2 },
            new StageModel { RouteId = route46.Id, Name = "Westlands", Latitude = -1.2676, Longitude = 36.8108, Order = 3 },
            new StageModel { RouteId = route46.Id, Name = "Museum Hill", Latitude = -1.2741, Longitude = 36.8155, Order = 4 },
            new StageModel { RouteId = route46.Id, Name = "Kencom", Latitude = -1.2864, Longitude = 36.8172, Order = 5, IsTerminal = true }
        };
        
        // Sample stages for Route 14 (Githurai - CBD)
        var route14 = await context.Routes.FirstAsync(r => r.RouteNumber == "14");
        var stages14 = new List<StageModel>
        {
            new StageModel { RouteId = route14.Id, Name = "Githurai 45", Latitude = -1.1519, Longitude = 36.9344, Order = 1, IsTerminal = true },
            new StageModel { RouteId = route14.Id, Name = "Kahawa West", Latitude = -1.1804, Longitude = 36.9297, Order = 2 },
            new StageModel { RouteId = route14.Id, Name = "Roysambu", Latitude = -1.2097, Longitude = 36.8906, Order = 3 },
            new StageModel { RouteId = route14.Id, Name = "Kasarani", Latitude = -1.2234, Longitude = 36.8906, Order = 4 },
            new StageModel { RouteId = route14.Id, Name = "Thika Road Mall", Latitude = -1.2297, Longitude = 36.8906, Order = 5 },
            new StageModel { RouteId = route14.Id, Name = "Kencom", Latitude = -1.2864, Longitude = 36.8172, Order = 6, IsTerminal = true }
        };
        
        context.Stages.AddRange(stages46);
        context.Stages.AddRange(stages14);
        await context.SaveChangesAsync();
        
        // Sample fares for Route 46
        var kawangware = stages46.First(s => s.Name == "Kawangware Market");
        var kangemi = stages46.First(s => s.Name == "Kangemi");
        var westlands = stages46.First(s => s.Name == "Westlands");
        var museumHill = stages46.First(s => s.Name == "Museum Hill");
        var kencom = stages46.First(s => s.Name == "Kencom");
        
        var fares46 = new List<FareModel>
        {
            new FareModel { RouteId = route46.Id, FromStageId = kawangware.Id, ToStageId = kangemi.Id, Amount = 30 },
            new FareModel { RouteId = route46.Id, FromStageId = kawangware.Id, ToStageId = westlands.Id, Amount = 50 },
            new FareModel { RouteId = route46.Id, FromStageId = kawangware.Id, ToStageId = museumHill.Id, Amount = 60 },
            new FareModel { RouteId = route46.Id, FromStageId = kawangware.Id, ToStageId = kencom.Id, Amount = 70 },
            new FareModel { RouteId = route46.Id, FromStageId = kangemi.Id, ToStageId = westlands.Id, Amount = 30 },
            new FareModel { RouteId = route46.Id, FromStageId = kangemi.Id, ToStageId = museumHill.Id, Amount = 40 },
            new FareModel { RouteId = route46.Id, FromStageId = kangemi.Id, ToStageId = kencom.Id, Amount = 50 },
            new FareModel { RouteId = route46.Id, FromStageId = westlands.Id, ToStageId = museumHill.Id, Amount = 20 },
            new FareModel { RouteId = route46.Id, FromStageId = westlands.Id, ToStageId = kencom.Id, Amount = 30 },
            new FareModel { RouteId = route46.Id, FromStageId = museumHill.Id, ToStageId = kencom.Id, Amount = 20 }
        };
        
        context.Fares.AddRange(fares46);
        await context.SaveChangesAsync();
    }
}
