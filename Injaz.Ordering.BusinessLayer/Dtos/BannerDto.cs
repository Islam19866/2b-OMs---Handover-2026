using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
   public class BannerDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public string CreatedBy { get; set; }
        public string Description { get; set; }
    }
}
