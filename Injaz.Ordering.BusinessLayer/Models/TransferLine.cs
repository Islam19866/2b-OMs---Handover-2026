using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Models
{
   public class TransferLine
    {
        public string ItemId { get; set; }
        public decimal LineNumber { get; set; }
        public decimal Qty { get; set; }
        public string ItemName { get; set; }
        public List<string> Serials { get; set; }


}

}
