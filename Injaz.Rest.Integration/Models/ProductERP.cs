using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Rest.Integration.Models
{
     
        public class ProductERP
    {
            public string Sku { get; set; }
            public string Title { get; set; }
            public Guid NoteID { get; set; }
            public int InventoryID { get; set; }
            public double Price { get; set; }
            public string ItemStatus { get; set; }
            public string Category { get; set; }
            public string Brand { get; set; }
            public object LIFETIME { get; set; }
            public string ShortDesc { get; set; }
            public double QTYinWareHouse95 { get; set; }
            public double TotalQuantity { get; set; }
            public DateTime LastModifiedDateTime { get; set; }
            public double QTYinWareHouse98 { get; set; }
            public double QTYinWareHouse99 { get; set; }
        }
     
}
