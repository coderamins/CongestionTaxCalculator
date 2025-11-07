using Microsoft.Extensions.DependencyInjection;

namespace CongestionTaxCalculator.Application
{
    public static class DependencyInjection
    { 
        public static IServiceCollection AddAppication(this IServiceCollection services)
        {
            //services.AddScoped<VehiclePassService>();

            return services;
        }

    }
}
