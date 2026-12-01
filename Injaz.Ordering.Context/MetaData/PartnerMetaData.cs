using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(PartnerMetaData))]
    public partial class Partner
    {
    }
    public class PartnerMetaData
    {
        [Required(ErrorMessage = "Please Enter Code")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please Enter NameAr")]
        public string NameAr { get; set; }
        [Required(ErrorMessage = "Please Enter InventWarehouseId")]
        public string InventWarehouseId { get; set; }
        [Required(ErrorMessage = "Please Enter InventSiteId")]
        public string InventSiteId { get; set; }
    }
}
