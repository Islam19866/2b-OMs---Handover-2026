using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(PartnersMetaData))]
    public partial class Partner
    {
    }
   public class PartnersMetaData
    {
        [Required(ErrorMessage = "Please Enter Code")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
       
        public string NameAr { get; set; }
        [Required(ErrorMessage = "Please Enter InventSiteId")]
        public string InventSiteId { get; set; }
        [Required(ErrorMessage = "Please Enter InventWarehouseId")]
        public string InventWarehouseId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
    }
}
