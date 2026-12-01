using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
    public class ItemStockDto
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string Brand { get; set; }
        public int Stock { get; set; }
    }

    public class BrandStock
    {
        public string Brand { get; set; }
        public List<ItemStockDto> Stock { get; set; }
    }
}
