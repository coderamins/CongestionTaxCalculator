using CongestionTaxCalculator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Persistence.SeedData
{
    public static class CityConfigs
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CityConfig>().HasData(
                new CityConfig { Id = 1,DailyMaxTax=60,CityName="Gothenburg"}
            );
        }
    }
}
