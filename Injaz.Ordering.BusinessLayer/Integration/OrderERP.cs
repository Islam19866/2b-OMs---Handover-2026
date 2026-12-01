using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Integration
{
   public class OrderERP
    {
        public string id { get; set; }
        public int rowNumber { get; set; }
        public string note { get; set; }
        public OrderNbr OrderNbr { get; set; }
        public OrderStatus Status { get; set; }
        public Custom custom { get; set; }
    }

    public class Custom
    {
    }

    public class OrderNbr
    {
        public string value { get; set; }
    }


    public class OrderStatus
    {
        public string value { get; set; }
    }

}
