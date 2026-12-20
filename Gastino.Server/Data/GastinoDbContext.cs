using Gastino.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gastino.Server.Data;

public class GastinoDbContext(DbContextOptions<GastinoDbContext> options) : DbContext(options)
{
    public DbSet<GasStationEntity> GasStations => Set<GasStationEntity>();
    public DbSet<FuelPriceEntity> FuelPrices => Set<FuelPriceEntity>();
    public DbSet<ReviewEntity> Reviews => Set<ReviewEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GasStationEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(250).IsRequired();
            entity.Property(e => e.ExternalProviderId).HasMaxLength(100);

            entity.HasMany(e => e.FuelPrices)
                .WithOne(p => p.GasStation)
                .HasForeignKey(p => p.GasStationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Reviews)
                .WithOne(r => r.GasStation)
                .HasForeignKey(r => r.GasStationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FuelPriceEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FuelType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.PricePerLiter).HasPrecision(6, 2);
            entity.Property(e => e.Source).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<ReviewEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Author).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Comment).HasMaxLength(1000).IsRequired();
        });
    }
}