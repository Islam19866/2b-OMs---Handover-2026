using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(CustomerMetaData))]
    public partial class Customer
    {
    }
    public class CustomerMetaData
    {
        [Required(ErrorMessage = "Please Enter ShopName")]
        public string ShopName { get; set; }
        [Required(ErrorMessage = "Please Enter PartnerId")]
        public string PartnerId { get; set; }
    }
}
