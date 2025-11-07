using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CongestionTaxCalculator.Application.DTOs
{
    public class RegisterPassRequest
    {
        [JsonIgnore]
        public int VehicleId { get; set; }
        public string RegistrationNumber { get; set; } = null!;
        public DateTime PassageTime { get; set; } = DateTime.UtcNow;
        public bool AutoCalculate { get; set; } = false;
    }
}
