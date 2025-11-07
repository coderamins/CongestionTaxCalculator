using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Infrastructure.Persistence;
using CongestionTaxCalculator.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CongestionTaxCalculator.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<SQLiteContext>(options =>
            {
                options.UseSqlite(configuration.GetConnectionString("SqlLiteDefaltConn"));
            });

            services.AddScoped<IHolidayService, HolidayRepository>();
            services.AddScoped<ITaxRuleRepository, TaxRuleRepository>();
            services.AddScoped<ICongestionTaxCalculator, CongestionTaxCalculatorRepository>();
            services.AddScoped<IVehicleService, VehicleRepository>();
            services.AddScoped<IVehiclePassService, VehiclePassRepository>();
            return services;
        }
    }
}
