using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(ItemMetaData))]
    public partial class Item
    {
        public decimal? PriceAfterDiscount { get; set; }
    }
    public class ItemMetaData
    {
        [Required(ErrorMessage = "Please Enter Code")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please Enter NameAr")]
        public string NameAr { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> ExpireDate { get; set; }

    }
}
