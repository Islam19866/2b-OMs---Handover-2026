using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(AreaMetaData))]
    public partial class Area
    {
    }
    public  class AreaMetaData
    {
        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
    }
}
