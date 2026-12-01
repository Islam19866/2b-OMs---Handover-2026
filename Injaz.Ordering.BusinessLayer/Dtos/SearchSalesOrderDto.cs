using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class SearchSalesOrderModelDto
    {
        public string CustomerName { get; set; }
        public string OrderNumber { get; set; }
        public int OrderId { get; set; }
    }
}
