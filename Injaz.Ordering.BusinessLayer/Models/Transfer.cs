using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Models
{
    public class Transfer
    {
        public string TransferNo { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public string FromWarehouse { get; set; }
        public string ToWarehouse { get; set; }
        public string Status { get; set; }
        public string Reference { get; set; }

        public List<TransferLine> TransferLines { get; set; }
    }
}
