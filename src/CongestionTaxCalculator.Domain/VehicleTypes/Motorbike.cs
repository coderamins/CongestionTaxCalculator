using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Domain.VehicleTypes
{
    public class Motorbike : Vehicle
    {
        public override string GetVehicleType() => "Motorbike";
    }
}
