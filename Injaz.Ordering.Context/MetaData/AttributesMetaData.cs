using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(AttributesMetaData))]
    public partial class Attribute
    {
    }
   public class AttributesMetaData
    {
        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
    }
}
