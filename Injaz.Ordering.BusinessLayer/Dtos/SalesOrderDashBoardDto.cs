using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class SalesOrderDashBoardDto
    {
        public string BrandImage { get; set; }
        public string Brand { get; set; }
        public decimal TotalAmount { get; set; }
        
    }
    public class SalesOrderPerMonthDto
    {
        public string Month { get; set; }
        public int TotalAmount { get; set; }
    }


}
