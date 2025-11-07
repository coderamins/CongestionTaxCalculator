using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Domain.VehicleTypes
{
    public class Car : Vehicle
    {
        public override string GetVehicleType() => "Car";
    }
}
