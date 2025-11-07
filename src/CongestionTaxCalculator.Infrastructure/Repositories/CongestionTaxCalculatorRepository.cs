using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Domain.Entities;
using CongestionTaxCalculator.Domain.Enums;
using CongestionTaxCalculator.Infrastructure.Persistence;

namespace CongestionTaxCalculator.Infrastructure.Repositories
{
    public class CongestionTaxCalculatorRepository : ICongestionTaxCalculator
    {
        private readonly IHolidayService _holidayService;
        private readonly ITaxRuleRepository _taxRuleRepository;
        private readonly SQLiteContext _context;
        private const int MaxDailyTax = 60;

        public CongestionTaxCalculatorRepository(
            SQLiteContext context,
            IHolidayService holidayService, 
            ITaxRuleRepository taxRuleRepository)
        {
            _holidayService = holidayService;
            _taxRuleRepository = taxRuleRepository;
            _context = context;
        }

        public async Task<int> GetTax(Vehicle vehicle)
        {
            if(IsTollFreeVehicle(vehicle)) return 0;

            var passageTimes = _context.VehiclePassRecords.Where(p => p.VehicleId == vehicle.Id);
            var orderedTimes = passageTimes.OrderBy(t => t.PassDate).Select(p=>p.PassDate).ToArray();
            var rules =await _taxRuleRepository.GetTaxRules();
            int total = 0;
            DateTime intervalStart = orderedTimes[0];
            int tempFee = GetTollFee(orderedTimes[0], rules);

            foreach (var time in orderedTimes)
            {
                int nextFee = GetTollFee(time, rules);
                var diffInMinutes = (time - intervalStart).TotalMinutes;

                if (diffInMinutes <= 60)
                {
                    if (nextFee > tempFee) tempFee = nextFee;
                }
                else
                {
                    total += tempFee;
                    tempFee = nextFee;
                    intervalStart = time;
                }
            }
            total += tempFee;
            return total > MaxDailyTax ? MaxDailyTax : total;
        }

        private bool IsTollFreeVehicle(Vehicle vehicle)
        {
            string vehicleType = vehicle.GetVehicleType();

            if (vehicleType == TollFreeVehicles.Military.ToString() ||
                vehicleType == TollFreeVehicles.Motorcycle.ToString() ||
                vehicleType == TollFreeVehicles.Tractor.ToString() ||
                vehicleType == TollFreeVehicles.Foreign.ToString() ||
                vehicleType == TollFreeVehicles.Emergency.ToString() ||
                vehicleType == TollFreeVehicles.Diplomat.ToString())
                return true;
            else
                return false;
        }
        private int GetTollFee(DateTime date, List<TaxRule> rules)
        {
            if (_holidayService.IsTollFreeDate(date)) return 0;

            var rule = rules.FirstOrDefault(r =>
                date.TimeOfDay >= r.StartTime && date.TimeOfDay <= r.EndTime);
            return rule?.Amount ?? 0;
        }
    }
}
