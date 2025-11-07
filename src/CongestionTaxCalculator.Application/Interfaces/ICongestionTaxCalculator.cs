using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Application.Interfaces
{
    public interface ICongestionTaxCalculator
    {
        Task<int> GetTax(Vehicle vehicle);

    }   
}
