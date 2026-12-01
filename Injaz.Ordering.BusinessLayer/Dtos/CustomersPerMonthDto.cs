using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class CustomersPerMonthDto
    {
        public int Month { get; set; }
        public int CustomerCount { get; set; }
    }
}
