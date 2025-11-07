using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Application.Interfaces
{
    public interface IVehicleService
    {
        Task<Vehicle?> CreateVehicle(string vehicleRegistrationId,string vehicleType);
        Task<Vehicle?> GetVehicle(string vehicleRegistrationId);
    }
}
