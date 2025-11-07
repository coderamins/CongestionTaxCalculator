using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CongestionTaxCalculator.Domain.Entities
{
    public class Holiday:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public DateTime Date { get; set; }
    }
}
