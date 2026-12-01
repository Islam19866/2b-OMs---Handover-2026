using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
   public class SearchActionLogDto
    {
        public string FromDate { get; set; }
        public string Todate { get; set; }
        public int? StatuId { get; set; }
        public int? OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string Actor { get; set; }
    }
}
