using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CongestionTaxCalculator.Application.Interfaces
{
    public interface IHolidayService
    {
        bool IsTollFreeDate(DateTime date);
    }
}
