using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
   public class AddWorkflowActionModel
    {
        [Required]
        public int ActionId { get; set; }
        public string Comment { get; set; }
        [Required]
        public int OrderId { get; set; }
        public string UserId { get; set; }
        public int? ReasonId { get; set; }
        public List<DataLogModel> DataLog { get; set; }
        public DateTime PlannedDeliverydate { get; set; }
        



    }
}
