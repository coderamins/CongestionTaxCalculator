using CongestionTaxCalculator.Application.DTOs;
using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Domain.Entities;
using CongestionTaxCalculator.Infrastructure.Persistence;

namespace CongestionTaxCalculator.Infrastructure.Repositories
{
    public class VehiclePassRepository: IVehiclePassService
    {
        private readonly SQLiteContext _context;
        public VehiclePassRepository(SQLiteContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Registers a vehicle passage event in the database.
        /// </summary>
        /// <param name="record">DTO containing vehicle and passage details.</param>
        /// <returns>The created <see cref="VehiclePassRecord"/> entity.</returns>
        public async Task<VehiclePassRecord> RegisterVehiclePass(RegisterVehiclePassDto record)
        {
            var result = await _context.VehiclePassRecords.AddAsync(new VehiclePassRecord
            {
                VehicleId=record.VehicleId,
                PassDate=record.PassageTime,
            });

            await _context.SaveChangesAsync();
            return result.Entity;
        }
    }
}
