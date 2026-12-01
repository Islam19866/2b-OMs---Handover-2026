using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
   public class DataLogModel
    {
        public string Reference { get; set; }
        public string Entity { get; set; }
        public string Property { get; set; }
        public string OldValue { get; set; }
        public string CurrentValue { get; set; }
        public System.DateTime Date { get; set; }
        public string CreatedBy { get; set; }
        public string Notes { get; set; }
    }
}
