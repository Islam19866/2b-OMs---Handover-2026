using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(ItemCategoryMetaData))]
    public partial class ItemCategory
    {
    }
    public class ItemCategoryMetaData
    {
        [Required(ErrorMessage = "Please Enter Id")]
        public string Id { get; set; }
        [Required(ErrorMessage = "Please Enter Code")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
    }
}
