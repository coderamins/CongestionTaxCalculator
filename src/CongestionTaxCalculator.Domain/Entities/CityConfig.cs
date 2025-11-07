namespace CongestionTaxCalculator.Domain.Entities
{
    public class CityConfig
    {
        public int Id { get; set; }
        public string CityName { get; set; } = null!;
        public int DailyMaxTax { get; set; }
        public ICollection<TaxRule> TaxRules { get; set; } = new List<TaxRule>();
    }
}
