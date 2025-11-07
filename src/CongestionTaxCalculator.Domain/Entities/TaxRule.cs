namespace CongestionTaxCalculator.Domain.Entities
{
    public class TaxRule: BaseEntity<int>
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int CityConfigId { get; set; }
        public CityConfig CityConfig { get; set; } = null!;
        public int Amount { get; set; }
    }
}
