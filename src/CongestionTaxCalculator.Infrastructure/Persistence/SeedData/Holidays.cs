using CongestionTaxCalculator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Persistence.SeedData
{
    public static class Holidays
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Holiday>().HasData(
                    new Holiday { Id = 1, Date = new DateTime(2013, 1, 1), Name = "New Year's Day" },
                    new Holiday { Id = 2, Date = new DateTime(2013, 3, 28), Name = "Maundy Thursday" },
                    new Holiday { Id = 3, Date = new DateTime(2013, 3, 29), Name = "Good Friday" },
                    new Holiday { Id = 4, Date = new DateTime(2013, 4, 1), Name = "Easter Monday" },
                    new Holiday { Id = 5, Date = new DateTime(2013, 4, 30), Name = "Walpurgis Night" },
                    new Holiday { Id = 6, Date = new DateTime(2013, 5, 1), Name = "Labour Day" },
                    new Holiday { Id = 7, Date = new DateTime(2013, 5, 8), Name = "Ascension Eve" },
                    new Holiday { Id = 8, Date = new DateTime(2013, 5, 9), Name = "Ascension Day" },
                    new Holiday { Id = 9, Date = new DateTime(2013, 6, 5), Name = "National Day Eve" },
                    new Holiday { Id = 10, Date = new DateTime(2013, 6, 6), Name = "National Day" },
                    new Holiday { Id = 11, Date = new DateTime(2013, 6, 21), Name = "Midsummer Eve" },
                    new Holiday { Id = 12, Date = new DateTime(2013, 7, 1), Name = "July Holiday Start" },
                    new Holiday { Id = 13, Date = new DateTime(2013, 7, 31), Name = "July Holiday End" },
                    new Holiday { Id = 14, Date = new DateTime(2013, 11, 1), Name = "All Saints' Day" },
                    new Holiday { Id = 15, Date = new DateTime(2013, 12, 24), Name = "Christmas Eve" },
                    new Holiday { Id = 16, Date = new DateTime(2013, 12, 25), Name = "Christmas Day" },
                    new Holiday { Id = 17, Date = new DateTime(2013, 12, 26), Name = "Boxing Day" },
                    new Holiday { Id = 18, Date = new DateTime(2013, 12, 31), Name = "New Year's Eve" });
        }
    }

}
