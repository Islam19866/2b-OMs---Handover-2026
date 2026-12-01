using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(SalesDetialMetadata))]
    public partial class SalesDetial
    {
    }
    public class SalesDetialMetadata
    {
        [JsonIgnore]
        public virtual SalesOrder SalesOrder { get; set; }
    }
}
