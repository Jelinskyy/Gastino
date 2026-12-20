using Gastino.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gastino.Server.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(GastinoDbContext db)
    {
        await db.Database.MigrateAsync(); // or EnsureCreatedAsync() if not using EF migrations

        if (await db.GasStations.AnyAsync())
            return;

        db.GasStations.AddRange(
            new GasStationEntity
            {
                Id = "st-1",
                Name = "Stacja Centrum PB",
                Address = "ul. Grunwaldzka 102, Gdańsk",
                Latitude = 54.3809,
                Longitude = 18.6032,
                ExternalProviderId = "ext-gdansk-102"
            },
            new GasStationEntity
            {
                Id = "st-2",
                Name = "EcoFuel Wrzeszcz",
                Address = "al. Hallera 145, Gdańsk",
                Latitude = 54.3951,
                Longitude = 18.6294,
                ExternalProviderId = "ext-gdansk-145"
            }
        );

        await db.SaveChangesAsync();
    }
}