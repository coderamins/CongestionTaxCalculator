using CongestionTaxCalculator.Application.DTOs;
using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Application.Interfaces
{
    public interface IVehiclePassService
    {
        Task<VehiclePassRecord> RegisterVehiclePass(RegisterVehiclePassDto record);
    }
}
