using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Application.Interfaces
{
    public interface ITaxRuleRepository
    {
        Task<List<TaxRule>> GetTaxRules();
    }
}
