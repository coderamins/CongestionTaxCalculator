using CongestionTaxCalculator.Domain.Entities;
using CongestionTaxCalculator.Domain.VehicleTypes;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Persistence
{
    public class SQLiteContext:DbContext
    {
        public SQLiteContext(DbContextOptions<SQLiteContext> options):base(options)
        {            
        }

        public DbSet<Vehicle> Vehicles { get; set; }   
        public DbSet<TaxRule> TaxRules { get; set; }
        public DbSet<CityConfig> CityConfigs { get; set; }
        public DbSet<VehiclePassRecord> VehiclePassRecords { get; set; }
        public DbSet<Holiday> Holidays { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.RegistrationNumber)
                .IsUnique();

            modelBuilder.Entity<VehiclePassRecord>()
                .HasOne(p => p.Vehicle)
                .WithMany(p => p.VehiclePassRecords)
                .HasForeignKey(p => p.VehicleId);

            modelBuilder.Entity<Vehicle>()
                 .HasDiscriminator<string>("Discriminator")
                 .HasValue<Car>("Car")
                 .HasValue<Motorbike>("Motorbike")
                 .HasValue<Emergency>("Emergency")
                 .HasValue<Bus>("Bus")
                 .HasValue<Diplomat>("Diplomat")
                 .HasValue<Military>("Military")
                 .HasValue<Foreign>("Foreign");

            SeedData.CityConfigs.Seed(modelBuilder);
            SeedData.GothenburgTaxRules.Seed(modelBuilder);
            SeedData.Holidays.Seed(modelBuilder);
        }
    }
}
