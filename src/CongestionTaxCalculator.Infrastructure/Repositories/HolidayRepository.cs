using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CongestionTaxCalculator.Application.Interfaces;
using CongestionTaxCalculator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Repositories
{
    public class HolidayRepository:IHolidayService
    {
        private readonly SQLiteContext _context;
        public HolidayRepository(SQLiteContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Checks if the specified date is toll-free.
        /// </summary>
        /// <param name="date">The date to check.</param>
        /// <returns>True if the date is toll-free; otherwise, false.</returns>
        public bool IsTollFreeDate(DateTime date)
        {
            if (date.Month == 7)
                return true;

            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                return true;

            var isHoliday = _context.Holidays
                .Any(h => h.Date.Date == date.Date);

            return isHoliday;
        }
    }
}
