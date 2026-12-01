using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class TagetCustomerModel
    {
        public long Id { get; set; }
        public int CustomerId { get; set; }
        public int TargetYear { get; set; }
        public int TargetMonth { get; set; }
        public string ItemScope { get; set; }
        public string ItemValue { get; set; }
        public decimal RequiredValue { get; set; }
        public decimal AcheivedValue { get; set; }
    }
}
