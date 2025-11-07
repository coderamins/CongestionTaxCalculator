using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Persistence
{
    public class SQLiteContextFactory : IDesignTimeDbContextFactory<SQLiteContext>
    {
        public SQLiteContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SQLiteContext>();
            optionsBuilder.UseSqlite("Data Source=congestiontax.db");

            return new SQLiteContext(optionsBuilder.Options);
        }
    }
}
