using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class CustomerAreaDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int GovernrateId { get; set; }
        public bool IsActive { get; set; }


    }
}
