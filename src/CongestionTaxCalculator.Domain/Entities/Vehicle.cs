
namespace CongestionTaxCalculator.Domain.Entities
{
    public abstract class Vehicle: BaseEntity<int>
    {
        public string RegistrationNumber { get; set; } = null!;
        public string Type { get; set; } = null!;
        public ICollection<VehiclePassRecord> VehiclePassRecords { get; set; } =new List<VehiclePassRecord>();

        public abstract string GetVehicleType();
    }
}
