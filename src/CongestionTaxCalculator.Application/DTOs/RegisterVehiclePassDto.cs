using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CongestionTaxCalculator.Domain.Entities;

namespace CongestionTaxCalculator.Application.DTOs
{
    public class RegisterVehiclePassDto
    {
        [JsonIgnore]
        public int VehicleId { get; set; }
        public string VehicleType { get; set; } = null!;
        public string RegistrationNumber { get; set; } = null!;
        public DateTime PassageTime { get; set; } = DateTime.UtcNow;
        public bool AutoCalculate { get; set; } = false;

    }
}
