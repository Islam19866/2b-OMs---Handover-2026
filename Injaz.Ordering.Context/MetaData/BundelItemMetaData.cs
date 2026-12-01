using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(BundelItemMetaData))]
    public partial class BundelItem
    {
    }
   public class BundelItemMetaData
    {
        [Required(ErrorMessage = "Please Enter ModelCode")]
        public string ModelCode { get; set; }
        [Required(ErrorMessage = "Please Enter Qty")]
        public int Qty { get; set; }
    }
}
