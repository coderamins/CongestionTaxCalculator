using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Domain.VehicleTypes
{
    public class Military:Vehicle
    {
        public override string GetVehicleType() => "Military";
    }
}
