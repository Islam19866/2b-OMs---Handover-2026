using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class SalesStatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> LastModified { get; set; }
        public Nullable<bool> IsMobileStatus { get; set; }
        public string Label { get; set; }
    }
}
