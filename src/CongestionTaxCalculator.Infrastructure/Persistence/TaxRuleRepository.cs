using System.Text.Json;
using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Persistence
{
    public class TaxRuleRepository : ITaxRuleRepository
    {
        //private readonly string _filePath = "Infrastructure/Persistence/GothenburgTaxRules.json";
        private readonly SQLiteContext _context;

        public TaxRuleRepository(SQLiteContext context)
        {
            _context = context;
        }

        public async Task<List<TaxRule>> GetTaxRules()
        {
            return await _context.TaxRules.ToListAsync();

            //=== Here I would say that we can use it as another way to fetch TaxRules ===
            //var json = File.ReadAllText(_filePath);
            //return JsonSerializer.Deserialize<List<TaxRule>>(json);
        }
    }
}
