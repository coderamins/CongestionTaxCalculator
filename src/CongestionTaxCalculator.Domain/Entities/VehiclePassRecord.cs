using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CongestionTaxCalculator.Domain.Entities
{
    public class VehiclePassRecord:BaseEntity<Guid>
    {
        public int VehicleId { get; set; }
        public DateTime PassDate { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
    }
}
