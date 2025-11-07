using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CongestionTaxCalculator.Domain.Entities;
using CongestionTaxCalculator.Domain.VehicleTypes;

namespace CongestionTaxCalculator.Application
{
    public static class VehicleFactory
    {
        public static Vehicle Create(string registrationNumber, string type)
        {
            return type.ToLower() switch
            {
                "car" => new Car { RegistrationNumber = registrationNumber, Type = type },
                "bus" => new Bus { RegistrationNumber = registrationNumber, Type = type },
                "motorcycle" => new Motorbike { RegistrationNumber = registrationNumber, Type = type },
                "emergency" => new Emergency { RegistrationNumber = registrationNumber, Type = type },
                "military" => new Military { RegistrationNumber = registrationNumber, Type = type },
                _ => throw new ArgumentException($"Unknown vehicle type: {type}")
            };
        }
    }

}
