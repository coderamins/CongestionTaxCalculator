using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Domain.Entities;
using CongestionTaxCalculator.Domain.VehicleTypes;
using CongestionTaxCalculator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleService
    {
        private readonly SQLiteContext _context;
        public VehicleRepository(SQLiteContext context)
        {
            _context = context;
        }

        // Create a new vehicle pass record from the incoming DTO
        public async Task<Vehicle?> GetVehicle(string vehicleRegistrationId)
        {
            var vehicle= await _context.Vehicles
                .FirstOrDefaultAsync(v => v.RegistrationNumber.Equals(vehicleRegistrationId));

            return vehicle;
        }

        /// <summary>
        /// Retrieves a vehicle by its registration number.
        /// </summary>
        /// <param name="vehicleRegistrationId">The unique registration number of the vehicle.</param>
        /// <returns>
        /// The <see cref="Vehicle"/> entity if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Vehicle?> CreateVehicle(string registrationNumber, string type)
        {
            Vehicle vehicle = type.ToLower() switch
            {
                "bus" => new Bus { RegistrationNumber = registrationNumber, Type = "Bus" },
                "motorcycle" => new Motorbike { RegistrationNumber = registrationNumber, Type = "Motorbike" },
                "emergency" => new Emergency { RegistrationNumber = registrationNumber, Type = "Emergency" },
                "military" => new Military { RegistrationNumber = registrationNumber, Type = "Military" },
                "diplomat" => new Diplomat { RegistrationNumber = registrationNumber, Type = "Diplomat" },
                "foreign" => new Foreign { RegistrationNumber = registrationNumber, Type = "Foreign" },
                _ => new Car { RegistrationNumber = registrationNumber, Type = "Car" }
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

    }
}
